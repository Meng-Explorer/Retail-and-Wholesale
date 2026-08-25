using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail_and_Wholesale.Domain.Models
{
    [Table("ItemMasters")]
    public class ItemMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ItemId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public required string ItemCode { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "varchar(100)")]
        public required string ItemName { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public required string Category { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public required string BaseUnit { get; set; }

        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? Barcode { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<ItemPrice> ItemPrices { get; set; } = new List<ItemPrice>();
    }
}
