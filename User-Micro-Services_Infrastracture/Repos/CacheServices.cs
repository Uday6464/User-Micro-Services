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
        public CacheServices(IMemoryCache cache)
        {
            _cache = cache;
        }

        public Task DeleteUsersListAsync(string cachekey)
        {
            _cache.Remove(cachekey);
            return Task.CompletedTask;
        }

        public Task<List<Users?>> GetUsersAsync(string cachekey)
        {

            if (cachekey != null)
            {
                if (_cache.TryGetValue(cachekey, out List<Users?> users))
                {
                    return Task.FromResult(users);
                }

                //store in cache
                //_cache.Set(cachekey, users, new MemoryCacheEntryOptions
                //{
                //    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                    
                //});

            }
            return Task.FromResult(new List<Users?>());
        }

        public Task SetUsersListAsync(string cachekey, List<Users>? users, TimeSpan memoryspan)
        {
           if(cachekey != null)
            {
                _cache.Set(cachekey, users, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = memoryspan
                });
            }
            return Task.CompletedTask;

        }
    }
}
