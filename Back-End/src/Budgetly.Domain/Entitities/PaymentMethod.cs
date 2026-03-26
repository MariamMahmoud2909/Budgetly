namespace Budgetly.Domain.Entitities
{
    public class PaymentMethod : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public PaymentMethodType Type { get; set; }
        public decimal Balance { get; set; }
        public decimal? CreditLimit { get; set; }
        public bool IsActive { get; set; } = true;
        public string UserId { get; set; } = string.Empty;

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}
