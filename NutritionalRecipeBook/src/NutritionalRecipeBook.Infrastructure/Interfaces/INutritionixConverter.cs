namespace NutritionalRecipeBook.Infrastructure.Interfaces
{
    public interface INutritionixConverter
    {
        public TResult Deserialize<TResult>(string content) where TResult : class;
    }
}
