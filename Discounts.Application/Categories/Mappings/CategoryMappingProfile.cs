using AutoMapper;
using Discounts.Application.Categories.DTOs;
using Discounts.Domain.Common.Entities;

namespace Discounts.Application.Categories.Mappings;

public class CategoryMappingProfile : Profile
{
    public CategoryMappingProfile()
    {
        CreateMap<Category, CategoryDto>();
        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();
    }
}
