using NutritionalRecipeBook.Infrastructure.DTOs;

namespace NutritionalRecipeBook.Infrastructure.Exceptions
{
    public class NutritionixException : Exception
    {
        public NutritionixException(NutritionixError nutritionixError) : base(nutritionixError.Message)
        {
        }
    }
}