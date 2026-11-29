using System.ComponentModel.DataAnnotations;

namespace EduWalletApp.DTOs
{
    public class UpdateBudgetAllocationDto
    {
        public int CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        [Range(0.01, 1000000000)]
        public decimal Amount { get; set; }
        [StringLength(100)]
        public string? LocationTag { get; set; }
    }
}