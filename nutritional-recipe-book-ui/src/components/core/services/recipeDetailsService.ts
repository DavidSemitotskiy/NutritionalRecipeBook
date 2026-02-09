import { RECIPES_URL } from "../constants/apiEndpointURLs";
import { sendGet } from "./apiRequestsService";

function getRecipeDetails(recipeId: string | undefined) {
  const responsePromise = sendGet(`${RECIPES_URL}/${recipeId}`);

  return responsePromise
}

export default getRecipeDetails;