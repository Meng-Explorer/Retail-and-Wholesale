using Retail_and_Wholesale.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail_and_Wholesale.Domain.Models
{
    [Table("StockTransactions")]
    public class StockTransaction
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TransactionId { get; set; }

        public int ItemId { get; set; }
        public int StoreId { get; set; }
        public TransactionType TransactionType { get; set; }

        [Column(TypeName = "numeric(18,3)")]
        public decimal Qty { get; set; }

        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? RefNo { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(ItemId))]
        public ItemMaster? Item { get; set; }

        [ForeignKey(nameof(StoreId))]
        public Store? Store { get; set; }
    }
}
