import { ADD_INGREDIENTS_TO_SHOPPING_LIST_URL } from "../../core/constants/apiEndpointURLs";
import { sendPost } from "../../core/services/apiRequestsService";
import RecipeDetailsShoppingListIngredientModel from "../models/recipeDetailsShoppingListIngredientModel";

function addIngredients(ingredientsToAdd: RecipeDetailsShoppingListIngredientModel[], accessToken: string) {
  const responsePromise = sendPost(ADD_INGREDIENTS_TO_SHOPPING_LIST_URL, ingredientsToAdd, accessToken);

  return responsePromise;
}

export default addIngredients;