using AutoMapper;
using CompanyManagement.Api.DTOs;
using CompanyManagement.Api.Models;
using CompanyManagement.Api.Repositories;

namespace CompanyManagement.Api.Services
{
    public class CompanyService:ICompanyService
    {
        private readonly ICompanyRepository _repo;
        private readonly IMapper _mapper;
        public CompanyService(ICompanyRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<CompanyDto>> GetAllCompaniesAsync()
        {
            var companies = await _repo.GetAllCompaniesAsync();
            return _mapper.Map<List<CompanyDto>>(companies);
        }

        public async Task<CompanyDto?> GetCompanyByIdAsync(int id)
        {
            var company = await _repo.GetCompanyByIdAsync(id);
            return company == null ? null : _mapper.Map<CompanyDto>(company);
        }

        public async Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto dto)
        {
            var company =  _mapper.Map<Company>(dto);
            var createdCompany = await _repo.CreateCompanyAsync(company);
            return _mapper.Map<CompanyDto>(createdCompany);
        }

        public async Task<CompanyDto?> UpdateCompanyAsync(int id, UpdateCompanyDto dto)
        {
            var company = _mapper.Map<Company>(dto);
            var updatedCompany = await _repo.UpdateCompanyAsync(id, company);
            return updatedCompany == null ? null : _mapper.Map<CompanyDto>(updatedCompany);
        }

        public async Task<bool> DeleteCompanyAsync(int id)
        {
            return await _repo.DeleteCompanyAsync(id);
        }

        public async Task<bool> Hello()
        {
            return true;
        }
    }
}
