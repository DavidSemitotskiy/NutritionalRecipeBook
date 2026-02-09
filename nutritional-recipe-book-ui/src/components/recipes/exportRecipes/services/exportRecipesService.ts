import { EXPORT_RECIPES_URL } from "../../../core/constants/apiEndpointURLs";
import { sendPost } from "../../../core/services/apiRequestsService";

function exportRecipes(ids: number[]) {
  const responsePromise = sendPost(EXPORT_RECIPES_URL, ids)

  return responsePromise;
}

export default exportRecipes