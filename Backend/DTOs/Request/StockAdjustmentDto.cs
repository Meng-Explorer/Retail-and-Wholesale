namespace Retail_and_Wholesale.DTOs.Request
{
    public class StockAdjustmentDto
    {
        public int StoreId { get; set; }
        public int ItemId { get; set; }
        public decimal Qty { get; set; }
        public string? Reason { get; set; }
    }
}
