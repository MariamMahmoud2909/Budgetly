namespace Budgetly.Domain.Entitities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public bool IsDefault { get; set; }

        public string? UserId { get; set; }
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
        public ICollection<SavingGoal> SavingGoals { get; set; } = new List<SavingGoal>();
    }
}
