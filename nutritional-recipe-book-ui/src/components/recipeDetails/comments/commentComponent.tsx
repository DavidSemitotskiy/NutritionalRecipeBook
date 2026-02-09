import "./commentComponent.css";
import CommentPropsModel from "./models/commentPropsModel";

function CommentComponent({ comment }: CommentPropsModel) {
  return (
    <div className="comment-box">
      {comment.content}
    </div>
  );
}

export default CommentComponent;