import { ADD_COMMENT_URL } from "../../../core/constants/apiEndpointURLs";
import { TokenModel } from "../../../core/models/userContextTypeModel";
import { sendPost } from "../../../core/services/apiRequestsService";
import CommentsCommentModel from "../models/commentsCommentModel";

function createComment(recipeId: number, comment: CommentsCommentModel, token: TokenModel | null) {
  const responsePromise = sendPost(ADD_COMMENT_URL.replace(":recipeId", recipeId.toString()), comment, token);

  return responsePromise;
}

export {createComment};