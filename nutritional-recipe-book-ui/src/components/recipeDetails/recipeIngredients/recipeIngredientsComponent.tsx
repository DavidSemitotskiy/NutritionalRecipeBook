import RecipeIngredientsPropsModel from "./models/recipeIngredientsPropsModel";
import RecipeIngredientComponent from "./recipeIngredientComponent";

function RecipeIngredientsComponent({ recipeIngredients }: RecipeIngredientsPropsModel) {
  return (
    <div>
      <h3>Ingredients</h3>
      <div>
        <ul>
          {recipeIngredients.map((ingredient) => (
            <li key={ingredient.id}><RecipeIngredientComponent recipeIngredient={ingredient} /></li>
          ))}
        </ul>
      </div>
    </div>
  );
}

export default RecipeIngredientsComponent;