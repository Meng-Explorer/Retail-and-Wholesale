using Retail_and_Wholesale.Domain.Enums;
using System.Collections.Generic;

namespace Retail_and_Wholesale.DTOs.Request
{
    public class OrderCreateRequestDto
    {
        public int StoreId { get; set; }
        public int CustomerId { get; set; }
        public ChannelType ChannelType { get; set; }
        
        public List<OrderDetailRequestDto> Details { get; set; } = new();
    }

    public class OrderDetailRequestDto
    {
        public int ItemId { get; set; }
        public decimal Qty { get; set; }
        public string UnitOfMeasure { get; set; } = string.Empty;
        public ChannelType? ChannelType { get; set; }
    }
}
