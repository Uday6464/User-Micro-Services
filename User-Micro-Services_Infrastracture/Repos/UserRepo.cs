using Azure;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Micro_Services_Domain.Entity;
using User_Services_Domin.DTO;
using User_Services_Domin.Interface;
using Users_Servives_Infrastracture.DBContext;
using Users_Servives_Infrastracture.Exceptions;

namespace Users_Servives_Infrastracture.Repos
{
    public class UserRepo : IUser
    {
        private readonly UserDBContext _db;
        // private readonly ICacheServices _cache;
        public UserRepo(UserDBContext db, ICacheServices cache)
        {
            _db = db;
            //   _cache = cache;
        }
        public async Task<Users> AddUser(Users usr)
        {
            if(usr.name ==null || usr.email ==null) 
                throw new ArgumentNullException(nameof(usr));
            //using linq to test the method using inmemory database
             var provider = _db.Database.ProviderName;
            if (provider != null && provider.Contains("InMemory"))
            {
                var resu = await _db.users.AddAsync(usr);
                 await _db.SaveChangesAsync();
                    return resu.Entity;
            }
            //var res =await _db.users.AddAsync(usr);
            // await _db.SaveChangesAsync();
            else { 
            //using stored procedure
            var name = new SqlParameter("@name", usr.name);
            var email = new SqlParameter("@email", usr.email);
            var phone = new SqlParameter("@phone", usr.phone);
            var pwd = new SqlParameter("@passowrd", usr.passowrd);
            var rid = new SqlParameter("@roleId", usr.roleId);

            var res = await _db.Database.ExecuteSqlRawAsync("Exec SP_Insert_User @name, @email, @phone, @passowrd,@roleId", name, email, phone, pwd, rid);

            //cache remove
            // string cacheKey = "usersList";
            // await _cache.DeleteUsersListAsync(cacheKey);

            return usr;
            }
            return null;
        }

        public async Task<bool> DeleteUser(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException();
            }

            //using linq to test the method using inmemory database
            var provider = _db.Database.ProviderName;
            if (provider != null && provider.Contains("InMemory"))
            {
                var resu = await _db.users.FindAsync(id);

                if(resu == null)
                {
                    throw new UserNotFoundException(id);
                }
                
                
                if (resu != null)
                     _db.users.Remove(resu);
                   await _db.SaveChangesAsync();
                    return true;

                
            }
            else
            {
                //using stored procedure
                var param = new SqlParameter("@id", id);
                var res = await _db.Database.ExecuteSqlRawAsync("Exec SP_Delete_User @id", param);

                //cache remove
                //string cacheKey = "usersList";
                //await _cache.DeleteUsersListAsync(cacheKey);

                if (res > 0)
                    return true;

                throw new UserNotFoundException(id);
            }


            return false;


        }

        public async Task<Users> GetUserByIdAsync(Guid id)
        {
            if (Guid.Empty == id)
            {
                throw new ArgumentException();
            }

            //using linq to testing the method using inmemory database
            var provider = _db.Database.ProviderName;

            if (provider != null && provider.Contains("InMemory"))
            {
                var resu = await _db.users.FindAsync(id);

                if (resu != null) {
                    return resu;
                }
                else
                {
                    throw new UserNotFoundException(id);
                }
            }
            else
            {
                //var res = await _db.users.FindAsync(id);
                //if (res != null)
                //    // await _db.users.Where(x => x.ID == id).FirstOrDefaultAsync();            
                //    return res;

                //using stored procedure
                var param = new SqlParameter("@id", id);

                var res = await _db.users.FromSqlRaw("Exec SP_UserByID @id", param).AsNoTracking().ToListAsync();
                if (res != null)
                    return res[0];

                throw new UserNotFoundException(id);
            }
            return null;
        }



        public async Task<Users> updateUser(Guid id, Users usr)
        {
            if (Guid.Empty == id)
            {
                throw new ArgumentException();
            }

            //using linq to test the method using inmemory database

            var provider = _db.Database.ProviderName;
            if(provider != null && provider.Contains("InMemory"))
            {
                var resu = await _db.users.FindAsync(id);

                if (resu != null)
                {
                    resu.name = usr.name;
                    resu.email = usr.email;
                    resu.phone = usr.phone;
                    resu.passowrd = usr.passowrd;
                    _db.users.Update(resu);
                    await _db.SaveChangesAsync();
                }
                else
                {
                    throw new UserNotFoundException(id);
                }
                return resu;
            }
            //var res = await _db.users.FindAsync(id);

            //if (res != null)
            //{
            //    res.name = usr.name;
            //    res.email = usr.email;
            //    res.phone = usr.phone;
            //    res.passowrd = usr.passowrd;
            //    _db.users.Update(res);
            //    await _db.SaveChangesAsync();
            //}
            //return res;

            var uid = new SqlParameter("@id", id);
            var name = new SqlParameter("@name", usr.name);
            var phone = new SqlParameter("@phone", usr.phone);
            var email = new SqlParameter("@email", usr.email);
            var pwd = new SqlParameter("@passowrd", usr.passowrd);
            var rid = new SqlParameter("@roleId", usr.roleId);

            var res = await _db.Database.ExecuteSqlRawAsync("Exec SP_Update_User @id, @name, @email, @phone, @passowrd,@roleId", uid, name, email, phone, pwd, rid);

            //cache remove
            //string cacheKey = "usersList";
            //await _cache.DeleteUsersListAsync(cacheKey);


            if (res > 0)
                return usr;


            return null;

        }


        public async Task<IList<Users>?> GetUsersAsync()
        {
            // var res = await _db.users.ToListAsync();

            // string cacheKey = "usersList";

            //getting users from imemory cache
            //var cacheRes= await _cache.GetUsersAsync(cacheKey);
            //if(cacheRes.Count > 0)
            //{
            //    return cacheRes;
            //}
            //else
            //{
            //Users from DB call
            //stored procedure
            var res = await _db.users.FromSqlRaw("Exec SP_allUsers").ToListAsync();
          // var res = await _db.users.AsNoTracking().ToListAsync();

            //caching the users list in imemory cache for future use
            if (res != null)
                // await _cache.SetUsersListAsync(cacheKey, res, TimeSpan.FromMinutes(5));
                return res;
            // }

            return new List<Users>();

        }
    }
}
