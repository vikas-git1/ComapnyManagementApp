namespace CompanyManagement.Api.DTOs
{
    public class CreateCompanyDto
    {
      

        public string Name { get; set; } = string.Empty;

        public string MainAddress { get; set; } = string.Empty;

        public string SaleAddress { get; set; } = string.Empty;

        public string PinCode { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public IFormFile? Logo { get; set; }

        public IFormFile? BackgroundImage { get; set; }


    }
}
