using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Micro_Services_Domain.Entity;
using User_Services_Domin.DTO;


namespace User_Services_Domin.Interface
{
    public interface IUser
    {
        Task<IList<Users>?> GetUsersAsync();

        Task<Users> GetUserByIdAsync(Guid id);

        Task<AddUserDTO> AddUser(AddUserDTO usr);

        Task<Users> updateUser(Guid id, Users usr);

        Task<bool> DeleteUser(Guid id);
    }
}
