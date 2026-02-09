import CookingStepPropsModel from "./models/cookingStepPropsModel";

function CookingStepComponent({ cookingStep }: CookingStepPropsModel) {
  
  return (
    <div>
      <h4>Step {cookingStep.stepOrder}</h4>
      <p>{cookingStep.instruction}</p>
    </div>
  );
}

export default CookingStepComponent;