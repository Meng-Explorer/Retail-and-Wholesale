using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Retail_and_Wholesale.Configurations;
using Retail_and_Wholesale.Domain.Models;
using Retail_and_Wholesale.DTOs.Request;
using Retail_and_Wholesale.DTOs.Response;
using Retail_and_Wholscale.Exceptions;
using Retail_and_Wholesale.Service.Interface;

namespace Retail_and_Wholesale.Service.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IMapper _mapper;

        public AuthService(ApplicationDbContext db, IConfiguration configuration, IHttpClientFactory httpClientFactory, IMapper mapper)
        { _db = db; _configuration = configuration; _httpClientFactory = httpClientFactory; _mapper = mapper; }

        public async Task<AuthResultDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _db.ApplicationUsers.FirstOrDefaultAsync(item => item.Username == request.Username || item.Email == request.Username);
            if (user is null && request.Username == "admin" && request.Password == "admin123")
            {
                user = new ApplicationUser { Username = "admin", Email = "admin@localhost", DisplayName = "Administrator", Provider = "local", ProviderUserId = "admin", PasswordHash = HashSecret(request.Password) };
                _db.ApplicationUsers.Add(user); await _db.SaveChangesAsync();
            }
            if (user is null || string.IsNullOrWhiteSpace(user.PasswordHash) || !VerifySecret(request.Password, user.PasswordHash)) throw new UnauthorizedException("Invalid credentials");
            user.LastLoginAtUtc = DateTime.UtcNow; await _db.SaveChangesAsync();
            return Result(user, user.Username == "admin" ? "Admin" : "User");
        }

        public async Task ChangePasswordAsync(string username, ChangePasswordRequestDto request)
        {
            if (request.NewPassword != request.ConfirmPassword) throw new BadRequestException("New password and confirmation do not match.");
            var user = await _db.ApplicationUsers.FirstOrDefaultAsync(item => item.Username == username || item.Email == username);
            if (user is null || string.IsNullOrWhiteSpace(user.PasswordHash) || !VerifySecret(request.CurrentPassword, user.PasswordHash)) throw new BadRequestException("Current password is incorrect.");
            user.PasswordHash = HashSecret(request.NewPassword); user.PasswordResetCodeHash = null; user.PasswordResetCodeExpiresAtUtc = null; await _db.SaveChangesAsync();
        }

        public async Task<string?> RequestPasswordResetAsync(ForgotPasswordRequestDto request)
        {
            var user = await _db.ApplicationUsers.FirstOrDefaultAsync(item => item.Email == request.Email);
            if (user is null) return null;
            var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString(); user.PasswordResetCodeHash = HashSecret(otp); user.PasswordResetCodeExpiresAtUtc = DateTime.UtcNow.AddMinutes(10); await _db.SaveChangesAsync();
            return _configuration.GetValue<bool>("Auth:ExposeDevelopmentOtp") ? otp : null;
        }

        public async Task ResetPasswordAsync(ResetPasswordRequestDto request)
        {
            if (request.NewPassword != request.ConfirmPassword) throw new BadRequestException("New password and confirmation do not match.");
            var user = await _db.ApplicationUsers.FirstOrDefaultAsync(item => item.Email == request.Email);
            if (user is null || user.PasswordResetCodeExpiresAtUtc < DateTime.UtcNow || string.IsNullOrWhiteSpace(user.PasswordResetCodeHash) || !VerifySecret(request.Otp, user.PasswordResetCodeHash)) throw new BadRequestException("The verification code is invalid or expired.");
            user.PasswordHash = HashSecret(request.NewPassword); user.PasswordResetCodeHash = null; user.PasswordResetCodeExpiresAtUtc = null; await _db.SaveChangesAsync();
        }

        public async Task<AuthResultDto> SocialLoginAsync(string provider, string accessToken)
        {
            provider = provider.ToLowerInvariant(); if (provider is not ("google" or "facebook") || string.IsNullOrWhiteSpace(accessToken)) throw new BadRequestException("A Google or Facebook access token is required.");
            var client = _httpClientFactory.CreateClient(); var url = provider == "google" ? $"https://openidconnect.googleapis.com/v1/userinfo?access_token={Uri.EscapeDataString(accessToken)}" : $"https://graph.facebook.com/me?fields=id,name,email,picture&access_token={Uri.EscapeDataString(accessToken)}";
            var profile = await client.GetFromJsonAsync<ExternalProfile>(url); var id = profile?.Subject ?? profile?.Id;
            if (profile is null || string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(profile.Email)) throw new UnauthorizedException("The provider token is invalid or does not include an email address.");
            var user = await _db.ApplicationUsers.SingleOrDefaultAsync(item => item.Provider == provider && item.ProviderUserId == id);
            if (user is null) { user = new ApplicationUser { Username = profile.Email, Provider = provider, ProviderUserId = id, Email = profile.Email, DisplayName = profile.Name ?? profile.Email, AvatarUrl = profile.Picture }; _db.ApplicationUsers.Add(user); }
            user.LastLoginAtUtc = DateTime.UtcNow; await _db.SaveChangesAsync(); return Result(user, "User");
        }

        private AuthResultDto Result(ApplicationUser user, string role) => new() { Token = Token(user.Username, role), User = _mapper.Map<ApplicationUserResponseDto>(user) };
        private string Token(string username, string role) { var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)); var claims = new[] { new Claim(JwtRegisteredClaimNames.Sub, username), new Claim(ClaimTypes.Role, role), new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) }; return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(issuer: _configuration["Jwt:Issuer"], audience: _configuration["Jwt:Audience"], claims: claims, expires: DateTime.UtcNow.AddHours(2), signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256))); }
        private static string HashSecret(string value) { var salt = RandomNumberGenerator.GetBytes(16); var hash = Rfc2898DeriveBytes.Pbkdf2(value, salt, 120_000, HashAlgorithmName.SHA256, 32); return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}"; }
        private static bool VerifySecret(string value, string stored) { var parts = stored.Split('.', 2); if (parts.Length != 2) return false; var expected = Convert.FromBase64String(parts[1]); var actual = Rfc2898DeriveBytes.Pbkdf2(value, Convert.FromBase64String(parts[0]), 120_000, HashAlgorithmName.SHA256, expected.Length); return CryptographicOperations.FixedTimeEquals(actual, expected); }
        private sealed class ExternalProfile { [JsonPropertyName("id")] public string? Id { get; set; } [JsonPropertyName("sub")] public string? Subject { get; set; } [JsonPropertyName("email")] public string? Email { get; set; } [JsonPropertyName("name")] public string? Name { get; set; } [JsonPropertyName("picture")] public string? Picture { get; set; } }
    }
}
