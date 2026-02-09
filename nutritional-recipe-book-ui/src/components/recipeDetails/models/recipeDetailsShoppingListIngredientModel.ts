import MEASUREMENT_ENUM from "../../core/enums/measurementEnum";

export default interface RecipeDetailsShoppingListIngredientModel {
  ingredientName: string;
  quantity: number;
  measurement: MEASUREMENT_ENUM;
}