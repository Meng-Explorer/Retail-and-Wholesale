using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Retail_and_Wholesale.Domain.Enums;

namespace Retail_and_Wholesale.Domain.Models
{
    [Table("Stores")]
    public class Store
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StoreId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public required string StoreCode { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "varchar(100)")]
        public required string StoreName { get; set; }

        public StoreType StoreType { get; set; }

        [MaxLength(200)]
        [Column(TypeName = "varchar(200)")]
        public string? Address { get; set; }

        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? Province { get; set; }

        [MaxLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string? Phone { get; set; }
        
        public bool IsActive { get; set; } = true;

        public ICollection<StockBalance> StockBalances { get; set; } = new List<StockBalance>();

    }
}
