import { RECIPES_URL } from "../../core/constants/apiEndpointURLs";
import { sendGet } from "../../core/services/apiRequestsService";

function getAllRecipes() {
  const responsePromise = sendGet(RECIPES_URL);

  return responsePromise;
}

export { getAllRecipes };