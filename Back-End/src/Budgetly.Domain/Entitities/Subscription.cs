namespace Budgetly.Domain.Entitities
{
    public class Subscription:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public Frequency Frequency { get; set; }
        public DateOnly NextPaymentDate { get; set; }
        public bool IsActive { get; set; }

        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public Guid PaymentMethodId { get; set; }
        public PaymentMethod PaymentMethod { get; set; } = null!;
        public string UserId { get; set; } = string.Empty;

    }
}
