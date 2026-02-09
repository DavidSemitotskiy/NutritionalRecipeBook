import { DELETE_RECIPE_URL } from "../constants/apiEndpointURLs";
import { sendDelete } from "./apiRequestsService";

function deleteRecipe(recipeId: number, accessToken: string) {
  const responsePromise = sendDelete(DELETE_RECIPE_URL.replace(":id", recipeId.toString()), accessToken);

  return responsePromise;
}

export default deleteRecipe;