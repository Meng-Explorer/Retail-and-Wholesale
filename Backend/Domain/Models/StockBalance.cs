using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail_and_Wholesale.Domain.Models
{
    [Table("StockBalances")]
    [PrimaryKey(nameof(ItemId), nameof(StoreId))]
    public class StockBalance
    {
        public int ItemId { get; set; }
        public int StoreId { get; set; }
        public decimal QtyOnHand { get; set; }
        public decimal ReorderLevel { get; set; }

        public ItemMaster? Item { get; set; }
        public Store? Store { get; set; }

    }
}

