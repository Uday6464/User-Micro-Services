using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Micro_Services_Domain.Entity;


namespace Users_Servives_Infrastracture.DBContext
{
    public class UserDBContext : DbContext
    {
        public UserDBContext(DbContextOptions<UserDBContext> options) : base(options)
        {
            var databsecreator = Database.GetService<IDatabaseCreator>() as IRelationalDatabaseCreator;

            if (databsecreator != null)

            {
                if (!databsecreator.CanConnect()) { databsecreator.Create(); }
                if (!databsecreator.Exists())
                {
                    databsecreator.Create();
                }
                if (!databsecreator.HasTables())
                {
                    databsecreator.CreateTables();
                }

            }
        }

        public DbSet<Users> users { get; set; }

        public DbSet<role> roles { get; set; }
    }
}
