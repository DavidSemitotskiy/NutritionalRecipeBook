namespace NutritionalRecipeBook.Infrastructure.Interfaces
{
    public interface INutritionixHttpClient
    {
        public Task<HttpResponseMessage> PostAsJsonAsync<TValue>(string requestUri, TValue value) where TValue : class;
    }
}