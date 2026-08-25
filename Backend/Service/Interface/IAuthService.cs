using Retail_and_Wholesale.DTOs.Request;
using Retail_and_Wholesale.DTOs.Response;

namespace Retail_and_Wholesale.Service.Interface
{
    public interface IAuthService
    {
        Task<AuthResultDto> LoginAsync(LoginRequestDto request);
        Task ChangePasswordAsync(string username, ChangePasswordRequestDto request);
        Task<string?> RequestPasswordResetAsync(ForgotPasswordRequestDto request);
        Task ResetPasswordAsync(ResetPasswordRequestDto request);
        Task<AuthResultDto> SocialLoginAsync(string provider, string accessToken);
    }
}
