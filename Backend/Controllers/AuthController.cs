using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Retail_and_Wholesale.DTOs.Request;
using Retail_and_Wholesale.Service.Interface;
using Retail_and_Wholscale.Helpers;

namespace Retail_and_Wholesale.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService) => _authService = authService;

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request) => ApiResponse.Success(await _authService.LoginAsync(request), "Login successful");

        [Authorize]
        [HttpPost("logout")]
        public IActionResult Logout() => ApiResponse.Success(null, "Logged out successfully");

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequestDto request)
        {
            var username = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value ?? User.Identity?.Name;
            await _authService.ChangePasswordAsync(username ?? string.Empty, request);
            return ApiResponse.Success(null, "Password changed successfully.");
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordRequestDto request)
        {
            var otp = await _authService.RequestPasswordResetAsync(request);
            var data = new Dictionary<string, string> { ["message"] = "Verification code sent." };
            if (otp is not null) data["developmentOtp"] = otp;
            return ApiResponse.Success(data, "Verification code sent.");
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequestDto request)
        {
            await _authService.ResetPasswordAsync(request);
            return ApiResponse.Success(null, "Password reset successfully.");
        }

        [HttpPost("{provider}/login")]
        public async Task<IActionResult> SocialLogin(string provider, SocialLoginRequest request) => ApiResponse.Success(await _authService.SocialLoginAsync(provider, request.AccessToken), "Login successful");

        public class SocialLoginRequest { public required string AccessToken { get; set; } }
    }
}
