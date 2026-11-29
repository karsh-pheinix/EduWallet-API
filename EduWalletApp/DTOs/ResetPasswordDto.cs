using System.ComponentModel.DataAnnotations;

namespace EduWalletApp.DTOs
{
    public class ResetPasswordDto
    {
        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(512, MinimumLength = 1)]
        public string Token { get; set; } = string.Empty;

        [Required, StringLength(128, MinimumLength = 12)]
        public string NewPassword { get; set; } = string.Empty;
    }
}
