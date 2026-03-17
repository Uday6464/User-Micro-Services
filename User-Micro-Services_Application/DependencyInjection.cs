using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using User_Micro_Services_Application.Services;
using User_Micro_Services_Domain.Interface;

namespace User_Micro_Services_Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Register your application services here
             services.AddScoped<IUserServices, UserServices>();
            return services;
        }
    }
}
