using AutoMapper;
using CompanyManagement.Api.DTOs;
using CompanyManagement.Api.Models;

namespace CompanyManagement.Api.Mapping
{
    public class CompanyMappingProfile: Profile
    {
        public CompanyMappingProfile()
        {
            CreateMap<Company, CompanyDto>();
            CreateMap<CreateCompanyDto, Company>();
            CreateMap<UpdateCompanyDto, Company>();
        }
    }
}
