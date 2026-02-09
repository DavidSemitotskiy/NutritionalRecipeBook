import { useContext, useState } from "react";
import { createRecipe, updateRecipe } from "./services/recipeService";
import "./recipeModalComponent.css";
import { UserContext } from "../../contexts/userContext/userProviderComponent";
import { Form, Formik, FormikHelpers } from "formik";
import recipeSchema from "./schemas/recipeSchema";
import toast from "react-hot-toast";
import { AiFillWarning } from "react-icons/ai";
import { ingredientsContainNutrients } from "../../services/nutrientsService";
import { FcRight, FcLeft  } from "react-icons/fc";
import STEP_ENUM from "./enums/stepEnum";
import RecipeModalPropsModel from "./models/recipeModalPropsModel";
import { ModalRecipeModel } from "./models/modalRecipeModel";
import RECIPE_MODAL_ACTION_ENUM from "./enums/recipeModalActionEnum";
import ValidationErrorModel from "../../models/validationErrorModel";
import { DEFAULT_ERROR_MESSAGE, FAILED_TO_CALCULATE_NUTRIENTS_MESSAGE } from "../../constants/messages";
import { RecipeModel } from "../../models/recipeModel";
import RecipeStepComponent from "./recipeStep/recipeStepComponent";
import RecipeIngredientsStepComponent from "./recipeIngredientsStep/recipeIngredientsStepComponent";
import CookingStepsStepComponent from "./cookingStepsStep/cookingStepsStepComponent";

function RecipeModalComponent({ onClose, onConfirm, recipe }: RecipeModalPropsModel) {
  const action = recipe ? RECIPE_MODAL_ACTION_ENUM.UPDATE : RECIPE_MODAL_ACTION_ENUM.CREATE;
  const confirmButtonName = recipe ? "Update" : "Create";
  const { token } = useContext(UserContext);
  const [errorMessages, setErrorMessages] = useState<string[]>([]);
  const [step, setStep] = useState<STEP_ENUM>(STEP_ENUM.RECIPE);

  const submit = (upsertRecipe: ModalRecipeModel, formikHelpers: FormikHelpers<ModalRecipeModel>) => {
    const upsert: ModalRecipeModel = {
      ...upsertRecipe,
      description: upsertRecipe.description || null,
      category: upsertRecipe.category || null,
      preparation: upsertRecipe.preparation || null,
      photoName: upsertRecipe.photoName || null,
      totalCookingTime: upsertRecipe.totalCookingTime || null,
      servingSize: upsertRecipe.servingSize || null,
      videoTutorialName: upsertRecipe.videoTutorialName || null,
      recipeIngredients: upsertRecipe.recipeIngredients!.length !== 0 ? upsertRecipe.recipeIngredients : null,
      cookingSteps: upsertRecipe.cookingSteps!.length !== 0 ? upsertRecipe.cookingSteps : null
    };

    let recipeActionPromise;
    
    switch (action) {
      case RECIPE_MODAL_ACTION_ENUM.CREATE:
        recipeActionPromise = createRecipe(upsert, token);
        break;
      case RECIPE_MODAL_ACTION_ENUM.UPDATE:
        recipeActionPromise = updateRecipe(recipe!.id, upsert, token);
        break;
    }

    recipeActionPromise
      .then(async (response) => {
        const result = await response.json();

        if (!response.ok) {
          const errorMessages = result.errors?.map((error: ValidationErrorModel) => error.errorMessage)
            || [result];
        
          return { success: false, errorMessages };
        }
        
        return { success: true, result};
      })
      .then(data => {
        if (!data.success) {
          setErrorMessages(data.errorMessages);

          return;
        }

        if (!ingredientsContainNutrients(data.result.recipeIngredients)) {
          toast(() => (
            <span>
              <AiFillWarning /> {FAILED_TO_CALCULATE_NUTRIENTS_MESSAGE}
            </span>
          ));
        }

        onConfirm(data.result);
      })
      .catch(error => setErrorMessages([DEFAULT_ERROR_MESSAGE]))
      .finally(() => formikHelpers.setSubmitting(false));
  };

  const getInitialValue = (recipe: RecipeModel | null): ModalRecipeModel => {
    if (!recipe) {
      return new ModalRecipeModel();
    }

    return new ModalRecipeModel(
      recipe.recipeName,
      recipe.description,
      recipe.category,
      recipe.preparation,
      recipe.totalCookingTime,
      recipe.servingSize,
      recipe.photoName,
      recipe.videoTutorialName,
      recipe.recipeIngredients,
      recipe.cookingSteps
    );
  }

  const validateAndClearErrorMessagesOnBlur = (event: React.FocusEvent, handleBlur: (e: React.FocusEvent<any, Element>) => void) => {
    if (errorMessages.length > 0) {
      setErrorMessages([]);
    }

    handleBlur(event);
  }

  return (
    <div className="modal-overlay">
      <div className="modal-content">
        <Formik
          initialValues={getInitialValue(recipe)}
          validationSchema={recipeSchema}
          onSubmit={submit}
          validateOnMount>
          {(formikProps) => (
            <>
              <div className="navigation-buttons">
                {step > STEP_ENUM.RECIPE && <FcLeft className="previous-step" onClick={() => setStep(step => step - 1)} />}
                {step < STEP_ENUM.COOKING_STEP && <FcRight className="next-step" onClick={() => setStep(step => step + 1)} />}
              </div>
              <Form className="create-recipe-form">
                <div className="form-group">
                  {errorMessages.length > 0 && errorMessages.map((errorMessage, index) => (
                    <div key={index} className="error-message">{errorMessage}</div>
                  ))}
                </div>
                {step === STEP_ENUM.RECIPE && <RecipeStepComponent formikProps={formikProps} onBlur={validateAndClearErrorMessagesOnBlur} />}
                {step === STEP_ENUM.RECIPE_INGREDIENT && <RecipeIngredientsStepComponent formikProps={formikProps} onBlur={validateAndClearErrorMessagesOnBlur} />}
                {step === STEP_ENUM.COOKING_STEP && <CookingStepsStepComponent formikProps={formikProps} onBlur={validateAndClearErrorMessagesOnBlur} />}
                <div className="form-group">
                  <input
                    type="submit"
                    value={confirmButtonName}
                    className="submit-button"
                    disabled={!formikProps.isValid || formikProps.isSubmitting}
                  />
                  <input
                    onClick={onClose}
                    type="button"
                    className="close-button"
                    value="Close"
                  />
                </div>
              </Form>
            </>
          )}
        </Formik>
      </div>
    </div>
  );
}

export default RecipeModalComponent;