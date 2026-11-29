using System.ComponentModel.DataAnnotations;

namespace EduWalletApp.DTOs
{
    public class CreateBudgetDto
    {
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }

    public class BudgetAllocationDto
    {
        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        [Range(0.01, 1000000000)]
        public decimal Amount { get; set; }
        [StringLength(100)]
        public string? LocationTag { get; set; }
        public bool ManualReview { get; set; }
    }
}