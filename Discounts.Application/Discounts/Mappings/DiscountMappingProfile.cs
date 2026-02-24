using AutoMapper;
using Discounts.Application.Discounts.DTOs;
using Discounts.Domain.Common.Entities;

namespace Discounts.Application.Discounts.Mappings;

public class DiscountMappingProfile : Profile
{
    public DiscountMappingProfile()
    {
        CreateMap<Discount, DiscountListDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.MerchantName, opt => opt.MapFrom(src => src.Merchant.CompanyName));

        CreateMap<Discount, DiscountDetailsDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.MerchantName, opt => opt.MapFrom(src => src.Merchant.CompanyName));

        CreateMap<Discount, DiscountModerationDto>()
            .ForMember(dest => dest.MerchantName, opt => opt.MapFrom(src => src.Merchant.CompanyName))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));

        CreateMap<CreateDiscountDto, Discount>();
        CreateMap<UpdateDiscountDto, Discount>();
    }
}
