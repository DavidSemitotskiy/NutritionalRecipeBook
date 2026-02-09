import { RecipeModel } from "../../../core/models/recipeModel";

export default interface ImportRecipesModalPropsModel {
  onUploadCompleted: (importedRecipes: RecipeModel[]) => void;
  onClose: () => void;
}