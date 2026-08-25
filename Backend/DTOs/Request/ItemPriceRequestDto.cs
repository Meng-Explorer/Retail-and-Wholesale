namespace Retail_and_Wholesale.DTOs.Request
{
    public class ItemPriceRequestDto
    {
        public required string ChannelType { get; set; }
        public required string UnitOfMeasure { get; set; }
        public decimal ConversionFactor { get; set; }
        public decimal Price { get; set; }
        public decimal MinOrderQty { get; set; }
    }
}
