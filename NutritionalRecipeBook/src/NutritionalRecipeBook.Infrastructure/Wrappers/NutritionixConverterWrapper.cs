using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Infrastructure.Wrappers
{
    public class NutritionixConverterWrapper : INutritionixConverter
    {
        public TResult Deserialize<TResult>(string content) where TResult : class
        {
            var deserializedResult = JsonConvert.DeserializeObject<TResult>(content, new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new SnakeCaseNamingStrategy()
                }
            });

            return deserializedResult;
        }
    }
}