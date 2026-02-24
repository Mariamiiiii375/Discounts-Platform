using AutoMapper;
using Discounts.Application.Categories.Mappings;

namespace Discounts.Tests.TestHelpers;


public static class TestMapperFactory
{
    private static IMapper? _mapper;

    public static IMapper Create()
    {
        if (_mapper != null)
            return _mapper;

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddMaps(typeof(CategoryMappingProfile).Assembly);
        });

        _mapper = config.CreateMapper();
        return _mapper;
    }
}
