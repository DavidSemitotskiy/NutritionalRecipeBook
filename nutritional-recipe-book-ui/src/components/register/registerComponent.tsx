import { Link, useNavigate } from "react-router-dom";
import "./registerComponent.css";
import toast from "react-hot-toast";
import registerUser from "./services/registerService";
import userRegistrationSchema from "./schemas/userRegistrationSchema";
import { useState } from "react";
import { ErrorMessage, Field, Form, Formik, FormikHelpers } from "formik";
import UserRegistrationModel from "./models/userRegistrationModel";
import ApiErrorModel from "./models/apiErrorModel";
import { LOGIN_PAGE_ROUTE } from "../core/constants/pageRoutes";
import { DEFAULT_ERROR_MESSAGE } from "../core/constants/messages";

const emptyUserRegistration: UserRegistrationModel = {
  email: "",
  userName: "",
  password: "",
  firstName: "",
  lastName: "",
};

function RegisterComponent() {
  const navigate = useNavigate();
  const [errorMessages, setErrorMessages] = useState<string[]>([]);

  const submit = (userRegistration: UserRegistrationModel, formikHelpers: FormikHelpers<UserRegistrationModel>) => {
    registerUser(userRegistration)
      .then(async (response) => {
        const result = await response.json();

        if (!response.ok) {
          const errorMessages = result.errors
            ? result.errors.map((error: ApiErrorModel) => error.description)
            : [result];

          return { success: false, errorMessages};
        }

        return { success: true };
      })
      .then(data => {
        if (!data.success) {
          setErrorMessages(data.errorMessages);
          formikHelpers.setSubmitting(false);
  
          return;
        }

        toast.success("Successfully registered!");
        navigate(LOGIN_PAGE_ROUTE);
      })
      .catch(error => setErrorMessages([DEFAULT_ERROR_MESSAGE]));
  };

  const validateAndClearErrorMessagesOnBlur = (event: React.FocusEvent, handleBlur: (e: React.FocusEvent<any, Element>) => void) => {
    if (errorMessages.length > 0) {
      setErrorMessages([]);
    }

    handleBlur(event);
  }

  return (
    <div className="register-container">
      <Formik
        initialValues={emptyUserRegistration}
        validationSchema={userRegistrationSchema}
        onSubmit={submit}>
        {({ handleBlur, isValid, isSubmitting }) => (
          <Form className="register-form">
            <div className="form-group">
              {errorMessages.length > 0 && errorMessages.map((errorMessage, index) => (
                <div key={index} className="error-message">{errorMessage}</div>
              ))}
            </div>
            <div className="form-group">
              <label>Email</label>
              <Field onBlur={(event: React.FocusEvent) => validateAndClearErrorMessagesOnBlur(event, handleBlur)} type="email" name="email" />
              <ErrorMessage name="email" render={message =><div className="error-message">{message}</div>} />
            </div>
            <div className="form-group">
              <label>User Name</label>
              <Field onBlur={(event: React.FocusEvent) => validateAndClearErrorMessagesOnBlur(event, handleBlur)} type="text" name="userName" />
              <ErrorMessage name="userName" render={message =><div className="error-message">{message}</div>} />
            </div>
            <div className="form-group">
              <label>First Name</label>
              <Field onBlur={(event: React.FocusEvent) => validateAndClearErrorMessagesOnBlur(event, handleBlur)} type="text" name="firstName" />
              <ErrorMessage name="firstName" render={message =><div className="error-message">{message}</div>} />
            </div>
            <div className="form-group">
              <label>Last Name</label>
              <Field onBlur={(event: React.FocusEvent) => validateAndClearErrorMessagesOnBlur(event, handleBlur)} type="text" name="lastName" />
              <ErrorMessage name="lastName" render={message =><div className="error-message">{message}</div>} />
            </div>
            <div className="form-group">
              <label>Password</label>
              <Field onBlur={(event: React.FocusEvent) => validateAndClearErrorMessagesOnBlur(event, handleBlur)} type="password" name="password" />
              <ErrorMessage name="password" render={message =><div className="error-message">{message}</div>} />
            </div>
            <div className="form-group">
              <input type="submit" className="submit-button" value="Register" disabled={!isValid || isSubmitting} />
            </div>
            <Link to={LOGIN_PAGE_ROUTE}>Already registered? Click here to log in.</Link>
          </Form>
        )}
      </Formik>
    </div>
  );
}

export default RegisterComponent;