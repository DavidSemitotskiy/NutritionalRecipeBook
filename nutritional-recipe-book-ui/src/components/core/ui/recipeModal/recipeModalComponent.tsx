import { useContext, useEffect, useState } from "react";
import { createRecipe, updateRecipe } from "./services/recipeService";
import "./recipeModalComponent.css";
import { UserContext } from "../../contexts/userContext/userProviderComponent";
import { Form, Formik, FormikHelpers } from "formik";
import recipeSchema from "./schemas/recipeSchema";
import { ingredientsContainNutrients } from "../../services/nutrientsService";
import { FcRight, FcLeft  } from "react-icons/fc";
import STEP_ENUM from "./enums/stepEnum";
import RecipeModalPropsModel from "./models/recipeModalPropsModel";
import { ModalRecipeModel } from "./models/modalRecipeModel";
import RECIPE_MODAL_ACTION_ENUM from "./enums/recipeModalActionEnum";
import ValidationErrorModel from "../../models/validationErrorModel";
import { DEFAULT_ERROR_MESSAGE, FAILED_TO_CALCULATE_NUTRIENTS_MESSAGE, FAILED_TO_UPDATE_RECIPE_PHOTO_MESSAGE } from "../../constants/messages";
import { CookingStepModel, RecipeIngredientModel, RecipeModel } from "../../models/recipeModel";
import RecipeStepComponent from "./recipeStep/recipeStepComponent";
import RecipeIngredientsStepComponent from "./recipeIngredientsStep/recipeIngredientsStepComponent";
import CookingStepsStepComponent from "./cookingStepsStep/cookingStepsStepComponent";
import SpinnerComponent from "../spinner/spinnerComponent";
import { BlobClient } from "@azure/storage-blob";
import CONTENT_TYPES from "../../constants/contentTypes";
import { warning } from "../../services/toastService";

function RecipeModalComponent({ onClose, onConfirm, recipe }: RecipeModalPropsModel) {
  const action = recipe ? RECIPE_MODAL_ACTION_ENUM.UPDATE : RECIPE_MODAL_ACTION_ENUM.CREATE;
  const confirmButtonName = recipe ? "Update" : "Create";
  const { token } = useContext(UserContext);
  const [errorMessages, setErrorMessages] = useState<string[]>([]);
  const [step, setStep] = useState<STEP_ENUM>(STEP_ENUM.RECIPE);
  const [isLoading, setIsLoading] = useState(false);
  const [photoFile, setPhotoFile] = useState<File | null>(null);

  useEffect(() => {
    if (!recipe || !recipe.photoFileName) {
      return;
    }

    setIsLoading(true);
    const blobClient = new BlobClient(recipe.photoFileName);

    blobClient
      .download()
      .then(async (response) => {
        const blobPart = await response.blobBody;
        const photoFile = new File([blobPart!], recipe.photoFileName, {type: CONTENT_TYPES.IMAGE})
        setPhotoFile(photoFile);
      })
      .finally(() => setIsLoading(false));
  }, [recipe]);

  const submit = (upsertRecipe: ModalRecipeModel, formikHelpers: FormikHelpers<ModalRecipeModel>) => {
    const formData = createRecipeFormData(upsertRecipe);
    let recipeActionPromise;

    switch (action) {
      case RECIPE_MODAL_ACTION_ENUM.CREATE:
        recipeActionPromise = createRecipe(formData, token);
        break;
      case RECIPE_MODAL_ACTION_ENUM.UPDATE:
        recipeActionPromise = updateRecipe(recipe!.id, formData, token);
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
          warning(FAILED_TO_CALCULATE_NUTRIENTS_MESSAGE);
        }

        if (upsertRecipe.photo && !data.result.photoFileName) {
          warning(FAILED_TO_UPDATE_RECIPE_PHOTO_MESSAGE);
        }

        onConfirm(data.result);
      })
      .catch(error => setErrorMessages([DEFAULT_ERROR_MESSAGE]))
      .finally(() => formikHelpers.setSubmitting(false));
  };

  const createRecipeFormData = (upsertRecipe: ModalRecipeModel) => {
    const formData = new FormData();

    const appendIfExists = (key: string, value: string | number | File | null) => {
      if (!value) {
        return;
      }

      const formPropertyValue = value instanceof File ? value : value.toString();
      formData.append(key, formPropertyValue);
    };

    const simpleFields = [
      {key: "recipeName", value: upsertRecipe.recipeName},
      {key: "description", value: upsertRecipe.description},
      {key: "category", value: upsertRecipe.category},
      {key: "preparation", value: upsertRecipe.preparation},
      {key: "totalCookingTime", value: upsertRecipe.totalCookingTime},
      {key: "servingSize", value: upsertRecipe.servingSize},
      {key: "photo", value: upsertRecipe.photo},
      {key: "videoTutorialName", value: upsertRecipe.videoTutorialName}
    ];

    simpleFields.forEach(field => appendIfExists(field.key, field.value));

    upsertRecipe.recipeIngredients!.forEach((ingredient, index) => {
      (["id", "recipeId", "ingredientName", "quantity", "measurement"] as (keyof RecipeIngredientModel)[]).map(field =>
        appendIfExists(`recipeIngredients[${index}].${field}`, ingredient[field]));
    });

    upsertRecipe.cookingSteps!.forEach((cookingStep, index) => {
      (["id", "recipeId", "stepOrder", "instruction", "measurement"] as (keyof CookingStepModel)[]).map(field =>
        appendIfExists(`cookingSteps[${index}].${field}`, cookingStep[field]));
    });

    return formData;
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
      photoFile,
      recipe.videoTutorialName,
      recipe.recipeIngredients,
      recipe.cookingSteps
    );
  };

  const validateAndClearErrorMessagesOnBlur = (event: React.FocusEvent, handleBlur: (e: React.FocusEvent<any, Element>) => void) => {
    if (errorMessages.length > 0) {
      setErrorMessages([]);
    }

    handleBlur(event);
  };

  if (isLoading) {
    return (
      <div className="modal-overlay">
        <div className="modal-content">
          <SpinnerComponent />
        </div>
      </div>
    );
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