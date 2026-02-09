import { RecipeIngredientModel, RecipeModel } from "../models/recipeModel";

function ingredientsContainNutrients(ingredients: RecipeIngredientModel[]) {
  return ingredients.every((ingredient: RecipeIngredientModel) => ingredientContainsNutrients(ingredient))
}

function ingredientContainsNutrients(ingredient: RecipeIngredientModel) {
  return ingredient.servingWeightGrams !== null;
}

function getRecipeCalories(recipe: RecipeModel) {
  if (!ingredientsContainNutrients(recipe.recipeIngredients)) {
    return null;
  }

  const totalCalories = recipe.recipeIngredients.reduce((total, ingredient) => total + ingredient.calories!, 0);

  return totalCalories;
}

export {ingredientsContainNutrients, ingredientContainsNutrients, getRecipeCalories};