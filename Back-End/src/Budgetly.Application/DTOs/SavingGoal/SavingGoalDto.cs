namespace Budgetly.Application.DTOs.SavingGoal
{
    public class SavingGoalDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; }
        public DateTime StartDate { get; set; }
        public DateOnly Deadline { get; set; }
        public bool IsCompleted { get; set; }
        public Guid? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public decimal ProgressPercentage => TargetAmount > 0 ? (CurrentAmount / TargetAmount) * 100 : 0;
        public decimal RemainingAmount => TargetAmount - CurrentAmount;
        public bool IsBehindSchedule => DateTime.UtcNow.Date > Deadline.ToDateTime(TimeOnly.MinValue) && !IsCompleted;
    }
}
