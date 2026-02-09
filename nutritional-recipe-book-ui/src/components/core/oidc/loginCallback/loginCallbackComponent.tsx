import { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import userManager from "../constants/oidcConfig";
import { HOME_PAGE_ROUTE } from "../../constants/pageRoutes";
import SpinnerComponent from "../../ui/spinner/spinnerComponent";

function LoginCallbackComponent() {
  const navigate = useNavigate();

  useEffect(() => {
    userManager.signinCallback().then(() => {
        navigate(HOME_PAGE_ROUTE);
      });
  }, [navigate]);

  return <SpinnerComponent />
}

export default LoginCallbackComponent;