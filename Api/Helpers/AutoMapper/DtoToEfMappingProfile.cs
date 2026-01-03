using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Api.Dtos;
using Api.Models;

namespace Api.Helpers.AutoMapper
{
    public class DtoToEfMappingProfile : Profile
    {
        public DtoToEfMappingProfile()
        {
            CreateMap<STAnnualExportsDto, STAnnualExports>();
            // CreateMap<CreateUserDto, User>();
        }
    }
}