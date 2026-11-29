using System.ComponentModel.DataAnnotations;

namespace EduWalletApp.DTOs
{
    public class LoginRequestDto
    {
        [Required, StringLength(254)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(128, MinimumLength = 1)]
        public string Password { get; set; } = string.Empty;
    }
}