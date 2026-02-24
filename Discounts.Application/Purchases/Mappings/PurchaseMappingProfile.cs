using AutoMapper;
using Discounts.Application.Purchases.DTOs;
using Discounts.Domain.Common.Entities;

namespace Discounts.Application.Purchases.Mappings;

public class PurchaseMappingProfile : Profile
{
    public PurchaseMappingProfile()
    {
        CreateMap<Purchase, PurchasedCouponDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FirstName + " " + (src.User.LastName ?? "")))
            .ForMember(dest => dest.DiscountTitle, opt => opt.MapFrom(src => src.Discount.Title));
    }
}
