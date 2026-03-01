using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Micro_Services_Domain.Entity;


namespace Users_Servives_Infrastracture.DBContext
{
    public  class UserDBContext :DbContext
    {
        public UserDBContext(DbContextOptions<UserDBContext> options) :base(options)
        {
                
        }

        public DbSet<Users> users { get; set; }

        public DbSet<role> roles { get; set; }
    }
}
