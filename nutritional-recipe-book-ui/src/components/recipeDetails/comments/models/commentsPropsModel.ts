import { CommentModel } from "../../../core/models/recipeModel";

export default interface CommentsPropsModel {
  recipeId: number;
  comments: CommentModel[];
  onCommentCreated: (comment: CommentModel) => void;
}