using AutoMapper;
using NutritionalRecipeBook.Application.Mapping;

namespace NutritionalRecipeBook.Application.Tests.Mapping
{
    public class MapperConfigurationFixture
    {
        public readonly MapperConfiguration Configuration;

        public MapperConfigurationFixture()
        {
            Configuration = new MapperConfiguration(config =>
            {
                config.AddMaps(typeof(RecipeDTOMappingProfile).Assembly);
            });
        }
    }
}