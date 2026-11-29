using System.ComponentModel.DataAnnotations;

namespace EduWalletApp.DTOs
{
    public class RegisterStudentDto
    {
        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;
        [Required, StringLength(128, MinimumLength = 12)]
        public string Password { get; set; } = string.Empty;
        [Required, StringLength(100)]
        public string FirstName { get; set; } = string.Empty;
        [Required, StringLength(100)]
        public string LastName { get; set; } = string.Empty;
        [Required, StringLength(50)]
        public string StudentIdNumber { get; set; } = string.Empty;
        [Required, StringLength(200)]
        public string University { get; set; } = string.Empty;
        [Range(1, 10)]
        public int YearOfStudy { get; set; }
        public Models.Gender Gender { get; set; }
        [Required]
        public DateOnly DateOfBirth { get; set; }
        [Required, StringLength(100)]
        public string City { get; set; } = string.Empty;
    }
}