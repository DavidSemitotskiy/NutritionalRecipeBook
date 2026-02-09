import { SEARCH_RECIPES_URL } from "../../../core/constants/apiEndpointURLs";
import { sendPost } from "../../../core/services/apiRequestsService";
import SearchRecipesFilterModel from "../models/searchRecipesFilterModel";

function getRelatedRecipes(searchRecipesFilter: SearchRecipesFilterModel) {
  const responsePromise = sendPost(SEARCH_RECIPES_URL, searchRecipesFilter);

  return responsePromise;
}

export default getRelatedRecipes;