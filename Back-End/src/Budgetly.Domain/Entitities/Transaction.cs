namespace Budgetly.Domain.Entitities
{
    public class Transaction : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public TransactionType Type { get; set; }
        public string? Note { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
        
        public Guid PaymentMethodId { get; set; }
        public PaymentMethod PaymentMethod { get; set; } = null!;
        public Guid? CategoryId { get; set; }
        public Category? Category { get; set; }
        public Guid? ToPaymentMethodId { get; set; } // for transfers
        public PaymentMethod? ToPaymentMethod { get; set; }

        public string UserId { get; set; } = string.Empty;
    }
}
