using System.ComponentModel.DataAnnotations;

namespace Retail_and_Wholesale.DTOs.Request
{
    public class LoginRequestDto
    {
        [Required] public required string Username { get; set; }
        [Required] public required string Password { get; set; }
    }

    public class ChangePasswordRequestDto
    {
        [Required] public required string CurrentPassword { get; set; }
        [Required, MinLength(8)] public required string NewPassword { get; set; }
        [Required] public required string ConfirmPassword { get; set; }
    }

    public class ForgotPasswordRequestDto
    {
        [Required, EmailAddress] public required string Email { get; set; }
    }

    public class ResetPasswordRequestDto
    {
        [Required, EmailAddress] public required string Email { get; set; }
        [Required, StringLength(6, MinimumLength = 6)] public required string Otp { get; set; }
        [Required, MinLength(8)] public required string NewPassword { get; set; }
        [Required] public required string ConfirmPassword { get; set; }
    }
}
