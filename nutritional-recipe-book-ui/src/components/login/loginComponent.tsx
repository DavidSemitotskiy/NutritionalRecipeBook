import { useContext, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { UserContext } from "../core/contexts/userContext/userProviderComponent";
import "./loginComponent.css";
import { loginUser, getUserInfo } from "./services/loginService";
import { ErrorMessage, Field, Form, Formik, FormikHelpers } from "formik";
import userLoginSchema from "./schemas/userLoginSchema";
import UserLoginModel from "./models/userLoginModel";
import { HOME_PAGE_ROUTE, REGISTER_PAGE_ROUTE } from "../core/constants/pageRoutes";
import { DEFAULT_ERROR_MESSAGE } from "../core/constants/messages";

const emptyUserLogin: UserLoginModel = {
  login: "",
  password: ""
};

function LoginComponent() {
  const navigate = useNavigate();
  const { changeToken, changeUserInfo } = useContext(UserContext);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);

  const submit = (userLogin: UserLoginModel, formikHelpers: FormikHelpers<UserLoginModel>) => {
    loginUser(userLogin)
      .then(async (response) => {
        const result = await response.json();

        if (!response.ok) {
          const errorMessage = result.detail || result;
        
          return { success: false, errorMessage };
        }
        
        return { success: true, token: result };

      })
      .then(async (data) => {
        if (!data.success) {
          setErrorMessage(data.errorMessage);

          return;
        }

        const response = await getUserInfo(data.token);
        const result = await response.json();

        changeUserInfo(result);
        changeToken(data.token);

        navigate(HOME_PAGE_ROUTE);
      })
      .catch(error => setErrorMessage(DEFAULT_ERROR_MESSAGE))
      .finally(() => formikHelpers.setSubmitting(false));
  }

  const validateAndClearErrorMessagesOnBlur = (event: React.FocusEvent, handleBlur: (e: React.FocusEvent<any, Element>) => void) => {
    if (errorMessage) {
      setErrorMessage(null);
    }

    handleBlur(event);
  }

  return (
    <div className="login-container">
      <Formik
        initialValues={emptyUserLogin}
        validationSchema={userLoginSchema}
        onSubmit={submit}>
        {({ handleBlur, isValid, isSubmitting }) => (
          <Form className="login-form">
            {errorMessage && (
              <div className="form-group error-message">{errorMessage}</div>
            )}
            <div className="form-group">
              <label>Email or Name</label>
              <Field onBlur={(event: React.FocusEvent) => validateAndClearErrorMessagesOnBlur(event, handleBlur)} type="text" name="login" />
              <ErrorMessage name="login" render={message =><div className="error-message">{message}</div>} />
            </div>
            <div className="form-group">
              <label>Password</label>
              <Field onBlur={(event: React.FocusEvent) => validateAndClearErrorMessagesOnBlur(event, handleBlur)} type="password" name="password" />
              <ErrorMessage name="password" render={message =><div className="error-message">{message}</div>} />
            </div>
            <div className="form-group">
              <input type="submit" className="submit-button" value="Login" disabled={!isValid || isSubmitting} />
            </div>
            <Link to={REGISTER_PAGE_ROUTE}>Do not have an account? Click here to register.</Link>
          </Form>
        )}
      </Formik>
    </div>
  );
}

export default LoginComponent;