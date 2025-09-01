using Common;
using System;
using System.ServiceModel;
using System.Security.Principal;

namespace Client
{
    public class EnhancedClientProxy :IDisposable
    {
        private readonly string primaryAddress = "net.tcp://localhost:9999/ServiceManagement";
        private readonly string secondaryAddress = "net.tcp://localhost:9998/ServiceManagement";
        private ChannelFactory<IServiceManagement> factory;
        private IServiceManagement channel;
        private bool usingPrimary = true;
        private bool disposed = false;

        public bool UsingPrimary => usingPrimary;

        public EnhancedClientProxy()
        {
            InitializeConnection(primaryAddress);
        }

        private void InitializeConnection(string address)
        {
            try
            {
                NetTcpBinding binding = new NetTcpBinding();
                binding.Security.Mode = SecurityMode.Transport;
                binding.Security.Transport.ClientCredentialType = TcpClientCredentialType.Windows;
                binding.Security.Transport.ProtectionLevel = System.Net.Security.ProtectionLevel.EncryptAndSign;

                EndpointAddress endpointAddress = new EndpointAddress(new Uri(address),
                    EndpointIdentity.CreateUpnIdentity("wcfService"));

                factory?.Close();
                factory = new ChannelFactory<IServiceManagement>(binding, endpointAddress);
                channel = factory.CreateChannel();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to initialize connection to {address}: {ex.Message}");
                throw;
            }
        }

        private T ExecuteWithFailover<T>(Func<IServiceManagement, T> operation)
        {
            try
            {
                return operation(channel);
            }
            catch (Exception ex) when (usingPrimary)
            {
                Console.WriteLine($"Primary server failed: {ex.Message}. Switching to secondary server...");

                try
                {
                    // Switch to secondary server
                    InitializeConnection(secondaryAddress);
                    usingPrimary = false;
                    Console.WriteLine("Successfully connected to secondary server.");

                    return operation(channel);
                }
                catch (Exception secondaryEx)
                {
                    Console.WriteLine($"Secondary server also failed: {secondaryEx.Message}");
                    throw new Exception("Both primary and secondary servers are unavailable");
                }
            }
        }

        public string Connect(string userName)
        {
            return ExecuteWithFailover(ch => ch.Connect(userName));
        }

        public bool RunService(string encryptedIp, string encryptedPort, string encryptedProtocol, string userName)
        {
            return ExecuteWithFailover(ch => ch.RunService(encryptedIp, encryptedPort, encryptedProtocol, userName));
        }

        public bool StopService(string encryptedIp, string encryptedPort, string encryptedProtocol, string userName)
        {
            return ExecuteWithFailover(ch => ch.StopService(encryptedIp, encryptedPort, encryptedProtocol, userName));
        }

        public void AddItemToBlacklist(string type, string item)
        {
            ExecuteWithFailover(ch => { ch.AddItemToBlacklist(type, item); return true; });
        }
        public void RemoveFromBlacklist(string type, string item)
        {
            ExecuteWithFailover(ch => { ch.RemoveFromBlacklist(type, item); return true; });
        }

        public string ReadFromBlacklist()
        {
            return ExecuteWithFailover(ch => ch.ReadFromBlacklist());
        }

        public void Dispose()
        {
            if (!disposed)
            {
                try
                {
                    channel = null;
                    factory?.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error disposing proxy: {ex.Message}");
                    factory?.Abort();
                }
                finally
                {
                    factory = null;
                    disposed = true;
                }
            }
        }
    }
}
