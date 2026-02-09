import * as yup from "yup";

const VALIDATION_MESSAGES = {
  LOGIN: {
    REQUIRED: "Login is required.",
  },
  PASSWORD: {
    REQUIRED: "Password is required.",
  }
};

const userLoginSchema = yup.object().shape({
  login: yup.string().required(VALIDATION_MESSAGES.LOGIN.REQUIRED),
  password: yup.string().required(VALIDATION_MESSAGES.PASSWORD.REQUIRED)
});

export default userLoginSchema;