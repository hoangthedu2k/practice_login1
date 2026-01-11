using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using practice_login1.Application.Commons.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practice_login1.Application
{
    public static class DependenceInjection
    {
       public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            // Application layer specific service registrations can be added here in the future.
           services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependenceInjection).Assembly));
           
            return services;
        }
    }
}
