namespace Budgetly.Application.DTOs.Subscription
{
    public class SubscriptionSummaryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public Frequency Frequency { get; set; }
        public DateOnly NextPaymentDate { get; set; }
        public bool IsActive { get; set; }
        public string DisplayName => $"{Name} - {Amount:C} ({Frequency})";
    }
}
