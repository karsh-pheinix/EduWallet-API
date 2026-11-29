using System.ComponentModel.DataAnnotations;

namespace EduWalletApp.DTOs
{
    public class SavingsGoalDto
    {
        [Range(0, 100)]
        public decimal Percentage { get; set; }
    }
}