using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Micro_Services_Domain.Entity;

namespace User_Micro_Services_Tests.Mock_Data
{
    public class MoqData
    {
        //All Users
        public Task<List<Users?>> GetMockUsersAsync()
        {
            List<Users?> users = new List<Users?>()
        {
            new Users()
            {
                ID=Guid.NewGuid(),
                name="John Doe",
                email="John@mail.com",
                phone="1234567890",
                passowrd="password",
                cDate=DateTime.Now,
                uDate=DateTime.Now,
                roleId=Guid.NewGuid(),
                rToken="token",
            }
        };
            return Task.FromResult(users);
        }

        //Single User
        public Task<Users?> GetMockUserAsync()
        {
            Users? user = new Users()
            {
                ID = Guid.NewGuid(),
                name = "John Doe",
                email = "John@mail.com",
                phone = "1234567890",
                passowrd = "password",
                cDate = DateTime.Now,
                uDate = DateTime.Now,
                roleId = Guid.NewGuid(),
                rToken = "token",
            };

            return Task.FromResult(user);
        }

    }
}
