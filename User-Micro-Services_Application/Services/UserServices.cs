using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Micro_Services_Domain.Entity;
using User_Micro_Services_Domain.Interface;
using User_Services_Domin.DTO;
using User_Services_Domin.Interface;

namespace User_Micro_Services_Application.Services
{
    public class UserServices : IUserServices
    {
        private readonly IUser _userRepository;
        private readonly ICacheServices _cacheServices;
        public UserServices(IUser userRepository, ICacheServices cacheServices)
        {
            _userRepository = userRepository;
            _cacheServices = cacheServices;
        }

        public Task<Users> AddUser(Users usr)
        {
            if (usr == null)
            {
                throw new ArgumentNullException(nameof(usr));
            }

            //remove data from cache
            if(_cacheServices != null)
            {
                string cacheKey = "usersList";
                _cacheServices.DeleteUsersListAsync(cacheKey);
            }
            

            return _userRepository.AddUser(usr);
        }

        public Task<bool> DeleteUser(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException("Invalid user id", nameof(id));
            }

            //remove data from cache
            string cacheKey = "usersList";
            _cacheServices.DeleteUsersListAsync(cacheKey);

            return _userRepository.DeleteUser(id);
        }

        public Task<Users> GetUserByIdAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Invalid user id", nameof(id));
            }
            return _userRepository.GetUserByIdAsync(id);
        }

        public async Task<IList<Users>> GetUsersAsync()
        {
            //return all users from cache if available
            string cacheKey = "usersList";

            var  Clist =await _cacheServices.GetUsersAsync(cacheKey);
            if (Clist != null)
                return Clist;


            //if not in cache, get from repository and set cache
            var list = await _userRepository.GetUsersAsync();

            // Set the retrieved list in cache for future requests
            if (list != null)
                await _cacheServices.SetUsersListAsync(cacheKey, list,TimeSpan.FromMinutes(5));

            return list;
        }

        public Task<Users> UpdateUserAsync(Guid id, Users usr)
        {

            if (id == Guid.Empty)
            {
                throw new ArgumentException("Invalid user id", nameof(id));
            }
            if (usr == null)
            {
                throw new ArgumentNullException(nameof(usr));
            }

            //remove data from cache
            string cacheKey = "usersList";
            _cacheServices.DeleteUsersListAsync(cacheKey);

            return _userRepository.updateUser(id, usr);
        }
    }
}
