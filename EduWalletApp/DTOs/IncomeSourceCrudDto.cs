using System.ComponentModel.DataAnnotations;
using EduWalletApp.Models;

namespace EduWalletApp.DTOs
{
    public class IncomeSourceCrudDto
    {
        [Required, StringLength(100)]
        public string Source { get; set; } = string.Empty;

        [Range(0.01, 1000000000)]
        public decimal Amount { get; set; }

        [Required]
        public IncomeFrequency Frequency { get; set; }

        public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public DateOnly? EndDate { get; set; }
        public bool IsReceived { get; set; }
    }
}