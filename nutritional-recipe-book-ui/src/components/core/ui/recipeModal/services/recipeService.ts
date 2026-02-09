import { CREATE_RECIPE_URL, UPDATE_RECIPE_URL } from "../../../constants/apiEndpointURLs";
import HTTP_METHODS from "../../../constants/httpMethods";
import { sendFile } from "../../../services/apiRequestsService";

function createRecipe(formData: FormData, accessToken: string) {
  const responsePromise = sendFile(CREATE_RECIPE_URL, formData, accessToken);

  return responsePromise;
}

function updateRecipe(id: number, formData: FormData, accessToken: string) {
  const responsePromise = sendFile(UPDATE_RECIPE_URL.replace(":id", id.toString()), formData, accessToken, HTTP_METHODS.PUT);

  return responsePromise;
}

export { createRecipe, updateRecipe };