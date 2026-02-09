import MEASUREMENT_ENUM from "../../core/enums/measurementEnum";
import ShoppingListIngredientPropsModel from "./models/shoppingListIngredientPropsModels";

function ShoppingListIngredientComponent({ shoppingListIngredient }: ShoppingListIngredientPropsModel) {
  return (
    <div>
      <span>
        {shoppingListIngredient.ingredientName} - {shoppingListIngredient.quantity} {MEASUREMENT_ENUM[shoppingListIngredient.measurement].toLowerCase()}
      </span>
    </div>);
}

export default ShoppingListIngredientComponent;