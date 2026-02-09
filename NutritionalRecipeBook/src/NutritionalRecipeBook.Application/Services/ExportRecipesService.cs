using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Application.Services
{
    public class ExportRecipesService : IExportRecipesService
    {
        private readonly IRecipeRepository _recipeRepository;
        private readonly IEncoding _encoding;
        private readonly IRecipeConverter _recipeConverter;

        public ExportRecipesService(
            IRecipeRepository recipeRepository,
            IEncoding encoding,
            IRecipeConverter recipeConverter)
        {
            _recipeConverter = recipeConverter;
            _encoding = encoding;
            _recipeRepository = recipeRepository;
        }

        public byte[] Export(IEnumerable<int> ids)
        {
            var recipes = _recipeRepository.GetByIds(ids);
            var serializedRecipes = _recipeConverter.Serialize(recipes);
            var bytes = _encoding.GetBytes(serializedRecipes);

            return bytes;
        }
    }
}