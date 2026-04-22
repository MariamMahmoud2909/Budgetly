namespace Budgetly.Application.DTOs.PaymentMethod
{
    public class CreatePaymentMethodDto
    {
        public string Name { get; set; } = string.Empty;
        public PaymentMethodType Type { get; set; }
        public decimal Balance { get; set; }
        public decimal? CreditLimit { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
