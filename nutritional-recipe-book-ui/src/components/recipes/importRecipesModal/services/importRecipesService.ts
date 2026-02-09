import { IMPORT_RECIPES_URL } from "../../../core/constants/apiEndpointURLs";
import { sendFile } from "../../../core/services/apiRequestsService";

function importRecipes(formData: FormData, accessToken: string) {
  const responsePromise = sendFile(IMPORT_RECIPES_URL, formData, accessToken);

  return responsePromise;
}

export default importRecipes;