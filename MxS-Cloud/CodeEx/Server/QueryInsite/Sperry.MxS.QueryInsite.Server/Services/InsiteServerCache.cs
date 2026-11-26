using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Sperry.MxS.QueryInsite.Server.Domain.Utilities;

namespace Sperry.MxS.QueryInsite.Server.Services
{
   
    public class ServerConnection
    {
        public string IpAddress { get; set; }
        public string Username { get; set; }
        public string EncryptedPassword { get; set; }
        public bool IsLocal { get; set; }
        public DateTime LastUsed { get; set; }
        
        
        public string DomainName { get; set; }

        [JsonIgnore]
        public string DisplayName => IsLocal 
            ? $"{IpAddress} (Local)" 
            : string.IsNullOrEmpty(Username) 
                ? IpAddress 
                : $"{IpAddress} ({Username})";
    }

    
    public static class InsiteServerCache
    {
        private const int MaxCacheNumber = 15;
        private static readonly object _lock = new object();
        private static List<ServerConnection> _serverCache = new List<ServerConnection>();
        private static readonly string _cacheFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Sperry", "QueryInsite", "server_connections.json");

        static InsiteServerCache()
        {
            LoadFromFile();
        }

       
        public static IList<string> LoadHistoryServers()
        {
            lock (_lock)
            {
                return _serverCache.Select(s => s.IpAddress).ToList();
            }
        }

    
        public static IList<ServerConnection> GetAllConnections()
        {
            lock (_lock)
            {
                return new List<ServerConnection>(_serverCache);
            }
        }

      
        public static void AddNewServer(string serverIp)
        {
            AddNewServer(serverIp, "", "", null);
        }

        
        public static void AddNewServer(string serverIp, string username, string password)
        {
            AddNewServer(serverIp, username, password, null);
        }

        public static void AddNewServer(string serverIp, string username, string password, string domainName)
        {
            if (string.IsNullOrWhiteSpace(serverIp))
                return;

            lock (_lock)
            {
               
                _serverCache.RemoveAll(s => s.IpAddress == serverIp);

                var connection = new ServerConnection
                {
                    IpAddress = serverIp,
                    Username = username ?? "",
                    EncryptedPassword = string.IsNullOrEmpty(password) ? "" : PasswordEncryption.Encrypt(password),
                    IsLocal = serverIp == "-LOCAL-" || string.IsNullOrEmpty(username),
                    DomainName = domainName,
                    LastUsed = DateTime.Now
                };

          
                _serverCache.Insert(0, connection);

              
                if (_serverCache.Count > MaxCacheNumber)
                {
                    _serverCache.RemoveAt(_serverCache.Count - 1);
                }

                SaveToFile();
            }
        }

        public static (string Username, string Password) GetCredentials(string serverIp)
        {
            if (string.IsNullOrWhiteSpace(serverIp))
                return ("", "");

            lock (_lock)
            {
                var server = _serverCache.FirstOrDefault(s => s.IpAddress == serverIp);

                if (server == null || server.IsLocal)
                {
                    return ("", "");
                }

                string decryptedPassword = string.IsNullOrEmpty(server.EncryptedPassword)
                    ? ""
                    : PasswordEncryption.Decrypt(server.EncryptedPassword);

                return (server.Username, decryptedPassword);
            }
        }

        public static ServerConnection GetServerConnection(string serverIp)
        {
            if (string.IsNullOrWhiteSpace(serverIp))
                return null;

            lock (_lock)
            {
                return _serverCache.FirstOrDefault(s => s.IpAddress == serverIp);
            }
        }

      
        public static string GetTopFrequentlyServer()
        {
            lock (_lock)
            {
                return _serverCache.Count > 0 ? _serverCache[0].IpAddress : "-LOCAL-";
            }
        }

        public static void ClearHistory()
        {
            lock (_lock)
            {
                _serverCache.Clear();
                SaveToFile();
            }
        }

        
        public static bool RemoveServer(string serverIp)
        {
            if (string.IsNullOrWhiteSpace(serverIp))
                return false;

            lock (_lock)
            {
                int removed = _serverCache.RemoveAll(s => s.IpAddress == serverIp);
                if (removed > 0)
                {
                    SaveToFile();
                    return true;
                }
                return false;
            }
        }

        private static void LoadFromFile()
        {
            try
            {
                if (File.Exists(_cacheFilePath))
                {
                    var json = File.ReadAllText(_cacheFilePath);
                    _serverCache = JsonConvert.DeserializeObject<List<ServerConnection>>(json) ?? new List<ServerConnection>();
                }
                else
                {
                    
                    MigrateFromOldFormat();
                }

               
                if (!_serverCache.Any(s => s.IpAddress == "-LOCAL-"))
                {
                    _serverCache.Insert(0, new ServerConnection
                    {
                        IpAddress = "-LOCAL-",
                        Username = "",
                        EncryptedPassword = "",
                        IsLocal = true,
                        LastUsed = DateTime.Now
                    });
                }
            }
            catch
            {
                _serverCache.Add(new ServerConnection
                {
                    IpAddress = "-LOCAL-",
                    Username = "",
                    EncryptedPassword = "",
                    IsLocal = true,
                    LastUsed = DateTime.Now
                });
            }
        }

        private static void MigrateFromOldFormat()
        {
            var oldFilePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Sperry", "QueryInsite", "server_history.txt");

            if (File.Exists(oldFilePath))
            {
                try
                {
                    var lines = File.ReadAllLines(oldFilePath);
                    _serverCache = lines
                        .Where(l => !string.IsNullOrWhiteSpace(l))
                        .Select(ip => new ServerConnection
                        {
                            IpAddress = ip,
                            Username = "",
                            EncryptedPassword = "",
                            IsLocal = ip == "-LOCAL-",
                            LastUsed = DateTime.Now
                        })
                        .ToList();
                }
                catch
                {
                    
                }
            }
        }

        private static void SaveToFile()
        {
            try
            {
                var directory = Path.GetDirectoryName(_cacheFilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonConvert.SerializeObject(_serverCache, Formatting.Indented);
                File.WriteAllText(_cacheFilePath, json);
            }
            catch
            {
            }
        }
    }
}
