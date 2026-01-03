using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Configurations
{
    public static class DatabaseConfig
    {
        public static void AddDatabaseConfigurations(this IServiceCollection services, IConfiguration configuration)
        {
            var are = configuration.GetSection("AppSettings:Area").Value;
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }
            services.AddDbContext<DBContext>(options =>
            {
               options.UseSqlServer(configuration.GetConnectionString($"{are}_DefaultConnection"));
            });
        }
    }
}