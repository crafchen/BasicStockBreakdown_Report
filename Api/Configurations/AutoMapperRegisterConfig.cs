using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Helpers.AutoMapper;
using AutoMapper;

namespace Api.Configurations
{
    public static class AutoMapperRegisterConfig
    {
        public static void AddAutoMapperCongfiguration(this IServiceCollection services)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));

            services.AddScoped<IMapper>(sp =>
            {
                return new Mapper(AutoMapperConfig.RegisterMappings());
            });

            services.AddSingleton(AutoMapperConfig.RegisterMappings());
        }
    }
}