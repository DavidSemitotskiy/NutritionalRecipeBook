import "./commentsComponent.css";
import { useContext } from "react";
import { createComment } from "./services/commentService";
import { UserContext } from "../../core/contexts/userContext/userProviderComponent";
import toast from "react-hot-toast";
import { ErrorMessage, Field, Form, Formik, FormikHelpers } from "formik";
import commentSchema from "./shemas/commentSchema";
import CommentsPropsModel from "./models/commentsPropsModel";
import CommentsCommentModel from "./models/commentsCommentModel";
import { DEFAULT_ERROR_MESSAGE } from "../../core/constants/messages";
import CommentComponent from "./commentComponent";

function CommentsComponent({ recipeId, comments, onCommentCreated }: CommentsPropsModel) {
  const { token } = useContext(UserContext);

  const addComment = (comment: CommentsCommentModel, formikHelpers: FormikHelpers<CommentsCommentModel>) => {
    createComment(recipeId, comment, token)
      .then(async (response) => {
        const result = await response.json();
        formikHelpers.resetForm();
        onCommentCreated(result);
      })
      .catch(() => toast.error(DEFAULT_ERROR_MESSAGE))
      .finally(() => formikHelpers.setSubmitting(false));
  }

  return (
    <div className="comments-container">
      <strong>Comments:</strong>
      {token && (
        <Formik
          initialValues={{content: ""}}
          validationSchema={commentSchema}
          onSubmit={addComment}>
            {({isValid, isSubmitting }) => (
              <Form>
                <ErrorMessage name="content" render={message =><div className="error-message">{message}</div>} />
                <Field type="text" name="content" />
                <input type="submit" className="button add-comment-button" value="Add Comment" disabled={!isValid || isSubmitting} />
              </Form>
            )}
        </Formik>
      )}
      <ul>
        {comments.map(comment => (
          <li key={comment.id}><CommentComponent comment={comment}/></li>
        ))}
      </ul>
    </div>
  );
}

export default CommentsComponent;