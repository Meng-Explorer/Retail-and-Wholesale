using Retail_and_Wholesale.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail_and_Wholesale.Domain.Models
{
    [Table("StockTransfers")]
    public class StockTransfer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TransferId { get; set; }

        public int FromStoreId { get; set; }
        public int ToStoreId { get; set; }
        public int ItemId { get; set; }

        [Column(TypeName = "numeric(18,3)")]
        public decimal Qty { get; set; }

        public TransferStatus Status { get; set; }
        public DateTime RequestedDate { get; set; }
        public DateTime? ReceivedDate { get; set; }

        [ForeignKey(nameof(FromStoreId))]
        public Store? FromStore { get; set; }

        [ForeignKey(nameof(ToStoreId))]
        public Store? ToStore { get; set; }

        [ForeignKey(nameof(ItemId))]
        public ItemMaster? Item { get; set; }
    }
}
