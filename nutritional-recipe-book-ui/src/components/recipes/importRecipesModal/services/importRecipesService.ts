import { IMPORT_RECIPES_URL } from "../../../core/constants/apiEndpointURLs";
import { TokenModel } from "../../../core/models/userContextTypeModel";
import { sendFile } from "../../../core/services/apiRequestsService";

function importRecipes(formData: FormData, token: TokenModel | null) {
  const responsePromise = sendFile(IMPORT_RECIPES_URL, formData, token);

  return responsePromise;
}

export default importRecipes;