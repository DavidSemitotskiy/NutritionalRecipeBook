import MEASUREMENT_ENUM from "../../core/enums/measurementEnum";

export interface UserShoppingListModel {
  id: number;
  userId: number;
  shoppingListIngredients: ShoppingListIngredientModel[];
}

export interface ShoppingListIngredientModel {
  id: number;
  ingredientName: string;
  quantity: number;
  measurement: MEASUREMENT_ENUM;
}