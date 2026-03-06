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

namespace Users_Servives_Infrastracture
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Register your infrastructure services here
            // connection string
            services.AddDbContext<UserDBContext>(options => options.UseSqlServer(configuration.GetConnectionString("Myconnection")));
            //services = services.AddDbContext<DBContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Register repositories and other services
            services.AddScoped<IUser, UserRepo>();
             services.AddScoped<IAuthentication, AuthenticationRepository>();
             services.AddScoped<ICacheServices, CacheServices>();
             services.AddScoped<JwtServices>();


            return services;
        }
    }
}
