using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Micro_Services_Domain.Entity;
using User_Services_Domin.Interface;

namespace Users_Servives_Infrastracture.Repos
{
    internal class CacheServices : ICacheServices
    {
        private readonly IMemoryCache _cache;
        private readonly IDistributedCache _distributedCache;
        public CacheServices(IMemoryCache cache,IDistributedCache distributedCache)
        {
            _cache = cache;
            _distributedCache = distributedCache;
        }

        public Task DeleteUsersListAsync(string cachekey)
        {
            //In Memory cache
            _cache.Remove(cachekey);

            //Redis cache
            _distributedCache.Remove(cachekey);
            return Task.CompletedTask;
        }

        public Task<IList<Users?>> GetUsersAsync(string cachekey)
        {

            if (cachekey != null)
            {
                //in memory cache
                if (_cache.TryGetValue(cachekey, out IList<Users?> users))
                {
                    return Task.FromResult(users);
                }

              //  Redis cache
                if (_distributedCache.GetStringAsync(cachekey) != null)
                {
                    var usersList = _distributedCache.GetString(cachekey);
                    if (usersList != null)
                    {
                        var UList = System.Text.Json.JsonSerializer.Deserialize<IList<Users>>(usersList);
                        return Task.FromResult(UList);
                    }
                }

                //store in cache
                //_cache.Set(cachekey, users, new MemoryCacheEntryOptions
                //{
                //    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)

                //});

            }
            return Task.FromResult<IList<Users?>>(null);
        }

        public Task SetUsersListAsync(string cachekey, IList<Users>? users, TimeSpan memoryspan)
        {
           if(cachekey != null)
            {
                //In Memory cache
                _cache.Set(cachekey, users, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = memoryspan
                });

                //Redis cache
                var usersList = System.Text.Json.JsonSerializer.Serialize(users);
                _distributedCache.SetString(cachekey, usersList, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = memoryspan
                });
            }
            return Task.CompletedTask;

        }

       
    }
}
