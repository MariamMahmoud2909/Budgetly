namespace Budgetly.Application.MappingProfiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, CategoryresponseDto>().ReverseMap();
            CreateMap<CategoryDto, Category>().ReverseMap();

            CreateMap<CreatePaymentMethodDto, PaymentMethodResponseDto>().ReverseMap();
            CreateMap<UpdatePaymentMethodDto, PaymentMethodResponseDto>().ReverseMap();
            CreateMap<PaymentMethod, PaymentMethodResponseDto>().ReverseMap();
            CreateMap<PaymentMethod, PaymentMethodSummaryDto>().ReverseMap();
            CreateMap<CreatePaymentMethodDto, PaymentMethod>().ReverseMap();
            CreateMap<UpdatePaymentMethodDto, PaymentMethod>().ReverseMap();
            CreateMap<PaymentMethod, PaymentMethodSummaryDto>().ReverseMap();

            CreateMap<CreateSubscriptionDto, SubscriptionDto>().ReverseMap();
            CreateMap<UpdateSubscriptionDto, SubscriptionDto>().ReverseMap();
            CreateMap<Subscription, SubscriptionDto>();
            CreateMap<Subscription, SubscriptionSummaryDto>().ReverseMap();

            CreateMap<CreateInvestmentDto, InvestmentDto>().ReverseMap();
            CreateMap<UpdateInvestmentDto, InvestmentDto>().ReverseMap();
            CreateMap<Investment, InvestmentDto>().ReverseMap();
            CreateMap<Investment, InvestmentSummaryDto>().ReverseMap();

            CreateMap<CreateSavingGoalDto, SavingGoalDto>().ReverseMap();
            CreateMap<UpdateSavingGoalDto, SavingGoalDto>().ReverseMap();
            CreateMap<UpdateProgressDto, SavingGoalDto>().ReverseMap();
            CreateMap<SavingGoal, SavingGoalDto>();
            CreateMap<SavingGoal, SavingGoalSummaryDto>().ReverseMap();
        }
    }
}
