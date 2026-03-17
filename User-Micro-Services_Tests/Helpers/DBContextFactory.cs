using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Users_Servives_Infrastracture.DBContext;

namespace User_Micro_Services_Tests.Helpers
{
    public static class DBContextFactory
    {
        public static UserDBContext Create()
        {
            var options = new DbContextOptionsBuilder<UserDBContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new UserDBContext(options);
        }
    }
}
