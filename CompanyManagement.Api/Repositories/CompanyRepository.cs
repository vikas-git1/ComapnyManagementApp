using CompanyManagement.Api.Data;
using CompanyManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Api.Repositories
{
    public class CompanyRepository: ICompanyRepository
    {
        private readonly ApplicationDbContext _context;
        public CompanyRepository(ApplicationDbContext context)
        { 
         _context = context;
        }

        public async Task<List<Company>> GetAllCompaniesAsync()
        {
            return await _context.Companies.ToListAsync();
        }

        public async Task<Company?> GetCompanyByIdAsync(int id)
        {
          return await _context.Companies.FindAsync(id);
        }

        public async Task<Company> CreateCompanyAsync(Company company)
        {
            await _context.Companies.AddAsync(company);
            await _context.SaveChangesAsync();
            return company;
        }

        public async Task<Company?> UpdateCompanyAsync(int id, Company company)
        {
            var existingCompany = await _context.Companies.FindAsync(id);
            if(existingCompany == null) { return null; }

            existingCompany.Name = company.Name;
            existingCompany.MainAddress = company.MainAddress;
            existingCompany.SaleAddress = company.SaleAddress;
            existingCompany.PinCode = company.PinCode;
            existingCompany.ContactNumber = company.ContactNumber;
            existingCompany.Email = company.Email;
            await _context.SaveChangesAsync();

            return existingCompany;
        }

        public async Task<bool> DeleteCompanyAsync(int id)
        {
            var existingCompany = await _context.Companies.FindAsync(id);
            if (existingCompany == null) return false;
             _context.Companies.Remove(existingCompany);
            await _context.SaveChangesAsync();
            return true;
        }


    }
}
