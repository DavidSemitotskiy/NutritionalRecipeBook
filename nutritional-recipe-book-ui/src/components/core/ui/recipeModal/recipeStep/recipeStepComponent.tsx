import { ErrorMessage, Field } from "formik";
import RecipeStepPropsModel from "./models/recipeStepPropsModel";

function RecipeStepComponent({ formikProps, onBlur }: RecipeStepPropsModel) {
  const { values, handleBlur} = formikProps;
  return (
    <>
      <div className="form-group">
        <label>*Recipe Name</label>
        <Field onBlur={(event: React.FocusEvent) => onBlur(event, handleBlur)} type="text" name="recipeName" />
        <ErrorMessage name="recipeName" render={message =><div className="error-message">{message}</div>} />
      </div>
      <div className="form-group">
        <label>Description</label>
        <Field value={values.description ?? ""} onBlur={(event: React.FocusEvent) => onBlur(event, handleBlur)} type="text" name="description" />
        <ErrorMessage name="description" render={message =><div className="error-message">{message}</div>} />
      </div>
      <div className="form-group">
        <label>Category</label>
        <Field value={values.category ?? ""} onBlur={(event: React.FocusEvent) => onBlur(event, handleBlur)} type="text" name="category" />
        <ErrorMessage name="category" render={message =><div className="error-message">{message}</div>} />
      </div>
      <div className="form-group">
        <label>Preparation</label>
        <Field value={values.preparation ?? ""} onBlur={(event: React.FocusEvent) => onBlur(event, handleBlur)} type="text" name="preparation" />
        <ErrorMessage name="preparation" render={message =><div className="error-message">{message}</div>} />
      </div>
      <div className="form-group">
        <label>Total Cooking Time</label>
        <Field value={values.totalCookingTime ?? ""} onBlur={(event: React.FocusEvent) => onBlur(event, handleBlur)} type="number" name="totalCookingTime" />
        <ErrorMessage name="totalCookingTime" render={message =><div className="error-message">{message}</div>} />
      </div>
      <div className="form-group">
        <label>Serving Size</label>
        <Field value={values.servingSize ?? ""} onBlur={(event: React.FocusEvent) => onBlur(event, handleBlur)} type="number" name="servingSize" />
        <ErrorMessage name="servingSize" render={message =><div className="error-message">{message}</div>} />
      </div>
      <div className="form-group">
        <label>Photo Name</label>
        <Field value={values.photoName ?? ""} onBlur={(event: React.FocusEvent) => onBlur(event, handleBlur)} type="text" name="photoName" />
        <ErrorMessage name="photoName" render={message =><div className="error-message">{message}</div>} />
      </div>
      <div className="form-group">
        <label>Video Name</label>
        <Field value={values.videoTutorialName ?? ""} onBlur={(event: React.FocusEvent) => onBlur(event, handleBlur)} type="text" name="videoTutorialName" />
        <ErrorMessage name="videoTutorialName" render={message =><div className="error-message">{message}</div>} />
      </div>
    </>
  );
}

export default RecipeStepComponent;