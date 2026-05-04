namespace Budgetly.Application.DTOs.SavingGoal
{
    public class CreateSavingGoalDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateOnly Deadline { get; set; }
        public Guid? CategoryId { get; set; }
    }
}
