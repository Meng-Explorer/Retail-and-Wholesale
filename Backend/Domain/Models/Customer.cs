using Retail_and_Wholesale.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail_and_Wholesale.Domain.Models
{
    [Table("Customers")]
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public required string CustomerCode { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "varchar(100)")]
        public required string CustomerName { get; set; }

        public CustomerType CustomerType { get; set; }

        [MaxLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string? Phone { get; set; }

        [MaxLength(100)]
        [Column(TypeName = "varchar(100)")]
        public string? Email { get; set; }

        [MaxLength(200)]
        [Column(TypeName = "varchar(200)")]
        public string? Address { get; set; }

        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? TaxId { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal CreditLimit { get; set; }

        public int CreditTerms { get; set; }

        [Column(TypeName = "numeric(18,2)")]
        public decimal CurrentBalance { get; set; }

        public int? DefaultStoreId { get; set; }

        public bool IsActive { get; set; } = true;

        [ForeignKey(nameof(DefaultStoreId))]
        public Store? DefaultStore { get; set; }
    }
}
