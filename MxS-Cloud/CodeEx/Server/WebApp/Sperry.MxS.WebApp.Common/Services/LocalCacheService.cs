using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Okta;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using Sperry.MxS.WebApp.Common.Models;

namespace Sperry.MxS.WebApp.Common.Services
{
    public class LocalCacheService : ILocalCacheService
    {
        private readonly ILogger _logger;
        private readonly Timer _oktaTimer;
        private readonly Timer _cleanupTimer;
        private readonly OktaGroupConfig _oktaGroupConfig;
        
        private int _maxSize = 100;
        private object _lock = new object();
        Hashtable _hashtable = new Hashtable();
        Dictionary<string, DateTime> _updateTimes = new Dictionary<string, DateTime>();

        public LocalCacheService(OktaGroupConfig oktaGroupConfig, ILoggerFactory loggerFactory)
        {
            _hashtable.Clear();
            _updateTimes.Clear();

            _oktaGroupConfig = oktaGroupConfig;
            _logger = loggerFactory.CreateLogger<LocalCacheService>();
            _oktaTimer = new Timer(CommunicateWithOkta, null, TimeSpan.Zero, TimeSpan.FromHours(24));
            _cleanupTimer = new Timer(CleanupCache, null, TimeSpan.Zero, TimeSpan.FromMinutes(15));
        }

        private void CleanupCache(object state)
        {
            lock (_hashtable)
            {
                DateTime now = DateTime.UtcNow;
                List<string> keysToRemove = new List<string>();

                foreach (var key in _hashtable.Keys)
                {
                    CacheData item = (CacheData)_hashtable[key];
                    if ((now - item.LastAccessTime).TotalHours >= 24)
                    {
                        keysToRemove.Add(key.ToString());
                    }
                }

                foreach (var key in keysToRemove)
                {
                    _hashtable.Remove(key);
                    if (_updateTimes.ContainsKey(key))
                    {
                        _updateTimes.Remove(key);
                    }
                }
            }
        }

        public bool SetMaxSize(int maxSize)
        {
            if (_hashtable.Count < maxSize)
            {
                _maxSize = maxSize;
                return true;
            }
            //ToDo: Kiran - remove items from hashtable and update max size
            return false;
        }

        public bool AddItem(string key, object item)
        {
            lock (_lock)
            {
                if (_hashtable.Count >= _maxSize && !_hashtable.ContainsKey(key))
                {
                    _hashtable.Remove(_updateTimes.Keys.First());
                    _updateTimes.Remove(_updateTimes.Keys.First());
                }
                if (_hashtable.ContainsKey(key))
                {
                    _hashtable[key] = item;
                    _updateTimes[key] = DateTime.UtcNow;
                }
                else
                {
                    _hashtable.Add(key, item);
                    _updateTimes.Add(key, DateTime.UtcNow);
                }

                _updateTimes = _updateTimes.OrderBy(x => x.Value).ToDictionary(x => x.Key, x => x.Value);
                return true;
            }
        }

        public T GetItem<T>(string key)
        {
            if (_hashtable.ContainsKey(key))
            {
                if (_hashtable[key] is T)
                {
                    return (T)_hashtable[key];
                }
                try
                {
                    return (T)Convert.ChangeType(_hashtable[key], typeof(T));
                }
                catch
                { }
            }
            return default(T);
        }

        public bool RemoveItem(string key)
        {
            if (_hashtable.ContainsKey(key))
            {
                _hashtable.Remove(key);
                if (_updateTimes.ContainsKey(key))
                {
                    _updateTimes.Remove(key);
                }
                return true;
            }
            return false;
        }

        public bool RemoveWellCache(List<GetCacheWellData> wellList)
        {
            ResultObject result = new ResultObject();

            foreach (var well in wellList)
            {
                bool removalResult = RemoveItem(well.WellId);
                if (!removalResult)
                {
                    result.AddError($"Failed to remove cache item for WellId: {well.WellId}");
                }
                result.Success = true;
            }
            return true;

        }

        public bool RemoveAll()
        {
            if (_hashtable != null)
            {
                _hashtable.Clear();
            }
            if (_updateTimes != null)
            {
                _updateTimes.Clear();
            }
            return true;
        }

        public string GetWellIdFromInSiteWellID(string inSiteWellId)
        {
            var wells = _hashtable.Values.Cast<CacheData>();
            CacheData? InSiteWell = wells.FirstOrDefault(c => c.WellData?.InsiteWellId == inSiteWellId && !c.WellData.Deleted);
            if (InSiteWell != null)
            {
                return InSiteWell.WellData.Id.ToString();
            }
            else
            {
                var wellsToDecompress = wells.Where(c => c.WellDataUpdated == false).Select(a => a.CompressedWell).ToList();
                if (wellsToDecompress.Any())
                {
                    foreach (var item in wellsToDecompress)
                    {
                        Well well = GZipCompression.DecompressAndDeserialize<Well>(item);
                        if (well.InsiteWellId == inSiteWellId && !well.Deleted)
                        {
                            return well.Id.ToString();
                        }
                    }
                }
            }
            return null;
        }

        public List<GetCacheWellData> GetCacheItem()
        {
            List<GetCacheWellData> result = new List<GetCacheWellData>();

            foreach (string key in _hashtable.Keys.Cast<string>())
            {
                string wellId = key;
                string wellName = GetWellName<string>(key);
                CacheData cacheData = _hashtable[key] as CacheData;

                GetCacheWellData wellData = new GetCacheWellData
                {
                    WellId = wellId,
                    Name = wellName,
                    LastEditedBy = cacheData?.WellData.LastEditedBy,
                    LastEditedTime = (DateTime)(cacheData?.WellData.LastEditedTime),
                    LockedBy = cacheData?.WellData.LockedBy
                };
                result.Add(wellData);
            }
            return result;
        }

        public string GetWellName<T>(string key)
        {
            if (_hashtable.ContainsKey(key))
            {
                object wellObject = _hashtable[key];
                return ((CacheData)wellObject)?.WellData.Name;
            }
            return null;
        }

        public Hashtable GetCacheData()
        {
            return _hashtable;
        }

        private void CommunicateWithOkta(Object state)
        {
            try
            {
                _logger.LogCritical($"Communicate with okta initialized.");
                HttpClient client = new HttpClient();
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, $"{_oktaGroupConfig.BaseUrl}groups/00g1mlnv2s17tCwM40h8/users");
                request.Headers.Add("Authorization", $"SSWS {_oktaGroupConfig.StaticToken}");
                HttpResponseMessage response = client.SendAsync(request).Result;
                if (response.IsSuccessStatusCode)
                {
                    string data = response.Content.ReadAsStringAsync().Result;
                    if (data != null)
                    {
                        _logger.LogCritical($"Communicate with okta is success.");
                    }
                }
                else
                {
                    _logger.LogCritical($"Communicate with okta failed.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, $"Exception in communicate with okta");
            }
        }
    }
}
