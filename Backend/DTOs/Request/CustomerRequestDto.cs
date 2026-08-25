using Retail_and_Wholesale.Domain.Enums;

namespace Retail_and_Wholesale.DTOs.Request
{
    public class CustomerRequestDto
    {
        public required string CustomerCode { get; set; }
        public required string CustomerName { get; set; }
        public CustomerType CustomerType { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? TaxId { get; set; }
        public decimal CreditLimit { get; set; }
        public int CreditTerms { get; set; }
        public int? DefaultStoreId { get; set; }
        public bool IsActive { get; set; }
    }
}
