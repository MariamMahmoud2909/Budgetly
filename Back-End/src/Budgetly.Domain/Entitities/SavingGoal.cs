namespace Budgetly.Domain.Entitities
{
    public class SavingGoal : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow; 
        public DateOnly Deadline { get; set; }
        public bool IsCompleted { get; set; }

        public Guid? CategoryId { get; set; }
        public Category? Category { get; set; }
        public string UserId { get; set; } = string.Empty;
    }
}
