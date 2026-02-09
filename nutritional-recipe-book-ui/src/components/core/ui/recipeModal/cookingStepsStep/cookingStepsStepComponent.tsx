import { Field, FieldArray } from "formik";
import CookingStepsStepPropsModel from "./models/cookingStepsStepPropsModel";
import NestedErrorMessageComponent from "../nestedErrorMessage/nestedErrorMessageComponent";

function CookingStepsStepComponent({ formikProps, onBlur }: CookingStepsStepPropsModel) {
  const { values, handleBlur } = formikProps;

  return (
    <>
      <label>Cooking Steps</label>
      {values.cookingSteps && 
        <FieldArray
          name="cookingSteps"
          render={(arrayHelpers) => (
            <div>
              {values.cookingSteps!.map((cookingStep, index) => (
                <div className="cooking-step" key={index}>
                  <NestedErrorMessageComponent name={`cookingSteps[${index}].stepOrder`}/>
                  <NestedErrorMessageComponent name={`cookingSteps[${index}].instruction`}/>
                  <label>*Step Order: </label>
                  <Field onBlur={(event: React.FocusEvent) => onBlur(event, handleBlur)} type="number" name={`cookingSteps[${index}].stepOrder`} />
                  <label>*Instruction: </label>
                  <Field onBlur={(event: React.FocusEvent) => onBlur(event, handleBlur)} type="text" name={`cookingSteps[${index}].instruction`} />
                  <input type="button" className="button delete-button" value="Delete" onClick={() => arrayHelpers.remove(index)} />
                </div>
              ))}
              <div className="form-group">
                <input
                  onClick={() => arrayHelpers.push({ stepOrder: 1, instruction: "" })}
                  type="button"
                  value="Add Cooking Step"
                />
              </div>
            </div>
        )}/>
      }
    </>
  );
}

export default CookingStepsStepComponent;