import * as yup from "yup";

const LENGTHS = {
  CONTENT: { MAX: 256 }
};

const VALIDATION_MESSAGES = {
    CONTENT: {
      MAX: `Content should not exceed ${LENGTHS.CONTENT.MAX} characters.`,
      REQUIRED: "Content is required.",
    }
  };

const commentSchema = yup.object().shape({
  content: yup
    .string()
    .max(LENGTHS.CONTENT.MAX, VALIDATION_MESSAGES.CONTENT.MAX)
    .required(VALIDATION_MESSAGES.CONTENT.REQUIRED)
});

export default commentSchema;