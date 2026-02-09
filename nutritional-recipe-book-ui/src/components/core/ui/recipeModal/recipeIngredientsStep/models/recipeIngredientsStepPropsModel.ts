import { FormikProps } from "formik";
import { ModalRecipeModel } from "../../models/modalRecipeModel";

export default interface RecipeIngredientsStepPropsModel {
  formikProps: FormikProps<ModalRecipeModel>;
  onBlur: (event: React.FocusEvent, handleBlur: (e: React.FocusEvent<any, Element>) => void) => void;
}