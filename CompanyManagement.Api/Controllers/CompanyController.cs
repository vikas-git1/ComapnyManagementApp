using CompanyManagement.Api.DTOs;
using CompanyManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController: ControllerBase
    {
        private readonly ICompanyService _service;
        public CompanyController(ICompanyService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCompanies()
        {
            var companies = await _service.GetAllCompaniesAsync();
            return Ok(companies);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompanyById(int id)
        {
            var company = await _service.GetCompanyByIdAsync(id);
            return company != null ? Ok(company) : NotFound();
        }

        [HttpPost]

        public async Task<IActionResult> CreateCompany(CreateCompanyDto dto)
        {
            var createdCompany = await _service.CreateCompanyAsync(dto);
            return CreatedAtAction(
                 nameof(GetCompanyById),
                 new { id = createdCompany.Id },
                 createdCompany
             );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCompany(int id, UpdateCompanyDto dto)
        {
            var updatedCompany = await _service.UpdateCompanyAsync(id, dto);
            return updatedCompany == null ? NotFound() : Ok(updatedCompany);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            var deletedCompany = await _service.DeleteCompanyAsync(id);
            return deletedCompany == true ? NoContent() : NotFound();
        }
    }
}
