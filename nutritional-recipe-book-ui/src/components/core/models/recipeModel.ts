import MEASUREMENT_ENUM from "../enums/measurementEnum";
import NutrientsModel from "./nutrientsModel";

export interface RecipeModel {
  userId: number;
  recipeName: string;
  description: string;
  category: string;
  preparation: string;
  totalCookingTime: number | null;
  servingSize: number | null;
  photoName: string;
  photoFileName: string;
  videoTutorialName: string;
  videoTutorialFileName: string;
  comments: CommentModel[];
  cookingSteps: CookingStepModel[];
  ratings: RatingModel[];
  recipeIngredients: RecipeIngredientModel[];
  id: number;
}

export interface CommentModel {
  id: number;
  userId: number;
  recipeId: number;
  content: string;
}

export interface CookingStepModel {
  id: number;
  recipeId: number;
  stepOrder: number;
  instruction: string;
}

export interface RatingModel {
  id: number;
  userId: number;
  recipeId: number;
  score: number;
}

export interface RecipeIngredientModel extends NutrientsModel {
  id: number;
  recipeId: number;
  ingredientName: string;
  quantity: number;
  measurement: MEASUREMENT_ENUM;
}