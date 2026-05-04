namespace Budgetly.Application.DTOs.Subscription
{
    public class SubscriptionDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public Frequency Frequency { get; set; }
        public DateOnly NextPaymentDate { get; set; }
        public bool IsActive { get; set; }
        public Guid CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public Guid PaymentMethodId { get; set; }
        public string? PaymentMethodName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string FrequencyDisplay => Frequency.ToString();
        public decimal YearlyCost => Frequency switch
        {
            Frequency.Monthly => Amount * 12,
            Frequency.Annual => Amount,
            Frequency.Weekly => Amount * 52,
            Frequency.Daily => Amount * 365,
            _ => Amount
        };
        public bool IsDueSoon => NextPaymentDate.ToDateTime(TimeOnly.MinValue) <= DateTime.UtcNow.AddDays(7);
    }
}
