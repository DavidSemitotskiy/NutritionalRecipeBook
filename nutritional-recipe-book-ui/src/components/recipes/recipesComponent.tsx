import { useContext, useEffect, useState } from "react";
import "./recipesComponent.css";
import { getAllRecipes } from "./services/recipesService";
import { UserContext } from "../core/contexts/userContext/userProviderComponent";
import toast from "react-hot-toast";
import deleteRecipe from "../core/services/deleteRecipeService";
import { ingredientsContainNutrients } from "../core/services/nutrientsService";
import { AiFillWarning } from "react-icons/ai";
import { RecipeModel } from "../core/models/recipeModel";
import { DEFAULT_ERROR_MESSAGE, FAILED_TO_CALCULATE_NUTRIENTS_MESSAGE, RECIPE_CREATED_SUCCESSFULLY_MESSAGE, RECIPE_DELETED_SUCCESSFULLY_MESSAGE, RECIPE_UPDATED_SUCCESSFULLY_MESSAGE, RECIPES_EXPORTED_SUCCESSFULLY_MESSAGE, RECIPES_IMPORTED_SUCCESSFULLY_MESSAGE } from "../core/constants/messages";
import SpinnerComponent from "../core/ui/spinner/spinnerComponent";
import ExportRecipesComponent from "./exportRecipes/exportRecipesComponent";
import RecipeCardComponent from "../core/ui/recipeCard/recipeCardComponent";
import PaginationComponent from "../core/ui/pagination/paginationComponent";
import RecipeModalComponent from "../core/ui/recipeModal/recipeModalComponent";
import ImportRecipesModalComponent from "./importRecipesModal/importRecipesComponent";

function RecipesComponent() {
  const [recipes, setRecipes] = useState<RecipeModel[]>([]);
  const [currentPage, setCurrentPage] = useState(1);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [isRecipeModalOpen, setIsRecipeModalOpen] = useState(false);
  const [isImportRecipesModalOpen, setIsImportRecipesModalOpen] = useState(false);
  const [recipesToExport, setRecipesToExport] = useState<number[]>([]);
  const { token } = useContext(UserContext);

  const pageSize: number = 10;

  const indexOfLastRecipe = currentPage * pageSize;
  const indexOfFirstRecipe = indexOfLastRecipe - pageSize;

  const currentRecipes = recipes
    .sort((currentRecipe, nextRecipe) => nextRecipe.id - currentRecipe.id)
    .slice(indexOfFirstRecipe, indexOfLastRecipe);

  useEffect(() => {
    setIsLoading(true);

    getAllRecipes()
      .then(resolveResponse)
      .then(data => {
        if (!data.success) {
          setError(data.result);

          return;
        }

        setRecipes(data.result);
      })
      .catch(error => setError(DEFAULT_ERROR_MESSAGE))
      .finally(() => setIsLoading(false));
  }, []);

  const changePage = (pageNumber: number) => {
    setCurrentPage(pageNumber);
  };

  const createRecipe = () => {
    if (!token) {
      toast.error("Login first!", { duration: 1000});
      
      return;
    }

    setIsRecipeModalOpen(true);
  };

  const closeRecipeModal = () => {
    setIsRecipeModalOpen(false);
  };

  const confirmRecipeModal = (newRecipe: RecipeModel) => {
    setRecipes([...recipes, newRecipe]);
    toast.success(RECIPE_CREATED_SUCCESSFULLY_MESSAGE);
    closeRecipeModal();
  };

  const handleRecipeDeletion = (deletedRecipe: RecipeModel) => {
    deleteRecipe(deletedRecipe.id, token)
      .then(resolveResponse)
      .then(data => {
        if (!data.success) {
          toast.error(data.result);

          return;
        }

        setRecipes(recipes.filter(recipe => recipe.id !== deletedRecipe.id));
        toast.success(RECIPE_DELETED_SUCCESSFULLY_MESSAGE);
      })
      .catch(error => toast.error(DEFAULT_ERROR_MESSAGE));
  };

  const resolveResponse = async (response: Response) => {
    const result = await response.json();

    if (!response.ok) {
      return { success: false, result};
    }

    return { success: true, result };
  };

  const updateRecipe = (updatedRecipe: RecipeModel) => {
    setRecipes(recipes => recipes.map(recipe => recipe.id === updatedRecipe.id ? updatedRecipe : recipe));
    toast.success(RECIPE_UPDATED_SUCCESSFULLY_MESSAGE);
  };

  const toggleRecipeExport = (recipe: RecipeModel, isExporting: boolean) => {
    if (isExporting) {
      setRecipesToExport(recipesToExport => [...recipesToExport, recipe.id]);

      return;
    }

    setRecipesToExport(recipesToExport => recipesToExport.filter(recipeId => recipeId !== recipe.id));
  }

  const clearRecipesToExport = () => {
    setRecipesToExport([]);
    toast.success(RECIPES_EXPORTED_SUCCESSFULLY_MESSAGE);
  }

  const openImportRecipesModal = () => {
    setIsImportRecipesModalOpen(true);
  };

  const closeImportRecipesModal = () => {
    setIsImportRecipesModalOpen(false);
  };

  const addImportedRecipes = (importedRecipes: RecipeModel[]) => {
    setRecipes(recipes => [...recipes, ...importedRecipes]);
    closeImportRecipesModal();
    const ingredients = importedRecipes.flatMap(recipe => recipe.recipeIngredients);

    if (!ingredientsContainNutrients(ingredients)) {
      toast(() => (
        <span>
          <AiFillWarning /> {FAILED_TO_CALCULATE_NUTRIENTS_MESSAGE}
        </span>
      ));
    }
    
    toast.success(RECIPES_IMPORTED_SUCCESSFULLY_MESSAGE);
  };

  if (isLoading) {
    return <SpinnerComponent />;
  }

  if (error) {
    return <div>{error}</div>;
  }

  return (
    <div className="recipes-page">
      {token && <button onClick={openImportRecipesModal} className="import-button">Import</button>}
      {recipesToExport.length !== 0 && <ExportRecipesComponent ids={recipesToExport} onExportCompleted={clearRecipesToExport}/>}
      {token && <button onClick={createRecipe} className="create-recipe-button">Create new recipe</button>}
      <div className="recipes-list">
        {currentRecipes.map((recipe) => (
          <RecipeCardComponent
            key={recipe.id}
            recipe={recipe}
            onDelete={token ? handleRecipeDeletion : undefined}
            onUpdate={token ? updateRecipe: undefined}
            recipesToExport={recipesToExport}
            onExport={toggleRecipeExport}
          />
        ))}
      </div>
      <PaginationComponent
        currentPage={currentPage}
        changePage={changePage}
        totalElementsCount={recipes.length}
        pageSize={pageSize}
      />
      {isRecipeModalOpen && <RecipeModalComponent
        onClose={closeRecipeModal}
        onConfirm={confirmRecipeModal}
        recipe={null}
      />}
      {isImportRecipesModalOpen && <ImportRecipesModalComponent
        onUploadCompleted={addImportedRecipes}
        onClose={closeImportRecipesModal}
      />}
    </div>
  );
}

export default RecipesComponent;