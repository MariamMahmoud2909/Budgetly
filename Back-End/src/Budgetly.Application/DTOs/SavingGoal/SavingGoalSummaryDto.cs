namespace Budgetly.Application.DTOs.SavingGoal
{
    public class SavingGoalSummaryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; }
        public DateOnly Deadline { get; set; }
        public bool IsCompleted { get; set; }
        public decimal ProgressPercentage => TargetAmount > 0 ? (CurrentAmount / TargetAmount) * 100 : 0;
        public string DisplayName => $"{Name} - {ProgressPercentage:F0}%";
    }
}
