import { RecipeModel } from "../../../models/recipeModel";

export default interface RecipeModalPropsModel {
  onClose: () => void;
  onConfirm: (recipe: RecipeModel) => void;
  recipe: RecipeModel | null;
}