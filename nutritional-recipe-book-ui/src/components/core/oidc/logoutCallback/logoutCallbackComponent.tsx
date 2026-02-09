import { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import userManager from "../constants/oidcConfig";
import SpinnerComponent from "../../ui/spinner/spinnerComponent";
import { HOME_PAGE_ROUTE } from "../../constants/pageRoutes";

function LogoutCallbackComponent() {
  const navigate = useNavigate();

  useEffect(() => {
    userManager.signoutCallback().then(() => {
        navigate(HOME_PAGE_ROUTE);
      });
  }, [navigate]);

  return <SpinnerComponent />
}

export default LogoutCallbackComponent;