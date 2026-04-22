namespace Budgetly.Application.DTOs.PaymentMethod
{
    public class UpdatePaymentMethodDto
    {
        public string Name { get; set; } = string.Empty;
        public PaymentMethodType Type { get; set; }
        public decimal? CreditLimit { get; set; }
        public bool IsActive { get; set; }
    }
}
