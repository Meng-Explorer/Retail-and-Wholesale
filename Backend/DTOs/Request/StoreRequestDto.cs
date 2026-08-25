using Retail_and_Wholesale.Domain.Enums;

namespace Retail_and_Wholesale.DTOs.Request
{
    public class StoreRequestDto
    {
        public required string StoreCode { get; set; }
        public required string StoreName { get; set; }
        public StoreType StoreType { get; set; }
        public string? Address { get; set; }
        public string? Province { get; set; }
        public string? Phone { get; set; }
        public bool IsActive { get; set; }
    }
}
