import { RecipeModel } from "../../../models/recipeModel";

export default interface RecipeCardPropsModel {
  recipe: RecipeModel;
  onDelete?: (deletedRecipe: RecipeModel) => void;
  onUpdate?: (updatedRecipe: RecipeModel) => void;
  recipesToExport?: number[];
  onExport?: (recipeToExport: RecipeModel, isExporting: boolean) => void;
}