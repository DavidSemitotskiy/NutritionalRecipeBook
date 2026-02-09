import * as yup from "yup";

const LENGTHS = {
  STEP_ORDER: { MIN: 0 },
  INSTRUCTION: { MAX: 256 }
};
  
const VALIDATION_MESSAGES = {
  STEP_ORDER: {
    MIN: `Step Order should be greater than ${LENGTHS.STEP_ORDER.MIN}.`,
    REQUIRED: "Step Order is required."
  },
  INSTRUCTION: {
    MAX: `Instruction should not exceed ${LENGTHS.INSTRUCTION.MAX} characters.`,
    REQUIRED: "Instruction is required."
  }
};

const cookingStepSchema = yup.object().shape({
  id: yup.number().nullable().notRequired(),
  recipeId: yup.number().nullable().notRequired(),
  stepOrder: yup
    .number()
    .min(LENGTHS.STEP_ORDER.MIN, VALIDATION_MESSAGES.STEP_ORDER.MIN)
    .required(VALIDATION_MESSAGES.STEP_ORDER.REQUIRED),
  instruction: yup
    .string()
    .max(LENGTHS.INSTRUCTION.MAX, VALIDATION_MESSAGES.INSTRUCTION.MAX)
    .required(VALIDATION_MESSAGES.INSTRUCTION.REQUIRED)
});

export default cookingStepSchema;