using Newtonsoft.Json;
using Sperry.MxS.QueryInsite.Server.Domain.Models.DTOs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Sperry.MxS.QueryInsite.Server.Domain.Utilities
{
    /// <summary>
    /// Cache for domain-server mappings
    /// </summary>
    public static class InsiteDomainCache
    {
        private static readonly string CacheFilePath = GetCacheFilePath();
        private static readonly object _lock = new object();
        private static List<DomainServerMapping> _cache;

        private static string GetCacheFilePath()
        {
            string path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Sperry", "QueryInsite");

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            return Path.Combine(path, "InsiteDomainMappings.json");
        }

        private static void LoadCache()
        {
            if (_cache != null)
                return;

            lock (_lock)
            {
                if (_cache != null)
                    return;

                try
                {
                    if (File.Exists(CacheFilePath))
                    {
                        var json = File.ReadAllText(CacheFilePath);
                        _cache = JsonConvert.DeserializeObject<List<DomainServerMapping>>(json);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.WriteLine($"Error loading domain cache: {ex.Message}");
                }

                if (_cache == null)
                {
                    _cache = new List<DomainServerMapping>();
                }
            }
        }

        private static void SaveCache()
        {
            lock (_lock)
            {
                try
                {
                    var json = JsonConvert.SerializeObject(_cache, Formatting.Indented);
                    File.WriteAllText(CacheFilePath, json);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.WriteLine($"Error saving domain cache: {ex.Message}");
                }
            }
        }

        public static void AddOrUpdateMapping(string serverAddress, string domainName)
        {
            if (string.IsNullOrWhiteSpace(serverAddress))
                return;

            LoadCache();

            lock (_lock)
            {
                var existing = _cache.FirstOrDefault(m => 
                    m.ServerAddress.Equals(serverAddress, StringComparison.OrdinalIgnoreCase));

                if (existing != null)
                {
                    existing.DomainName = domainName ?? existing.DomainName;
                    existing.LastAccessed = DateTime.Now;
                    existing.AccessCount++;
                }
                else
                {
                    _cache.Add(new DomainServerMapping
                    {
                        ServerAddress = serverAddress,
                        DomainName = domainName ?? "Unknown",
                        LastAccessed = DateTime.Now,
                        AccessCount = 1
                    });
                }

                SaveCache();
            }
        }

        public static string GetDomainForServer(string serverAddress)
        {
            if (string.IsNullOrWhiteSpace(serverAddress))
                return "Unknown";

            LoadCache();

            lock (_lock)
            {
                var mapping = _cache.FirstOrDefault(m => 
                    m.ServerAddress.Equals(serverAddress, StringComparison.OrdinalIgnoreCase));
                return mapping?.DomainName ?? "Unknown";
            }
        }

        public static List<DomainServerMapping> GetAllMappings()
        {
            LoadCache();
            lock (_lock)
            {
                return new List<DomainServerMapping>(_cache);
            }
        }

        public static void ClearCache()
        {
            lock (_lock)
            {
                _cache = new List<DomainServerMapping>();
                SaveCache();
            }
        }
    }
}
