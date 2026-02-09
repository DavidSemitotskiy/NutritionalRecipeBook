import { CREATE_RECIPE_URL, UPDATE_RECIPE_URL } from "../../../constants/apiEndpointURLs";
import { TokenModel } from "../../../models/userContextTypeModel";
import { sendPost, sendPut } from "../../../services/apiRequestsService";
import { ModalRecipeModel } from "../models/modalRecipeModel";

function createRecipe(recipe: ModalRecipeModel, token: TokenModel | null) {
  const responsePromise = sendPost(CREATE_RECIPE_URL, recipe, token);

  return responsePromise;
}

function updateRecipe(id: number, recipe: ModalRecipeModel, token: TokenModel | null) {
  const responsePromise = sendPut(UPDATE_RECIPE_URL.replace(":id", id.toString()), recipe, token);

  return responsePromise;
}

export { createRecipe, updateRecipe };