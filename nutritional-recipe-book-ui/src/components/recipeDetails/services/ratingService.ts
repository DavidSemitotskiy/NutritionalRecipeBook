import { ADD_RATING_URL, UPDATE_RATING_URL } from "../../core/constants/apiEndpointURLs";
import { sendPost, sendPut } from "../../core/services/apiRequestsService";
import RecipeDetailsRatingModel from "../models/recipeDetailsRatingModel";

function createRating(recipeId: number, rating: RecipeDetailsRatingModel, accessToken: string) {
  const responsePromise = sendPost(ADD_RATING_URL.replace(":recipeId", recipeId.toString()), rating, accessToken);

  return responsePromise;
}

function updateRating(recipeId: number, rating: RecipeDetailsRatingModel, accessToken: string) {
  const responsePromise = sendPut(UPDATE_RATING_URL.replace(":recipeId", recipeId.toString()), rating, accessToken);

  return responsePromise;
}

export {createRating, updateRating};