import MEASUREMENT_ENUM from "../../../enums/measurementEnum";
import NutrientsModel from "../../../models/nutrientsModel";

export interface ModalRecipeIngredientModel extends NutrientsModel {
  id: number | null;
  recipeId: number | null;
  ingredientName: string;
  quantity: number;
  measurement: MEASUREMENT_ENUM;
}

export interface ModalCookingStepModel {
  id: number | null;
  recipeId: number | null;
  stepOrder: number;
  instruction: string;
}

export class ModalRecipeModel {
  recipeName: string;
  description: string | null;
  category: string | null;
  preparation: string | null;
  totalCookingTime: number | null;
  servingSize: number | null;
  photo: File | null;
  videoTutorialName: string | null;
  recipeIngredients: ModalRecipeIngredientModel[] | null;
  cookingSteps: ModalCookingStepModel[] | null;

  constructor(
    recipeName: string = "",
    description: string | null = null,
    category: string | null = null,
    preparation: string | null = null,
    totalCookingTime: number | null = null,
    servingSize: number | null = null,
    photo: File | null = null,
    videoTutorialName: string | null = null,
    recipeIngredients: ModalRecipeIngredientModel[] | null = [],
    cookingSteps: ModalCookingStepModel[] | null = []
  ) {
    this.recipeName = recipeName;
    this.description = description;
    this.category = category;
    this.preparation = preparation;
    this.totalCookingTime = totalCookingTime;
    this.servingSize = servingSize;
    this.photo = photo;
    this.videoTutorialName = videoTutorialName;
    this.recipeIngredients = recipeIngredients;
    this.cookingSteps = cookingSteps;
  }
}