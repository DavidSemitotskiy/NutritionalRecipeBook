import { Link } from "react-router-dom";
import { useAuth } from "../../contexts/authContext/AuthProviderComponent";
import "./headerComponent.css";
import { SHOPPING_LIST_PAGE_ROUTE } from "../../constants/pageRoutes";

function HeaderComponent() {
  const {user, login, logout} = useAuth();

  return (
    <header className="header-container">
      <nav className="nav-container">
        <ul>
            {!user ? (
              <Link to="#" onClick={login}>Login</Link>
            ) : (
              <>
                <Link to="#">{user!.profile.email}</Link>
                <Link to={SHOPPING_LIST_PAGE_ROUTE}>Shopping List</Link>
                <Link to="#" onClick={logout}>Logout</Link>
              </>
            )}
        </ul>
      </nav>
    </header>
  );
}

export default HeaderComponent;