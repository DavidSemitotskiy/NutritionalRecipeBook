import * as yup from "yup";

const VALIDATION_MESSAGES = {
  FILE: {
    REQUIRED: "File is required."
 }
}

const importFileSchema = yup.object().shape({
  file: yup.mixed().required(VALIDATION_MESSAGES.FILE.REQUIRED)
});

export default importFileSchema;