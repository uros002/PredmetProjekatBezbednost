using Common;
using System;
using System.Security.Principal;
using System.ServiceModel;


namespace Client
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Kreiraj instancu AES enkripcije
                AESAlgorithm aes = new AESAlgorithm();

                Console.WriteLine("Client process run by user: " + WindowsIdentity.GetCurrent().Name);
                Console.WriteLine("Client will attempt to connect to primary server, with automatic failover to secondary if needed.\n");

                using (EnhancedClientProxy proxy = new EnhancedClientProxy())
                {
                    while (true)
                    {
                        // Ispisivanje menija
                        Console.Clear();
                        Console.WriteLine("===== Meni (with High Availability) =====");
                        Console.WriteLine("1. Connect");
                        Console.WriteLine("2. Run Service");
                        Console.WriteLine("3. Stop Service");
                        Console.WriteLine("4. Add to BlackList");
                        Console.WriteLine("5. Remove from BlackList");
                        Console.WriteLine("6. Read from BlackList");
                        Console.WriteLine("7. Test Server Status");
                        Console.WriteLine("8. Exit");
                        Console.Write("Izaberite opciju: ");
                        string choice = Console.ReadLine();

                        switch (choice)
                        {
                            case "1":
                                Connect(proxy, aes);
                                break;
                            case "2":
                                RunService(proxy, aes);
                                break;
                            case "3":
                                StopService(proxy, aes);
                                break;
                            case "4":
                                AddToBlacklist(proxy);
                                break;
                            case "5":
                                RemoveFromBlacklist(proxy);
                                break;
                            case "6":
                                ReadFromBlackList(proxy);
                                break;
                            case "7":
                                TestServerStatus(proxy);
                                break;
                            case "8":
                                Console.WriteLine("Exiting...");
                                return;
                            default:
                                Console.WriteLine("Nepoznata opcija, pokušajte ponovo.");
                                break;
                        }

                        Console.WriteLine("\nPritisnite bilo koji taster za povratak u meni...");
                        Console.ReadKey();
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Critical error: {e.Message}");
                Console.ReadLine();
            }
        }

        private static void RemoveFromBlacklist(EnhancedClientProxy proxy)
        {
            try
            {
                Console.WriteLine("\n1. Obrisi IP adresu");
                Console.WriteLine("2. Obrisi port");
                Console.WriteLine("3. Obrisi protokol");
                Console.WriteLine("4. Izlaz");
                Console.Write("Izaberite opciju: ");

                string izbor = Console.ReadLine();

                switch (izbor)
                {
                    case "1":
                        Console.Write("Unesite IP adresu (npr 155.10.0.0): ");
                        string ipAddress = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(ipAddress))
                        {
                            proxy.RemoveFromBlacklist("ip", ipAddress);
                            Console.WriteLine($"IP adresa {ipAddress} je uspešno obrisana na {(proxy.UsingPrimary ? "primary" : "secondary")} server.");
                        }
                        break;

                    case "2":
                        Console.Write("Unesite port: ");
                        if (int.TryParse(Console.ReadLine(), out int port))
                        {
                            proxy.RemoveFromBlacklist("port", port.ToString());
                            Console.WriteLine($"Port {port} je uspešno obrisan na {(proxy.UsingPrimary ? "primary" : "secondary")} server.");
                        }
                        else
                        {
                            Console.WriteLine("Neispravan unos. Molimo unesite broj.");
                        }
                        break;

                    case "3":
                        Console.Write("Unesite protokol (npr. HTTP, HTTPS, FTP): ");
                        string protocol = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(protocol))
                        {
                            proxy.RemoveFromBlacklist("protokol", protocol);
                            Console.WriteLine($"Protokol {protocol} je uspešno obrisan na {(proxy.UsingPrimary ? "primary" : "secondary")} server.");
                        }
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Nepostojeća opcija. Pokušajte ponovo.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding to blacklist: {ex.Message}");
            }
        }

        private static void TestServerStatus(EnhancedClientProxy proxy)
        {
            try
            {
                string userName = Formatter.ParseName(WindowsIdentity.GetCurrent().Name);
                string sessionId = proxy.Connect(userName);

                if (!string.IsNullOrEmpty(sessionId))
                {
                    Console.WriteLine("Server connection successful!");
                    Console.WriteLine($"Current server: {(proxy.UsingPrimary ? "Primary (port 9999)" : "Secondary (port 9998)")}");
                    Console.WriteLine($"Session ID: {sessionId}");
                }
                else
                {
                    Console.WriteLine("Failed to connect to any server.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Server status test failed: {ex.Message}");
            }
        }

        private static void ReadFromBlackList(EnhancedClientProxy proxy)
        {
            try
            {
                string result = proxy.ReadFromBlacklist();
                Console.WriteLine("Blacklist content:");
                Console.WriteLine(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading from blacklist: {ex.Message}");
            }
        }

        static void Connect(EnhancedClientProxy proxy, AESAlgorithm aes)
        {
            try
            {
                string userName = Formatter.ParseName(WindowsIdentity.GetCurrent().Name);

                // Uspostavljanje sesije
                string sessionId = proxy.Connect(userName);

                Console.WriteLine($"Connection result: {sessionId}");
                if (string.IsNullOrEmpty(sessionId))
                {
                    Console.WriteLine("Failed to establish session.");
                    return;
                }

                Console.WriteLine($"Successfully connected to {(proxy.UsingPrimary ? "primary" : "secondary")} server.");
                Console.WriteLine($"Session established for user: {userName}");

                // You can uncomment and modify this part if you want to test encryption
                /*
                Console.Write("IP (optional test): ");
                string ip = Console.ReadLine();
                if (!string.IsNullOrEmpty(ip))
                {
                    string encryptedIp = aes.Encrypt(ip.Trim(), sessionId);
                    Console.WriteLine($"Encrypted IP: {encryptedIp}");
                }
                */
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Connection failed: {ex.Message}");
            }
        }

        static void RunService(EnhancedClientProxy proxy, AESAlgorithm aes)
        {
            try
            {
                Console.Write("Enter IP for the service: ");
                string ip = Console.ReadLine();
                Console.Write("Enter Port: ");
                string port = Console.ReadLine();
                Console.Write("Enter Protocol: ");
                string protocol = Console.ReadLine();

                // Validacija unosa
                if (!IsValidIP(ip) || !IsValidPort(port) || string.IsNullOrWhiteSpace(protocol))
                {
                    Console.WriteLine("Invalid input. Please try again.");
                    return;
                }

                string userName = Formatter.ParseName(WindowsIdentity.GetCurrent().Name);
                string sessionId = proxy.Connect(userName);

                if (string.IsNullOrEmpty(sessionId))
                {
                    Console.WriteLine("Failed to establish session. Exiting...");
                    return;
                }

                // Enkriptovanje podataka
                string encryptedIp = aes.Encrypt(ip.Trim(), sessionId);
                string encryptedPort = aes.Encrypt(port.Trim(), sessionId);
                string encryptedProtocol = aes.Encrypt(protocol.Trim(), sessionId);

                // Pokretanje servisa
                bool flag = proxy.RunService(encryptedIp, encryptedPort, encryptedProtocol, userName);

                if (flag)
                {
                    Console.WriteLine($"CLIENT: Service run successfully on {(proxy.UsingPrimary ? "primary" : "secondary")} server!");

                    // Note: You may need to adjust this part based on your ITest interface
                    try
                    {
                        string testAddress = $"net.{protocol}://{ip}:{port}/TestService";
                        Console.WriteLine($"Service should be available at: {testAddress}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Note: Could not test service connection: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine("CLIENT: Service is either in use or on blacklist!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error running service: {ex.Message}");
            }
        }

        static void StopService(EnhancedClientProxy proxy, AESAlgorithm aes)
        {
            try
            {
                Console.Write("Enter IP to stop the service: ");
                string ip = Console.ReadLine();
                Console.Write("Enter Port: ");
                string port = Console.ReadLine();
                Console.Write("Enter Protocol: ");
                string protocol = Console.ReadLine();

                string userName = Formatter.ParseName(WindowsIdentity.GetCurrent().Name);
                string sessionId = proxy.Connect(userName);

                if (string.IsNullOrEmpty(sessionId))
                {
                    Console.WriteLine("Failed to establish session. Exiting...");
                    return;
                }

                // Enkriptovanje podataka
                string encryptedIp = aes.Encrypt(ip.Trim(), sessionId);
                string encryptedPort = aes.Encrypt(port.Trim(), sessionId);
                string encryptedProtocol = aes.Encrypt(protocol.Trim(), sessionId);

                // Pozivanje metode za zaustavljanje servisa
                if (proxy.StopService(encryptedIp, encryptedPort, encryptedProtocol, userName))
                {
                    Console.WriteLine($"CLIENT: Service stopped successfully on {(proxy.UsingPrimary ? "primary" : "secondary")} server!");
                }
                else
                {
                    Console.WriteLine("CLIENT: Service either not existing or error have occurred!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error stopping service: {ex.Message}");
            }
        }

        static bool IsValidIP(string ip)
        {
            // Provera validnosti IP adrese (osnovna provera)
            return System.Net.IPAddress.TryParse(ip, out _);
        }

        static bool IsValidPort(string port)
        {
            // Provera validnosti porta (0 - 65535)
            return int.TryParse(port, out int portNumber) && portNumber > 0 && portNumber <= 65535;
        }

        static void AddToBlacklist(EnhancedClientProxy proxy)
        {
            try
            {
                Console.WriteLine("\n1. Dodaj IP adresu");
                Console.WriteLine("2. Dodaj port");
                Console.WriteLine("3. Dodaj protokol");
                Console.WriteLine("4. Izlaz");
                Console.Write("Izaberite opciju: ");

                string izbor = Console.ReadLine();

                switch (izbor)
                {
                    case "1":
                        Console.Write("Unesite IP adresu (npr 155.10.0.0): ");
                        string ipAddress = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(ipAddress))
                        {
                            proxy.AddItemToBlacklist("ip", ipAddress);
                            Console.WriteLine($"IP adresa {ipAddress} je uspešno dodata na {(proxy.UsingPrimary ? "primary" : "secondary")} server.");
                        }
                        break;

                    case "2":
                        Console.Write("Unesite port: ");
                        if (int.TryParse(Console.ReadLine(), out int port))
                        {
                            proxy.AddItemToBlacklist("port", port.ToString());
                            Console.WriteLine($"Port {port} je uspešno dodat na {(proxy.UsingPrimary ? "primary" : "secondary")} server.");
                        }
                        else
                        {
                            Console.WriteLine("Neispravan unos. Molimo unesite broj.");
                        }
                        break;

                    case "3":
                        Console.Write("Unesite protokol (npr. HTTP, HTTPS, FTP): ");
                        string protocol = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(protocol))
                        {
                            proxy.AddItemToBlacklist("protokol", protocol);
                            Console.WriteLine($"Protokol {protocol} je uspešno dodat na {(proxy.UsingPrimary ? "primary" : "secondary")} server.");
                        }
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Nepostojeća opcija. Pokušajte ponovo.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding to blacklist: {ex.Message}");
            }
        }
    }


}
