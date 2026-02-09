import { useEffect, useState } from "react";
import getRelatedRecipes from "./services/relatedRecipesService";
import RelatedRecipesPropsModel from "./models/relatedRecipesPropsModel";
import SearchRecipesFilterModel from "./models/searchRecipesFilterModel";
import { DEFAULT_ERROR_MESSAGE } from "../../core/constants/messages";
import { RecipeModel } from "../../core/models/recipeModel";
import SpinnerComponent from "../../core/ui/spinner/spinnerComponent";
import RecipeCardComponent from "../../core/ui/recipeCard/recipeCardComponent";

function RelatedRecipesComponent({ recipeId }: RelatedRecipesPropsModel ) {
  const [relatedRecipes, setRelatedRecipes] = useState<RecipeModel[]>([])
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const searchRecipesFilter: SearchRecipesFilterModel = {
      ignoreId: recipeId,
      count: 5
    };

    setIsLoading(true);

    getRelatedRecipes(searchRecipesFilter)
      .then(async (response) => {
        const result = await response.json();

        if (!response.ok) {
          return { success: false, result};
        }
    
        return { success: true, result };
      })
      .then(data => {
        if (!data.success) {
          setError(data.result);

          return;
        }

        setRelatedRecipes(data.result);
      })
      .catch(error => setError(DEFAULT_ERROR_MESSAGE))
      .finally(() => setIsLoading(false));
  }, [recipeId]);

  if (isLoading) {
    return <SpinnerComponent />;
  }

  if (error) {
    return <div>{error}</div>;
  }

  return (
    <div>
      <h3>Related recipes:</h3>
      <div className="recipes-list">
        {relatedRecipes.map(recipe => (
          <RecipeCardComponent key={recipe.id} recipe={recipe} />
        ))}
      </div>
    </div>
  );
}

export default RelatedRecipesComponent;