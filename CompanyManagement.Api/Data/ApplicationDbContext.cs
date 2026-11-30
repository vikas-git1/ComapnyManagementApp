using CompanyManagement.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Api.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            :base(options)
        {

        }

        public DbSet<Company> Companies { get; set; }
    }
}
