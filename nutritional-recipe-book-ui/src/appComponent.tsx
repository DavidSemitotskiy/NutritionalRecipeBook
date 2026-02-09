import { Route, Routes } from "react-router-dom";
import HeaderComponent from "./components/core/layout/header/headerComponent";
import toast, { Toaster } from "react-hot-toast";
import "./appComponent.css";
import { NotificationConnectionProviderComponent } from "./components/core/contexts/notificationConnectionContext/notificationConnectionProviderComponent";
import { HOME_PAGE_ROUTE, RECIPE_DETAILS_PAGE_ROUTE, SHOPPING_LIST_PAGE_ROUTE } from "./components/core/constants/pageRoutes";
import RecipesComponent from "./components/recipes/recipesComponent";
import RecipeDetailsComponent from "./components/recipeDetails/recipeDetailsComponent";
import ShoppingListComponent from "./components/shoppingList/shoppingListComponent";
import LoginCallbackComponent from "./components/core/oidc/loginCallback/loginCallbackComponent";
import LogoutCallbackComponent from "./components/core/oidc/logoutCallback/logoutCallbackComponent";
import { AuthProviderComponent } from "./components/core/contexts/authContext/AuthProviderComponent";

function AppComponent() {
  const notifyUser = (message: string) => {
    toast.success(message);
  }

  return (
    <div>
      <AuthProviderComponent>
        <Toaster position="top-right" />
        <NotificationConnectionProviderComponent notifyUser={notifyUser}>
          <HeaderComponent />
          <main>
            <Routes>
              <Route path="/signin-oidc" element={<LoginCallbackComponent />}></Route>
              <Route path="/signout-oidc" element={<LogoutCallbackComponent />}></Route>
              <Route path={HOME_PAGE_ROUTE} element={<RecipesComponent />}></Route>
              <Route path={RECIPE_DETAILS_PAGE_ROUTE} element={<RecipeDetailsComponent />}></Route>
              <Route path={SHOPPING_LIST_PAGE_ROUTE} element={<ShoppingListComponent />}></Route>
            </Routes>
          </main>
        </NotificationConnectionProviderComponent>
      </AuthProviderComponent>
    </div>
  );
}

export default AppComponent;