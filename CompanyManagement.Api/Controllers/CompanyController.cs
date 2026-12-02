
using CompanyManagement.Api.DTOs;
using CompanyManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _service;

        public CompanyController(ICompanyService service)
        {
            _service = service;
        }

        // GET ALL COMPANIES
        [HttpGet]
        public async Task<IActionResult> GetAllCompanies()
        {
            var companies = await _service.GetAllCompaniesAsync();
            return Ok(companies);
        }

        // GET COMPANY BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompanyById(int id)
        {
            var company = await _service.GetCompanyByIdAsync(id);

            return company != null
                ? Ok(company)
                : NotFound();
        }

        // CREATE COMPANY WITH IMAGES
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateCompany(
            [FromForm] CreateCompanyDto dto)
        {
            var createdCompany =
                await _service.CreateCompanyAsync(dto);

            return CreatedAtAction(
                nameof(GetCompanyById),
                new { id = createdCompany.Id },
                createdCompany
            );
        }

        // UPDATE COMPANY WITH OPTIONAL IMAGES
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateCompany(
            int id,
            [FromForm] UpdateCompanyDto dto)
        {
            var updatedCompany =
                await _service.UpdateCompanyAsync(id, dto);

            return updatedCompany == null
                ? NotFound()
                : Ok(updatedCompany);
        }

        // DELETE COMPANY
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            var deletedCompany =
                await _service.DeleteCompanyAsync(id);

            return deletedCompany
                ? NoContent()
                : NotFound();
        }
    }
}
