using AutoMapper;
using Discounts.Application.Reservations.DTOs;
using Discounts.Domain.Common.Entities;

namespace Discounts.Application.Reservations.Mappings;

public class ReservationMappingProfile : Profile
{
    public ReservationMappingProfile()
    {
        CreateMap<Reservation, ReservationDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FirstName + " " + (src.User.LastName ?? "")))
            .ForMember(dest => dest.DiscountTitle, opt => opt.MapFrom(src => src.Discount.Title));
    }
}
