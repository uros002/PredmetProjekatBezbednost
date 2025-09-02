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
