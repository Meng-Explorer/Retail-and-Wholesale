using Retail_and_Wholesale.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail_and_Wholesale.Domain.Models
{
    [Table("ItemPrices")]
    public class ItemPrice
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ItemPriceId { get; set; }

        public int ItemId { get; set; }
        public ChannelType ChannelType { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public required string UnitOfMeasure { get; set; }

        [Column(TypeName = "numeric(18,3)")]
        public decimal ConversionFactor { get; set; } = 1;

        [Column(TypeName = "numeric(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "numeric(18,3)")]
        public decimal MinOrderQty { get; set; }

        [ForeignKey(nameof(ItemId))]
        public ItemMaster? Item { get; set; }
    }
}
