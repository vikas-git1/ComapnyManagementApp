using CompanyManagement.Api.Models;

namespace CompanyManagement.Api.Repositories
{
    public interface ICompanyRepository
    {
        Task<List<Company>> GetAllCompaniesAsync();

        Task<Company?> GetCompanyByIdAsync(int id);

        Task<Company> CreateCompanyAsync(Company company);

        Task<Company?> UpdateCompanyAsync(int id, Company company);

        Task<bool> DeleteCompanyAsync(int id);
    }
}
