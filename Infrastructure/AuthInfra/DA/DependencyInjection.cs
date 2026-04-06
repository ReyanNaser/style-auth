using DA.AppDbContexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDALayer(this IServiceCollection services, IConfiguration configuration)
        {
            services
                .AddDbContext(configuration)
                .AddUOW();
            Console.WriteLine($"[Info]----->{nameof(AddDALayer)} service added");
            return services;
        }
        public static IServiceCollection AddDbContext(this IServiceCollection services, IConfiguration configuration)
        {
        
            var DBhost=Environment.GetEnvironmentVariable("DBHost")?? "Host=localhost;Port=5432;Database=OakenAuth;Username=identity;Password=identity";
            ArgumentNullException.ThrowIfNullOrEmpty(DBhost, "please add env:DBhost value");
            services.AddDbContext<AppDbContext>(
                options => options.UseNpgsql(DBhost)
                );

           
            
            
            return services;
        }
        public static IServiceCollection AddUOW(this IServiceCollection services)
        {



            services.TryAddScoped<IUnitOfWork, UnitOfWork>();



            return services;
        }
    }
}
