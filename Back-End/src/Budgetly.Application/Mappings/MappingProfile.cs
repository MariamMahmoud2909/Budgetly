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
        }
    }
}
