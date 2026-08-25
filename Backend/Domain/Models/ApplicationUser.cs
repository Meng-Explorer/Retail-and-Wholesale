using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retail_and_Wholesale.Domain.Models
{
    [Table("ApplicationUsers")]
    public class ApplicationUser
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ApplicationUserId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "varchar(100)")]
        public required string Username { get; set; }

        [Required]
        [MaxLength(40)]
        [Column(TypeName = "varchar(40)")]
        public required string Provider { get; set; }

        [Required]
        [MaxLength(200)]
        [Column(TypeName = "varchar(200)")]
        public required string ProviderUserId { get; set; }

        [Required]
        [MaxLength(200)]
        [Column(TypeName = "varchar(200)")]
        public required string Email { get; set; }

        [Required]
        [MaxLength(120)]
        [Column(TypeName = "varchar(120)")]
        public required string DisplayName { get; set; }

        [MaxLength(500)]
        public string? PasswordHash { get; set; }

        [MaxLength(500)]
        public string? AvatarUrl { get; set; }

        public DateTime LastLoginAtUtc { get; set; } = DateTime.UtcNow;

        [MaxLength(128)]
        public string? PasswordResetCodeHash { get; set; }

        public DateTime? PasswordResetCodeExpiresAtUtc { get; set; }
    }
}
