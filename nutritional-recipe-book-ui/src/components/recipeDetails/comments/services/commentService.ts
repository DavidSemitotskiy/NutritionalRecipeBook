import { ADD_COMMENT_URL } from "../../../core/constants/apiEndpointURLs";
import { sendPost } from "../../../core/services/apiRequestsService";
import CommentsCommentModel from "../models/commentsCommentModel";

function createComment(recipeId: number, comment: CommentsCommentModel, accessToken: string) {
  const responsePromise = sendPost(ADD_COMMENT_URL.replace(":recipeId", recipeId.toString()), comment, accessToken);

  return responsePromise;
}

export {createComment};