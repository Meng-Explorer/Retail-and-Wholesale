namespace Retail_and_Wholesale.DTOs.Response
{
    public class ItemPriceResponseDto
    {
        public int ItemPriceId { get; set; }
        public int ItemId { get; set; }
        public required string ChannelType { get; set; }
        public required string UnitOfMeasure { get; set; }
        public decimal ConversionFactor { get; set; }
        public decimal Price { get; set; }
        public decimal MinOrderQty { get; set; }
    }
}
