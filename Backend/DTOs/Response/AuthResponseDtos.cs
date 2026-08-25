namespace Retail_and_Wholesale.DTOs.Response
{
    public class ApplicationUserResponseDto
    {
        public int ApplicationUserId { get; set; }
        public required string Username { get; set; }
        public required string Email { get; set; }
        public required string DisplayName { get; set; }
        public string? AvatarUrl { get; set; }
        public required string Provider { get; set; }
    }
}
