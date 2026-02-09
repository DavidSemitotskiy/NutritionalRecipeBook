import * as yup from "yup";

const LENGTHS = {
  INGREDIENT_NAME: { MAX: 256 },
  QUANTITY: { MIN: 0 }
};

const VALIDATION_MESSAGES = {
  INGREDIENT_NAME: {
    MAX: `Ingredient Name should not exceed ${LENGTHS.INGREDIENT_NAME.MAX} characters.`,
    REQUIRED: "Ingredient Name is required."
  },
  QUANTITY: {
    MIN: `Quantity should be greater than ${LENGTHS.QUANTITY.MIN}.`,
    REQUIRED: "Quantity is required."
  },
  MEASUREMENT: {
    REQUIRED: "Measurement is required."
  }
};

const recipeIngredientSchema = yup.object().shape({
  id: yup.number().nullable().notRequired(),
  recipeId: yup.number().nullable().notRequired(),
  ingredientName: yup
    .string()
    .max(LENGTHS.INGREDIENT_NAME.MAX, VALIDATION_MESSAGES.INGREDIENT_NAME.MAX)
    .required(VALIDATION_MESSAGES.INGREDIENT_NAME.REQUIRED),
  quantity: yup
    .number()
    .min(LENGTHS.QUANTITY.MIN, VALIDATION_MESSAGES.QUANTITY.MIN)
    .required(VALIDATION_MESSAGES.QUANTITY.REQUIRED),
  measurement: yup.number().required(VALIDATION_MESSAGES.MEASUREMENT.REQUIRED)
});

export default recipeIngredientSchema;