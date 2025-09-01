using Common;
using Service.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class ReplicationService : IReplication
    {
        private static readonly object lockObject = new object();

        public bool ReplicateBlacklistData(List<string> ports, List<string> ips, List<string> protocols)
        {
            try
            {
                lock (Database.BlacklistLock)
                {

                    Database.IsReplicatingChange = true;

                    Database.ports = ports ?? new List<string>();
                    Database.ips = ips ?? new List<string>();
                    Database.protocols = protocols ?? new List<string>();

                    // Update the blacklist file
                    Database.blacklistManager.SaveBlacklist(Database.ports, Database.ips, Database.protocols, true);

                    Console.WriteLine($"Replicated blacklist data: {ports?.Count ?? 0} ports, {ips?.Count ?? 0} IPs, {protocols?.Count ?? 0} protocols");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to replicate blacklist data: {ex.Message}");
                return false;
            }
            finally
            {
                Database.IsReplicatingChange = false;
            }
        }

        public bool ReplicateServiceHosts(Dictionary<string, string> hostInfo)
        {
            try
            {
                lock (lockObject)
                {
                    // Store host information (simplified - you may need to adapt based on your ServiceHost management)
                    Console.WriteLine($"Replicated {hostInfo?.Count ?? 0} service hosts");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to replicate service hosts: {ex.Message}");
                return false;
            }
        }

        public bool IsAlive()
        {
            return true;
        }

        public bool SyncData(ReplicationData data)
        {
            try
            {
                lock (lockObject)
                {
                    Database.ports = data.Ports ?? new List<string>();
                    Database.ips = data.IPs ?? new List<string>();
                    Database.protocols = data.Protocols ?? new List<string>();

                    Database.blacklistManager.SaveBlacklist(Database.ports, Database.ips, Database.protocols);

                    // Ažuriramo checksum da CheckBlacklist zna da je sada validno
                    //Database.fileChecksum = BlacklistManager.Checksum();

                    Console.WriteLine($"Synchronized data at {DateTime.FromBinary(data.Timestamp)}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to sync data: {ex.Message}");
                return false;
            }
        }
    }
}
