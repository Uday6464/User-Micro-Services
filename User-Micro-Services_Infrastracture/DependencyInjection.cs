using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Users_Servives_Infrastracture.DBContext;
using User_Services_Domin.Interface;
using Users_Servives_Infrastracture.Repos;
using User_Micro_Services_Domain.Interface;

namespace Users_Servives_Infrastracture
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            // Register your infrastructure services here
            // connection string
            var DB_Host = Environment.GetEnvironmentVariable("DB_Host");
            var DB_Name= Environment.GetEnvironmentVariable("DB_Name");
            var DB_User = Environment.GetEnvironmentVariable("DB_User");
            var DB_Pwd= Environment.GetEnvironmentVariable("DB_Pwd");
            var connectionString= $"Server={DB_Host};Database={DB_Name};User Id={DB_User};Password={DB_Pwd};Encrypt=True;TrustServerCertificate=True;";
            
            services.AddDbContext<UserDBContext>(options => options.UseSqlServer(connectionString, sqloptions =>
            {
                sqloptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(10),
                    errorNumbersToAdd:null
                    );
            }));
            //services = services.AddDbContext<DBContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Register repositories and other services
            services.AddScoped<IUser, UserRepo>();
             services.AddScoped<IAuthentication, AuthenticationRepository>();
             services.AddScoped<ICacheServices, CacheServices>();
             services.AddScoped<JwtServices>();
           // services.AddScoped<IUserServices, UserSer>();
            


            return services;
        }
    }
}
