import { useContext, useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import defaultRecipeImage from "../../assets/images/defaultRecipeImage.jpg";
import deleteRecipe from "../core/services/deleteRecipeService";
import toast from "react-hot-toast";
import addIngredients from "./services/shoppingListService";
import getRecipeDetails from "../core/services/recipeDetailsService";
import { getRecipeCalories } from "../core/services/nutrientsService";
import { NotificationConnectionContext } from "../core/contexts/notificationConnectionContext/notificationConnectionProviderComponent";
import { HubConnection, HubConnectionBuilder } from "@microsoft/signalr";
import "./recipeDetailsComponent.css";
import { createRating, updateRating } from "./services/ratingService";
import { CommentModel, RecipeModel } from "../core/models/recipeModel";
import { COMMENT_HUB_URL, NOTIFY_USER_HUB_ENDPOINT, SEND_COMMENT_HUB_ENDPOINT } from "../core/constants/apiEndpointURLs";
import { DEFAULT_ERROR_MESSAGE, INGREDIENTS_ADDED_TO_SHOPPING_LIST_SUCCESSFULLY_MESSAGE, NO_CATEGORY_PROVIDED, NO_DESCRIPTION_PROVIDED, NO_PREPARATION_PROVIDED, NO_SERVING_SIZE_PROVIDED, NO_TOTAL_COOKING_TIME_PROVIDED, NOTIFICATION_MESSAGE, RATING_CREATED_SUCCESSFULLY_MESSAGE, RATING_UPDATED_SUCCESSFULLY_MESSAGE, RECIPE_DELETED_SUCCESSFULLY_MESSAGE, RECIPE_UPDATED_SUCCESSFULLY_MESSAGE } from "../core/constants/messages";
import SpinnerComponent from "../core/ui/spinner/spinnerComponent";
import { HOME_PAGE_ROUTE } from "../core/constants/pageRoutes";
import RatingComponent from "../core/ui/rating/ratingComponent";
import RecipeIngredientsComponent from "./recipeIngredients/recipeIngredientsComponent";
import CookingStepsComponent from "./cookingSteps/cookingStepsComponent";
import CommentsComponent from "./comments/commentsComponent";
import RelatedRecipesComponent from "./relatedRecipes/relatedRecipesComponent";
import RecipeModalComponent from "../core/ui/recipeModal/recipeModalComponent";
import hasPermission from "../core/services/permissionService";
import { useAuth } from "../core/contexts/authContext/AuthProviderComponent";

function RecipeDetailsComponent() {
  const { id } = useParams();
  const { user } = useAuth();
  const notificationConnection = useContext<HubConnection | null>(NotificationConnectionContext);
  const navigate = useNavigate();
  const [recipe, setRecipe] = useState<RecipeModel | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [isModalOpen, setIsModalOpen] = useState(false);

  const createCommentConnection = () => {
    const connection = new HubConnectionBuilder()
      .withUrl(COMMENT_HUB_URL)
      .withAutomaticReconnect()
      .build();

    connection.on("RecieveComment", (comment: CommentModel) => {
      setRecipe((recipe: RecipeModel | null) => {
        if (!recipe) {
          return null;
        }
  
        return {...recipe, comments: [...recipe.comments, comment]};
      })
    });

    connection.start().catch((error) => console.log(error));

    return connection;
  };
  
  const [commentConnection] = useState<HubConnection>(createCommentConnection);

  useEffect(() => {
    setIsLoading(true);

    getRecipeDetails(id)
      .then(async (response) => {
        const result = await response.json();

        if (!response.ok) {
          const errorMessage = result.detail || result;
          
          return {success: false, errorMessage};
        }
        
        return {success: true, recipe: result };
      })
      .then(data => {
        if (!data.success) {
          setError(data.errorMessage);

          return;
        }

        setRecipe(data.recipe);
      })
      .catch(error => setError(DEFAULT_ERROR_MESSAGE))
      .finally(() => setIsLoading(false));
  }, [id]);

  if (isLoading) {
    return <SpinnerComponent />;
  }

  if (error || !recipe) {
    return <div>{error}</div>;
  }

  const handleRecipeDeletion = () => {
    deleteRecipe(recipe.id, user!.access_token)
      .then(async (response) => {
        const result = await response.json();

        if (!response.ok) {
          return { success: false, result};
        }

        return { success: true, result };
      })
      .then(data => {
        if (!data.success) {
          toast.error(data.result);

          return;
        }

        toast.success(RECIPE_DELETED_SUCCESSFULLY_MESSAGE);
        navigate(HOME_PAGE_ROUTE);
      })
      .catch(error => toast.error(DEFAULT_ERROR_MESSAGE))
  };

  const openModal = () => {
    setIsModalOpen(true);
  };

  const closeModal = () => {
    setIsModalOpen(false);
  };

  const confirmModal = (updatedRecipe: RecipeModel) => {
    setRecipe(updatedRecipe);
    closeModal();
    toast.success(RECIPE_UPDATED_SUCCESSFULLY_MESSAGE);
  };

  const addToShoppingList = () => {
    const shoppingListIngredients = recipe.recipeIngredients.map(recipeIngredient => ({
      ingredientName: recipeIngredient.ingredientName,
      quantity: recipeIngredient.quantity,
      measurement: recipeIngredient.measurement
    }));

    addIngredients(shoppingListIngredients, user!.access_token)
      .then(() => toast.success(INGREDIENTS_ADDED_TO_SHOPPING_LIST_SUCCESSFULLY_MESSAGE))
      .catch(error => toast.error(DEFAULT_ERROR_MESSAGE));
  };

  const addComment = (comment: CommentModel) => {
    commentConnection.invoke(SEND_COMMENT_HUB_ENDPOINT, comment);
    notificationConnection?.invoke(NOTIFY_USER_HUB_ENDPOINT, recipe.userId, NOTIFICATION_MESSAGE.replace(":recipeName", recipe.recipeName));
  };

  const getUserRating = () => {
    if (!user) {
      return null;
    }

    const userRating = recipe.ratings.find(rating => rating.userId.toLowerCase() === user.profile.sub.toLowerCase());

    return userRating;
  }

  const userRating = getUserRating();

  const addRating = (score: number) => {
    if (!user || getUserRating()) {
      return;
    }

    createRating(recipe.id, { score }, user!.access_token)
      .then(async (response) => {
        const result = await response.json();
        setRecipe((recipe: RecipeModel | null) => {
          if (!recipe) {
            return null;
          }

          return {...recipe, ratings: [...recipe.ratings, result]};
        });

        toast.success(RATING_CREATED_SUCCESSFULLY_MESSAGE);
      })
      .catch(error => toast.error(DEFAULT_ERROR_MESSAGE));
  };

  const replaceRating = (score: number) => {
    updateRating(recipe.id, { score }, user!.access_token)
      .then(async (response) => {
        const result = await response.json();
        setRecipe((recipe: RecipeModel | null) => {
          if (!recipe) {
            return null;
          }

          const existingRatingIndex = recipe.ratings.findIndex(recipeRating => recipeRating.id === result.id);
          const updatedRatings = [...recipe.ratings];
          updatedRatings[existingRatingIndex] = result;

          return {...recipe, ratings: updatedRatings};
        });

        toast.success(RATING_UPDATED_SUCCESSFULLY_MESSAGE);
      })
      .catch(error => toast.error(DEFAULT_ERROR_MESSAGE));
  }

  return (
    <div className="recipe-details-container">
      <div>
        <img src={recipe.photoFileName ?? defaultRecipeImage} alt={recipe.recipeName} />
        <div>
          <h2>{recipe.recipeName}</h2>
          <p><strong>Description</strong> {recipe.description ?? NO_DESCRIPTION_PROVIDED}</p>
          <p><strong>Category:</strong> {recipe.category ?? NO_CATEGORY_PROVIDED}</p>
          <p><strong>Preparation:</strong> {recipe.preparation ?? NO_PREPARATION_PROVIDED}</p>
          <p><strong>Total Cooking Time:</strong> {recipe.totalCookingTime ? `${recipe.totalCookingTime} minutes` : NO_TOTAL_COOKING_TIME_PROVIDED}</p>
          <p><strong>Serving Size:</strong> {recipe.servingSize ?? NO_SERVING_SIZE_PROVIDED}</p>
          <p><strong>Total Calories:</strong> {getRecipeCalories(recipe) ?? "Nutrient calculation failed for one or more ingredients"}</p>
          <RatingComponent
            isRatingsCountShown={true}
            title="Overall rating: "
            recipeId={recipe.id}
            ratings={recipe.ratings}
            onRatingClicked={addRating}
          />
          {userRating &&
            <RatingComponent
              isRatingsCountShown={false}
              title="My rating: "
              recipeId={recipe.id}
              ratings={[userRating]}
              onRatingClicked={replaceRating}
            />
          }
          {recipe.videoTutorialFileName && (
            <div>
              Video
            </div>
          )}

          <RecipeIngredientsComponent recipeIngredients={recipe.recipeIngredients} />
          <CookingStepsComponent cookingSteps={recipe.cookingSteps} />
          <CommentsComponent recipeId={recipe.id} comments={recipe.comments} onCommentCreated={addComment} />
          {hasPermission(user, recipe.userId) && <button onClick={handleRecipeDeletion} className="button delete-button">Delete</button>}
          {hasPermission(user, recipe.userId) && <button onClick={openModal} className="button update-recipe-button">Update</button>}
          {user && <button onClick={addToShoppingList} className="button add-ingredients-button">Add to shopping list</button>}
        </div>
      </div>

      <RelatedRecipesComponent recipeId={recipe.id} />
      {isModalOpen && <RecipeModalComponent
        onClose={closeModal}
        onConfirm={confirmModal}
        recipe={recipe}
      />}
    </div>
  );
}

export default RecipeDetailsComponent;