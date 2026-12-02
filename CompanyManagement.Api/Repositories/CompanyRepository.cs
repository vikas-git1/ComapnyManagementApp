
using CompanyManagement.Api.Data;
using CompanyManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Api.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly ApplicationDbContext _context;

        public CompanyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL COMPANIES
        public async Task<List<Company>> GetAllCompaniesAsync()
        {
            return await _context.Companies.ToListAsync();
        }

        // GET COM`PANY BY ID
        public async Task<Company?> GetCompanyByIdAsync(int id)
        {
            return await _context.Companies.FindAsync(id);
        }

        // CREATE COMPANY
        public async Task<Company> CreateCompanyAsync(Company company)
        {
            await _context.Companies.AddAsync(company);
            await _context.SaveChangesAsync();

            return company;
        }

        // UPDATE COMPANY
        public async Task<Company?> UpdateCompanyAsync(int id, Company company)
        {
            var existingCompany = await _context.Companies.FindAsync(id);

            if (existingCompany == null)
            {
                return null;
            }

            existingCompany.Name = company.Name;
            existingCompany.MainAddress = company.MainAddress;
            existingCompany.SaleAddress = company.SaleAddress;
            existingCompany.PinCode = company.PinCode;
            existingCompany.ContactNumber = company.ContactNumber;
            existingCompany.Email = company.Email;

            // Update image paths
            existingCompany.LogoUrl = company.LogoUrl;
            existingCompany.BackgroundImageUrl = company.BackgroundImageUrl;

            await _context.SaveChangesAsync();

            return existingCompany;
        }

        // DELETE COMPANY
        public async Task<bool> DeleteCompanyAsync(int id)
        {
            var existingCompany = await _context.Companies.FindAsync(id);

            if (existingCompany == null)
            {
                return false;
            }

            _context.Companies.Remove(existingCompany);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
