import { ADD_INGREDIENTS_TO_SHOPPING_LIST_URL } from "../../core/constants/apiEndpointURLs";
import { TokenModel } from "../../core/models/userContextTypeModel";
import { sendPost } from "../../core/services/apiRequestsService";
import RecipeDetailsShoppingListIngredientModel from "../models/recipeDetailsShoppingListIngredientModel";

function addIngredients(ingredientsToAdd: RecipeDetailsShoppingListIngredientModel[], token: TokenModel | null) {
  const responsePromise = sendPost(ADD_INGREDIENTS_TO_SHOPPING_LIST_URL, ingredientsToAdd, token);

  return responsePromise;
}

export default addIngredients;