namespace Retail_and_Wholesale.DTOs.Response
{
    public class AuthResultDto
    {
        public required string Token { get; set; }
        public required ApplicationUserResponseDto User { get; set; }
        public string? DevelopmentOtp { get; set; }
    }
}
