import * as yup from "yup";
import recipeIngredientSchema from "./recipeIngredientSchema";
import cookingStepSchema from "./cookingStepSchema";
import FILE_EXTENSIONS from "../../../constants/fileExtensions";

const LENGTHS = {
  RECIPE_NAME: { MAX: 256 },
  DESCRIPTION: { MAX: 500 },
  CATEGORY: { MAX: 100 },
  PREPARATION: { MAX: 500 },
  TOTAL_COOKING_TIME: { MIN: 1 },
  SERVING_SIZE: { MIN: 1 },
  PHOTO_NAME: { MAX: 256 },
  VIDEO_TUTORIAL_NAME: { MAX: 256 }
};

const VALIDATION_MESSAGES = {
  RECIPE_NAME: {
    MAX: `Recipe Name should not exceed ${LENGTHS.RECIPE_NAME.MAX} characters.`,
    REQUIRED: "Recipe Name is required.",
  },
  DESCRIPTION: {
    MAX: `Description should not exceed ${LENGTHS.DESCRIPTION.MAX} characters.`
  },
  CATEGORY: {
    MAX: `Category should not exceed ${LENGTHS.CATEGORY.MAX} characters.`
  },
  PREPARATION: {
    MAX: `Preparation should not exceed ${LENGTHS.PREPARATION.MAX} characters.`
  },
  TOTAL_COOKING_TIME: {
    MIN: `Total Cooking Time should be at least ${LENGTHS.TOTAL_COOKING_TIME.MIN} minutes.`
  },
  SERVING_SIZE: {
    MIN: `Serving Size should be at least ${LENGTHS.SERVING_SIZE.MIN}.`
  },
  PHOTO: {
    EXTENSION: "File should have a .jpg extension.",
    MAX: `Photo Name should not exceed ${LENGTHS.PHOTO_NAME.MAX} characters.`
  },
  VIDEO_TUTORIAL_NAME: {
    MAX: `Video Tutorial Name should not exceed ${LENGTHS.VIDEO_TUTORIAL_NAME.MAX} characters.`
  },
};

const recipeSchema = yup.object().shape({
  recipeName: yup
    .string()
    .max(LENGTHS.RECIPE_NAME.MAX, VALIDATION_MESSAGES.RECIPE_NAME.MAX)
    .required(VALIDATION_MESSAGES.RECIPE_NAME.REQUIRED),
  description: yup
    .string()
    .max(LENGTHS.DESCRIPTION.MAX, VALIDATION_MESSAGES.DESCRIPTION.MAX)
    .notRequired(),
  category: yup
    .string()
    .max(LENGTHS.CATEGORY.MAX, VALIDATION_MESSAGES.CATEGORY.MAX)
    .notRequired(),
  preparation: yup
    .string()
    .max(LENGTHS.PREPARATION.MAX, VALIDATION_MESSAGES.PREPARATION.MAX)
    .notRequired(),
  totalCookingTime: yup
    .number()
    .min(LENGTHS.SERVING_SIZE.MIN, VALIDATION_MESSAGES.TOTAL_COOKING_TIME.MIN)
    .notRequired(),
  servingSize: yup
    .number()
    .min(LENGTHS.SERVING_SIZE.MIN, VALIDATION_MESSAGES.SERVING_SIZE.MIN)
    .notRequired(),
  photo: yup
    .mixed<File>()
    .nullable()
    .test(VALIDATION_MESSAGES.PHOTO.EXTENSION, value => {
      return value ? value.name.toLowerCase().endsWith(FILE_EXTENSIONS.JPG) : true;
    })
    .test(VALIDATION_MESSAGES.PHOTO.MAX, value => {
      return value ? value.name.length <= LENGTHS.PHOTO_NAME.MAX : true;
    }),
  videoTutorialName: yup
    .string()
    .max(LENGTHS.VIDEO_TUTORIAL_NAME.MAX, VALIDATION_MESSAGES.VIDEO_TUTORIAL_NAME.MAX)
    .notRequired(),
  recipeIngredients: yup.array().of(recipeIngredientSchema).nullable().notRequired(),
  cookingSteps: yup.array().of(cookingStepSchema).nullable().notRequired()
});

export default recipeSchema;