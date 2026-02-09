import { useContext, useState } from "react";
import { Link, useLocation } from "react-router-dom";
import "./headerComponent.css";
import { UserContext } from "../../contexts/userContext/userProviderComponent";
import { LOGIN_PAGE_ROUTE, REGISTER_PAGE_ROUTE, SHOPPING_LIST_PAGE_ROUTE } from "../../constants/pageRoutes";
import ModalComponent from "../../ui/modal/modalComponent";

const ignoreHeaderForRoutes = [LOGIN_PAGE_ROUTE, REGISTER_PAGE_ROUTE];

function HeaderComponent() {
  const { token, changeToken, userInfo, changeUserInfo } = useContext(UserContext);
  const [isModalOpen, setIsModalOpen] = useState(false);

  const location = useLocation();

  const logout = () => {
    setIsModalOpen(true);
  };

  const confirmLogout = () => {
    changeToken(null);
    changeUserInfo(null);
    setIsModalOpen(false);
  };

  const closeModal = () => {
    setIsModalOpen(false);
  };

  if (ignoreHeaderForRoutes.includes(location.pathname)) {
    return null;
  }

  return (
    <header className="header-container">
      <nav className="nav-container">
        <ul>
          {!token ? (
            <>
              <Link to={REGISTER_PAGE_ROUTE}>Register</Link>
              <Link to={LOGIN_PAGE_ROUTE}>Login</Link>
            </>
          ) : (
            <>
              <Link to="#">{userInfo!.email}</Link>
              <Link to={SHOPPING_LIST_PAGE_ROUTE}>Shopping List</Link>
              <Link to="#" onClick={logout}>Logout</Link>
            </>
          )}
        </ul>
      </nav>
      <ModalComponent
        isOpen={isModalOpen}
        onClose={closeModal}
        onConfirm={confirmLogout}
        title="Confirm Logout"
        message="Are you sure you want to log out?"
      />
    </header>
  );
}

export default HeaderComponent;