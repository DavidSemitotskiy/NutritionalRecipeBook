import { CREATE_RECIPE_URL, UPDATE_RECIPE_URL } from "../../../constants/apiEndpointURLs";
import HTTP_METHODS from "../../../constants/httpMethods";
import { TokenModel } from "../../../models/userContextTypeModel";
import { sendFile } from "../../../services/apiRequestsService";

function createRecipe(formData: FormData, token: TokenModel | null) {
  const responsePromise = sendFile(CREATE_RECIPE_URL, formData, token);

  return responsePromise;
}

function updateRecipe(id: number, formData: FormData, token: TokenModel | null) {
  const responsePromise = sendFile(UPDATE_RECIPE_URL.replace(":id", id.toString()), formData, token, HTTP_METHODS.PUT);

  return responsePromise;
}

export { createRecipe, updateRecipe };