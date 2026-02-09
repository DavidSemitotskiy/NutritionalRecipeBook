import ShoppingListIngredientsPropsModel from "./models/shoppingListIngredientsPropsModel";
import ShoppingListIngredientComponent from "./shoppingListIngredientComponent";

function ShoppingListIngredientsComponent({ shoppingListIngredients }: ShoppingListIngredientsPropsModel) {
  return (
    <div>
      <h3>Ingredients</h3>
      <div>
        <ul>
          {shoppingListIngredients.map((ingredient) => (
            <li key={ingredient.id}><ShoppingListIngredientComponent shoppingListIngredient={ingredient} /></li>
          ))}
        </ul>
      </div>
    </div>
  );
}

export default ShoppingListIngredientsComponent;