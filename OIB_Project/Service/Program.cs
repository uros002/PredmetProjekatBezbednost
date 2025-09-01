using Common;
using Manager;
using Service.Utilities;
using System;
using System.Collections.Generic;
using System.IdentityModel.Policy;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    class Program
    {
        public static IAudit auditProxy = null;
        private static ServerManager serverManager;

        static void Main(string[] args)
        {
            bool isPrimary = args.Length == 0 || args[0].ToLower() != "secondary";
            string serverRole = isPrimary ? "PRIMARY" : "SECONDARY";
            string serverPort = isPrimary ? "9999" : "9998";

            Console.WriteLine($"Starting {serverRole} server on port {serverPort}...");

            NetTcpBinding binding = new NetTcpBinding();
            string address = $"net.tcp://localhost:{serverPort}/ServiceManagement";

            auditProxy = ConnectAudit();

            binding.Security.Mode = SecurityMode.Transport;
            binding.Security.Transport.ClientCredentialType = TcpClientCredentialType.Windows;
            binding.Security.Transport.ProtectionLevel = System.Net.Security.ProtectionLevel.EncryptAndSign;

            ServiceHost host = new ServiceHost(typeof(ServiceManagement));

            host.Description.Behaviors.Remove(typeof(ServiceDebugBehavior));
            host.Description.Behaviors.Add(new ServiceDebugBehavior() { IncludeExceptionDetailInFaults = true });

            host.AddServiceEndpoint(typeof(IServiceManagement), binding, address);

            host.Authorization.ServiceAuthorizationManager = new CustomAuthorizationManager();
            host.Authorization.PrincipalPermissionMode = PrincipalPermissionMode.Custom;
            List<IAuthorizationPolicy> policies = new List<IAuthorizationPolicy>();
            policies.Add(new CustomAuthorizationPolicy());
            host.Authorization.ExternalAuthorizationPolicies = policies.AsReadOnly();

            host.Open();
            Database.openHosts.Add(address, host);

            // Initialize server manager for replication
            serverManager = new ServerManager(isPrimary);
            serverManager.StartReplication();

            Console.WriteLine($"{serverRole} server process run by user: " + WindowsIdentity.GetCurrent().Name);
            Console.WriteLine($"{serverRole} server running on {address}...");

            if (isPrimary)
            {
                Console.WriteLine("Replication to secondary server enabled (every 5 seconds)");
                Database.blacklistManager.LoadBlacklist();
            }
            else
            {
                Console.WriteLine("Running as secondary server - ready to accept replicated data");
            }

            Console.WriteLine("\nPress any key to stop the server...");
            Console.ReadKey();

            serverManager?.StopReplication();
            host.Close();
        }

        static WCFAuditClient ConnectAudit()
        {
            string srvCertCN = "wcfAudit";
            NetTcpBinding binding = new NetTcpBinding();
            binding.Security.Transport.ClientCredentialType = TcpClientCredentialType.Certificate;
            X509Certificate2 srvCert = CertManager.GetCertificateFromStorage(StoreName.TrustedPeople, StoreLocation.LocalMachine, srvCertCN);
            EndpointAddress address = new EndpointAddress(new Uri("net.tcp://localhost:8082/Audit"),
                                      new X509CertificateEndpointIdentity(srvCert));
            return new WCFAuditClient(binding, address);
        }

    }
}
