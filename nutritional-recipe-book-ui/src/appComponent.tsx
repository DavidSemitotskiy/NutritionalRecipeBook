import { Route, Routes } from "react-router-dom";
import HeaderComponent from "./components/core/layout/header/headerComponent";
import toast, { Toaster } from "react-hot-toast";
import "./appComponent.css";
import { UserProviderComponent } from "./components/core/contexts/userContext/userProviderComponent";
import { NotificationConnectionProviderComponent } from "./components/core/contexts/notificationConnectionContext/notificationConnectionProviderComponent";
import { HOME_PAGE_ROUTE, LOGIN_PAGE_ROUTE, RECIPE_DETAILS_PAGE_ROUTE, REGISTER_PAGE_ROUTE, SHOPPING_LIST_PAGE_ROUTE } from "./components/core/constants/pageRoutes";
import LoginComponent from "./components/login/loginComponent";
import RecipesComponent from "./components/recipes/recipesComponent";
import RegisterComponent from "./components/register/registerComponent";
import RecipeDetailsComponent from "./components/recipeDetails/recipeDetailsComponent";
import ShoppingListComponent from "./components/shoppingList/shoppingListComponent";

function AppComponent() {
  const notifyUser = (message: string) => {
    toast.success(message);
  }

  return (
    <div>
      <Toaster position="top-right" />
      <UserProviderComponent>
        <NotificationConnectionProviderComponent notifyUser={notifyUser}>
          <HeaderComponent />
          <main>
            <Routes>
              <Route path={HOME_PAGE_ROUTE} element={<RecipesComponent />}></Route>
              <Route path={LOGIN_PAGE_ROUTE} element={<LoginComponent />}></Route>
              <Route path={REGISTER_PAGE_ROUTE} element={<RegisterComponent />}></Route>
              <Route path={RECIPE_DETAILS_PAGE_ROUTE} element={<RecipeDetailsComponent />}></Route>
              <Route path={SHOPPING_LIST_PAGE_ROUTE} element={<ShoppingListComponent />}></Route>
            </Routes>
          </main>
        </NotificationConnectionProviderComponent>
      </UserProviderComponent>
    </div>
  );
}

export default AppComponent;