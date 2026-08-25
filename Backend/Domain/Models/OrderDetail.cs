using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail_and_Wholesale.Domain.Models
{
    [Table("OrderDetails")]
    public class OrderDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderDetailId { get; set; }

        public int OrderId { get; set; }
        
        public int ItemId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public required string UnitOfMeasure { get; set; }

        [Column(TypeName = "numeric(18,3)")]
        public decimal Qty { get; set; }

        [Column(TypeName = "numeric(18,3)")]
        public decimal ConversionFactor { get; set; } = 1;

        [Column(TypeName = "numeric(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal LineTotal { get; set; }

        [ForeignKey(nameof(OrderId))]
        public Invoice? Invoice { get; set; }

        [ForeignKey(nameof(ItemId))]
        public ItemMaster? Item { get; set; }
    }
}
