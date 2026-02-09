import * as yup from "yup";

const LENGTHS = {
  EMAIL: { MAX: 256 },
  USERNAME: { MAX: 256 },
  FIRSTNAME: { MAX: 256 },
  LASTNAME: { MAX: 256 },
  PASSWORD: { MIN: 6, MAX: 64 },
};

const ALPHABETIC_ONLY_REGEX = new RegExp("^[a-zA-Z]+$");

const VALIDATION_MESSAGES = {
  EMAIL: {
    INVALID: "Please provide a valid email address.",
    MAX: `Email should not exceed ${LENGTHS.EMAIL.MAX} characters.`,
    REQUIRED: "Email is required.",
  },
  USERNAME: {
    MAX: `User Name should not exceed ${LENGTHS.USERNAME.MAX} characters.`,
    REQUIRED: "User Name is required.",
  },
  FIRSTNAME: {
    MAX: `First Name should not exceed ${LENGTHS.FIRSTNAME.MAX} characters.`,
    INVALID: "First Name should contain only alphabetic characters.",
    REQUIRED: "First Name is required.",
  },
  LASTNAME: {
    MAX: `Last Name should not exceed ${LENGTHS.LASTNAME.MAX} characters.`,
    INVALID: "Last Name should contain only alphabetic characters.",
    REQUIRED: "Last Name is required.",
  },
  PASSWORD: {
    MIN: `Password should be at least ${LENGTHS.PASSWORD.MIN} characters long.`,
    MAX: `Password should not exceed ${LENGTHS.PASSWORD.MAX} characters.`,
    REQUIRED: "Password is required.",
  },
};

const userRegistrationSchema = yup.object().shape({
  email: yup
    .string()
    .email(VALIDATION_MESSAGES.EMAIL.INVALID)
    .max(LENGTHS.EMAIL.MAX, VALIDATION_MESSAGES.EMAIL.MAX)
    .required(VALIDATION_MESSAGES.EMAIL.REQUIRED),
  userName: yup
    .string()
    .max(LENGTHS.USERNAME.MAX, VALIDATION_MESSAGES.USERNAME.MAX)
    .required(VALIDATION_MESSAGES.USERNAME.REQUIRED),
  firstName: yup
    .string()
    .max(LENGTHS.FIRSTNAME.MAX, VALIDATION_MESSAGES.FIRSTNAME.MAX)
    .matches(ALPHABETIC_ONLY_REGEX, VALIDATION_MESSAGES.FIRSTNAME.INVALID)
    .required(VALIDATION_MESSAGES.FIRSTNAME.REQUIRED),
  lastName: yup
    .string()
    .max(LENGTHS.LASTNAME.MAX, VALIDATION_MESSAGES.LASTNAME.MAX)
    .matches(ALPHABETIC_ONLY_REGEX, VALIDATION_MESSAGES.LASTNAME.INVALID)
    .required(VALIDATION_MESSAGES.LASTNAME.REQUIRED),
  password: yup
    .string()
    .min(LENGTHS.PASSWORD.MIN, VALIDATION_MESSAGES.PASSWORD.MIN)
    .max(LENGTHS.PASSWORD.MAX, VALIDATION_MESSAGES.PASSWORD.MAX)
    .required(VALIDATION_MESSAGES.PASSWORD.REQUIRED)
});

export default userRegistrationSchema;