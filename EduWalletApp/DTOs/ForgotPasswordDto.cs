using System.ComponentModel.DataAnnotations;

namespace EduWalletApp.DTOs
{
    public class ForgotPasswordDto
    {
        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;
    }
}
