namespace Retail_and_Wholesale.DTOs.Request
{
    public class StockTransferRequestDto
    {
        public int FromStoreId { get; set; }
        public int ToStoreId { get; set; }
        public int ItemId { get; set; }
        public decimal Qty { get; set; }
    }
}
