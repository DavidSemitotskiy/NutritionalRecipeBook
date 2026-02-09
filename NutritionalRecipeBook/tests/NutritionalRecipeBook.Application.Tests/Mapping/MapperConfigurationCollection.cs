namespace NutritionalRecipeBook.Application.Tests.Mapping
{
    [CollectionDefinition(Name)]
    public class MapperConfigurationCollection : ICollectionFixture<MapperConfigurationFixture>
    {
        public const string Name = "Mapping collection";
    }
}