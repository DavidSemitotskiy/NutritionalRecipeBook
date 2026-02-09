import { ADD_RATING_URL, UPDATE_RATING_URL } from "../../core/constants/apiEndpointURLs";
import { TokenModel } from "../../core/models/userContextTypeModel";
import { sendPost, sendPut } from "../../core/services/apiRequestsService";
import RecipeDetailsRatingModel from "../models/recipeDetailsRatingModel";

function createRating(recipeId: number, rating: RecipeDetailsRatingModel, token: TokenModel | null) {
  const responsePromise = sendPost(ADD_RATING_URL.replace(":recipeId", recipeId.toString()), rating, token);

  return responsePromise;
}

function updateRating(recipeId: number, rating: RecipeDetailsRatingModel, token: TokenModel | null) {
  const responsePromise = sendPut(UPDATE_RATING_URL.replace(":recipeId", recipeId.toString()), rating, token);

  return responsePromise;
}

export {createRating, updateRating};