import defaultRecipeImage from "../../../../assets/images/defaultRecipeImage.jpg";
import "./recipeCardComponent.css";
import { useNavigate } from "react-router-dom";
import { useContext, useRef, useState } from "react";
import toast from "react-hot-toast";
import getRecipeDetails from "../../services/recipeDetailsService";
import RecipeCardPropsModel from "./models/recipeCardPropsModel";
import { RecipeModel } from "../../models/recipeModel";
import { RECIPE_DETAILS_PAGE_ROUTE } from "../../constants/pageRoutes";
import { DEFAULT_ERROR_MESSAGE, NO_CATEGORY_PROVIDED, NO_TOTAL_COOKING_TIME_PROVIDED } from "../../constants/messages";
import RatingComponent from "../rating/ratingComponent";
import RecipeModalComponent from "../recipeModal/recipeModalComponent";
import { UserContext } from "../../contexts/userContext/userProviderComponent";
import hasPermission from "../../services/permissionService";

function RecipeCardComponent({ recipe, onDelete, onUpdate, recipesToExport, onExport }: RecipeCardPropsModel) {
  const { userInfo } = useContext(UserContext);
  const navigate = useNavigate();
  const [isModalOpen, setIsModalOpen] = useState(false);
  const detailedRecipe = useRef(recipe);

  const isChecked = recipesToExport?.includes(recipe.id) ?? false;
  const recipeImage = recipe.photoFileName ?? defaultRecipeImage;

  const navigateToRecipeDetails = (id: number) => {
    navigate(RECIPE_DETAILS_PAGE_ROUTE.replace(":id", id.toString()));
  }

  const deleteRecipe = (event: React.MouseEvent) => {
    event.stopPropagation();
    onDelete!(recipe);
  };

  const openModal = (event: React.MouseEvent) => {
    event.stopPropagation();
    getRecipeDetails(recipe.id.toString())
      .then(async (response) => {
        const result = await response.json();
        detailedRecipe.current = result;
        setIsModalOpen(true);
      })
      .catch(error => toast.error(DEFAULT_ERROR_MESSAGE));
  };

  const confirmModal = (updatedRecipe: RecipeModel) => {
    closeModal();
    onUpdate!(updatedRecipe);
  };

  const closeModal = () => {
    setIsModalOpen(false);
  };

  const exportRecipe = (event: React.MouseEvent) => {
    event.stopPropagation();
    onExport!(recipe, !isChecked);
  };

  return (
    <>
      <div className="recipe-card" onClick={() => navigateToRecipeDetails(recipe.id)}>
        <img src={recipeImage} alt={recipe.recipeName} />
        <div className="recipe-info">
          <h3>{recipe.recipeName}</h3>
          <p>Category: {recipe.category ?? NO_CATEGORY_PROVIDED}</p>
          <p>Total cooking time: {recipe.totalCookingTime ?? NO_TOTAL_COOKING_TIME_PROVIDED}</p>
          <RatingComponent isRatingsCountShown={true} title="Rating: " ratings={recipe.ratings} />
          <p></p>
        </div>
        {hasPermission(userInfo, recipe.userId) && onDelete && <button onClick={deleteRecipe} className="button delete-button">Delete</button>}
        {hasPermission(userInfo, recipe.userId) && onUpdate && <button onClick={openModal} className="button update-recipe-button">Update</button>}
        {onExport && <label><input type="checkbox" checked={isChecked} onClick={exportRecipe}/>Export</label>}
      </div>
      {isModalOpen && <RecipeModalComponent
        onClose={closeModal}
        onConfirm={confirmModal}
        recipe={detailedRecipe.current}
      />}
    </>
  );
}

export default RecipeCardComponent;