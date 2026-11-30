using CompanyManagement.Api.DTOs;

namespace CompanyManagement.Api.Services
{
    public interface ICompanyService
    {
        Task<List<CompanyDto>> GetAllCompaniesAsync();
        Task<CompanyDto?> GetCompanyByIdAsync(int id);

        Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto dto);

        Task<CompanyDto?> UpdateCompanyAsync(int id, UpdateCompanyDto dto);

        Task<bool> DeleteCompanyAsync(int id);
    }
}
