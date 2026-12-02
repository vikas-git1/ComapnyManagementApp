
namespace CompanyManagement.Api.Models
{
    public class Company
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string MainAddress { get; set; } = string.Empty;

        public string SaleAddress { get; set; } = string.Empty;

        public string PinCode { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime CreateDate { get; set; } = DateTime.UtcNow;

        // Image paths
        public string? LogoUrl { get; set; }

        public string? BackgroundImageUrl { get; set; }
    }
}
