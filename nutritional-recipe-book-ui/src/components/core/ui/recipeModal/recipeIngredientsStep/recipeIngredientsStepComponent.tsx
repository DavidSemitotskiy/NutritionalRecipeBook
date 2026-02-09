import { Field, FieldArray } from "formik";
import RecipeIngredientsStepPropsModel from "./models/recipeIngredientsStepPropsModel";
import MEASUREMENT_ENUM from "../../../enums/measurementEnum";
import NestedErrorMessageComponent from "../nestedErrorMessage/nestedErrorMessageComponent";

function RecipeIngredientsStepComponent({ formikProps, onBlur }: RecipeIngredientsStepPropsModel) {
  const { values, handleBlur } = formikProps;
  const getMeasurements = () => {
    return Object.values(MEASUREMENT_ENUM).filter(value => typeof(value) === "number");
  };

  const changeSelectValue = (event: React.ChangeEvent<HTMLSelectElement>, fieldName: string) => {
    const value = parseInt(event.target.value);
    formikProps.setFieldValue(fieldName, value);
  };

  return (
    <>
      <label>Recipe Ingredients</label>
      {values.recipeIngredients &&
        <FieldArray
          name="recipeIngredients"
          render={(arrayHelpers) => (
            <div>
              {values.recipeIngredients!.map((ingredient, index) => (
                <div className="recipe-ingredient" key={index}>
                  <NestedErrorMessageComponent name={`recipeIngredients[${index}].ingredientName`}/>
                  <NestedErrorMessageComponent name={`recipeIngredients[${index}].quantity`}/>
                  <NestedErrorMessageComponent name={`recipeIngredients[${index}].measurement`}/>
                  <label>*Ingredient Name: </label>
                  <Field onBlur={(event: React.FocusEvent) => onBlur(event, handleBlur)} type="text" name={`recipeIngredients[${index}].ingredientName`} />
                  <label>*Quantity: </label>
                  <Field onBlur={(event: React.FocusEvent) => onBlur(event, handleBlur)} type="number" name={`recipeIngredients[${index}].quantity`} />
                  <label>*Measurement: </label>
                  <Field
                    as="select"
                    onChange={(event: React.ChangeEvent<HTMLSelectElement>) => changeSelectValue(event, `recipeIngredients[${index}].measurement`)}
                    name={`recipeIngredients[${index}].measurement`}
                    onBlur={(event: React.FocusEvent) => onBlur(event, handleBlur)}>
                      {getMeasurements().map((option, index) => (
                        <option key={index} value={option}>
                          {MEASUREMENT_ENUM[option as number].toLowerCase()}
                        </option>
                      ))}
                  </Field>
                  <input type="button" className="button delete-button" value="Delete" onClick={() => arrayHelpers.remove(index)} />
                </div>
              ))}
              <div className="form-group">
                <input
                  onClick={() => arrayHelpers.push({ ingredientName: "", quantity: 1, measurement: 0})}
                  type="button"
                  value="Add Ingredient"
                />
              </div>
            </div>
        )}/>
      }
    </>
  );
}

export default RecipeIngredientsStepComponent;