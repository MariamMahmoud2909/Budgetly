namespace Budgetly.Application.DTOs.SavingGoal
{
    public class UpdateSavingGoalDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal TargetAmount { get; set; }
        public DateOnly Deadline { get; set; }
        public Guid? CategoryId { get; set; }
    }
}
