using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Micro_Services_Domain.Entity;
using User_Services_Domin.DTO;

namespace User_Micro_Services_Domain.Interface
{
    public  interface IUserServices
    {
        public Task<IList<Users>> GetUsersAsync();

        public Task<Users> GetUserByIdAsync(Guid id);

        public Task<Users> AddUser(Users usr);

        public Task<bool> DeleteUser(Guid id);

        public Task<Users> UpdateUserAsync(Guid id, Users usr);
    }
}
