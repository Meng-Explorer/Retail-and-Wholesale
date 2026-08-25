namespace Retail_and_Wholesale.DTOs.Response
{
    public class ItemMasterResponseDto
    {
        public int ItemId { get; set; }
        public required string ItemCode { get; set; }
        public required string ItemName { get; set; }
        public required string Category { get; set; }
        public required string BaseUnit { get; set; }
        public string? Barcode { get; set; }
        public bool IsActive { get; set; }
    }
}
