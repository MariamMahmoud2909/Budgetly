namespace Budgetly.Application.DTOs.Subscription
{
    public class CreateSubscriptionDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public Frequency Frequency { get; set; }
        public DateOnly NextPaymentDate { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid CategoryId { get; set; }
        public Guid PaymentMethodId { get; set; }
    }
}
