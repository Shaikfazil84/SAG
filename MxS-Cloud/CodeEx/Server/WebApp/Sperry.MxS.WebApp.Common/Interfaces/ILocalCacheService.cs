using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.WebApp.Common.Models;
using System.Collections;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface ILocalCacheService
    {
        bool AddItem(string key, object item);
        
        T GetItem<T>(string key);
        
        bool RemoveAll();
        
        bool RemoveItem(string key);

        bool RemoveWellCache(List<GetCacheWellData> wellList);
        
        bool SetMaxSize(int maxSize);

        string GetWellIdFromInSiteWellID(string inSiteWellId);

        public  List<GetCacheWellData> GetCacheItem();

        Hashtable GetCacheData();

    }
}