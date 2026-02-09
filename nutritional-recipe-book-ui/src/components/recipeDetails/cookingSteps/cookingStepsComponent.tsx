import CookingStepComponent from "./cookingStepComponent";
import CookingStepsPropsModel from "./models/cookingStepsPropsModel";

function CookingStepsComponent({ cookingSteps }: CookingStepsPropsModel) {
  const sortedStepsByOrder = cookingSteps.sort(step => step.stepOrder);

  return (
    <div>
        <h3>Cooking Steps</h3>
        <div>
          <ul>
            {sortedStepsByOrder.map((step) => (
              <li key={step.id}><CookingStepComponent cookingStep={step} /></li>
            ))}
          </ul>
        </div>
    </div>
  );
}

export default CookingStepsComponent;