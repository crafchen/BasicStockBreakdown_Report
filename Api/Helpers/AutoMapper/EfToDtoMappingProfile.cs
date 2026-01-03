using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Dtos;
using Api.Models;
using AutoMapper;

namespace Api.Helpers.AutoMapper
{
    public class EfToDtoMappingProfile: Profile
    {
        public EfToDtoMappingProfile()
        {
            // Add your mapping configurations here
            // For example:
            CreateMap<STAnnualExports, STAnnualExportsDto>();
        }
    }
}