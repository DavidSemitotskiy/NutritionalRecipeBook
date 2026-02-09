import { DELETE_RECIPE_URL } from "../constants/apiEndpointURLs";
import { TokenModel } from "../models/userContextTypeModel";
import { sendDelete } from "./apiRequestsService";

function deleteRecipe(recipeId: number, token: TokenModel | null) {
  const responsePromise = sendDelete(DELETE_RECIPE_URL.replace(":id", recipeId.toString()), token);

  return responsePromise;
}

export default deleteRecipe;