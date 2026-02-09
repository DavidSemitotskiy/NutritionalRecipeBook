using Newtonsoft.Json;

namespace NutritionalRecipeBook.Infrastructure.DTOs
{
    public class FoodNutrients
    {
        [JsonProperty("food_name")]
        public string FoodName { get; set; }

        [JsonProperty("serving_qty")]
        public float ServingQuantity { get; set; }

        [JsonProperty("serving_unit")]
        public string ServingUnit { get; set; }

        [JsonProperty("serving_weight_grams")]
        public short ServingWeightGrams { get; set; }

        [JsonProperty("nf_calories")]
        public float Calories { get; set; }

        [JsonProperty("nf_total_fat")]
        public float TotalFat { get; set; }

        [JsonProperty("nf_saturated_fat")]
        public float SaturatedFat { get; set; }

        [JsonProperty("nf_cholesterol")]
        public float Cholesterol { get; set; }

        [JsonProperty("nf_sodium")]
        public float Sodium { get; set; }

        [JsonProperty("nf_total_carbohydrate")]
        public float TotalCarbohydrate { get; set; }

        [JsonProperty("nf_dietary_fiber")]
        public float DietaryFiber { get; set; }

        [JsonProperty("nf_sugars")]
        public float Sugars { get; set; }

        [JsonProperty("nf_protein")]
        public float Protein { get; set; }

        [JsonProperty("nf_potassium")]
        public float Potassium { get; set; }

        [JsonProperty("nf_p")]
        public float Phosphorus { get; set; }
    }
}