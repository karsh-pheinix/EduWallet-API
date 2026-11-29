using System.ComponentModel.DataAnnotations;
using EduWalletApp.Models;

namespace EduWalletApp.DTOs
{
    public class ExpenseCrudDto
    {
        [Required, StringLength(100)]
        public string Label { get; set; } = string.Empty;

        [Required]
        public ExpenseType Type { get; set; }

        [Range(0.01, 1000000000)]
        public decimal Amount { get; set; }

        [Required]
        public ExpenseFrequency Frequency { get; set; }

        public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public DateOnly? EndDate { get; set; }

        public bool IsMandatory { get; set; } = true;
        public bool IsCompleted { get; set; }
    }
}