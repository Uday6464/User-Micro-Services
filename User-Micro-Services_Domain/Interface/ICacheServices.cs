using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using User_Micro_Services_Domain.Entity;


namespace User_Services_Domin.Interface
{
    public interface ICacheServices
    {
        Task<IList<Users?>> GetUsersAsync(string cachekey);
        Task SetUsersListAsync(string cachekey, IList<Users>? users, TimeSpan memoryspan);
        Task DeleteUsersListAsync(string cachekey);
    }
}
