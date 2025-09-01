using Common;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

namespace Service
{
    public class ServerManager
    {
        private readonly string primaryAddress = "net.tcp://localhost:9999/ServiceManagement";
        private readonly string secondaryAddress = "net.tcp://localhost:9998/ServiceManagement";
        private readonly string replicationAddress = "net.tcp://localhost:9997/Replication";

        private IReplication replicationProxy;
        private Timer replicationTimer;
        private bool isPrimary;
        private readonly object lockObject = new object();

        public ServerManager(bool isPrimary)
        {
            this.isPrimary = isPrimary;
        }

        public void StartReplication()
        {
            if (isPrimary)
            {
                // Primary server - start replication to secondary
                Task.Run(() => InitializeReplicationClient());
                replicationTimer = new Timer(ReplicateData, null, TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(10));

                Console.WriteLine("Primary server: Replication started");
            }
            else
            {
                // Secondary server - start replication service
                StartReplicationService();
                Console.WriteLine("Secondary server: Replication service started");
                
            }
        }

        private void InitializeReplicationClient()
        {
            try
            {
                NetTcpBinding binding = new NetTcpBinding();
                binding.Security.Mode = SecurityMode.Transport;
                binding.Security.Transport.ClientCredentialType = TcpClientCredentialType.Windows;

                EndpointAddress endpointAddress = new EndpointAddress(replicationAddress);
                ChannelFactory<IReplication> factory = new ChannelFactory<IReplication>(binding, endpointAddress);
                replicationProxy = factory.CreateChannel();

                Console.WriteLine("Replication client initialized");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to initialize replication client: {ex.Message}");
            }
        }

        private void StartReplicationService()
        {
            try
            {
                NetTcpBinding binding = new NetTcpBinding();
                binding.Security.Mode = SecurityMode.Transport;
                binding.Security.Transport.ClientCredentialType = TcpClientCredentialType.Windows;

                ServiceHost replicationHost = new ServiceHost(typeof(ReplicationService));
                replicationHost.AddServiceEndpoint(typeof(IReplication), binding, replicationAddress);
                replicationHost.Open();

                Database.openHosts.Add(replicationAddress, replicationHost);
                Console.WriteLine("Replication service host started");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to start replication service: {ex.Message}");
            }
        }

        private void ReplicateData(object state)
        {
            if (!isPrimary || replicationProxy == null) return;

            try
            {
                lock (lockObject)
                {
                    var replicationData = new ReplicationData
                    {
                        Ports = new List<string>(Database.ports),
                        IPs = new List<string>(Database.ips),
                        Protocols = new List<string>(Database.protocols),
                        ServiceHosts = Database.openHosts.Keys.ToDictionary(k => k, v => v),
                        Timestamp = DateTime.Now.ToBinary()
                    };

                    bool success = replicationProxy.SyncData(replicationData);
                    if (success)
                    {
                        Console.WriteLine($"Data replicated successfully at {DateTime.Now}");
                    }
                    else
                    {
                        Console.WriteLine("Data replication failed");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Replication error: {ex.Message}");
                // Attempt to reinitialize connection
                Task.Run(() => InitializeReplicationClient());
            }
        }

        public void StopReplication()
        {
            replicationTimer?.Dispose();
            Console.WriteLine("Replication stopped");
        }
    }
}
