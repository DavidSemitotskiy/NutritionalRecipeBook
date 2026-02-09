import { ingredientContainsNutrients } from "../../core/services/nutrientsService";
import { AiFillWarning } from "react-icons/ai";
import RecipeIngredientPropsModel from "./models/recipeIngredientPropsModel";
import MEASUREMENT_ENUM from "../../core/enums/measurementEnum";

function RecipeIngredientComponent({ recipeIngredient }: RecipeIngredientPropsModel) {
  return (
    <div>
      <span>
        {recipeIngredient.ingredientName} - {recipeIngredient.quantity} {MEASUREMENT_ENUM[recipeIngredient.measurement].toLowerCase()}
      </span>
      {!ingredientContainsNutrients(recipeIngredient) && <span><strong><AiFillWarning /> Ingredient details are invalid</strong></span>}
    </div>
  );
}

export default RecipeIngredientComponent;