import { ErrorMessage, Field, FormikErrors } from "formik";
import RecipeStepPropsModel from "./models/recipeStepPropsModel";
import { ModalRecipeModel } from "../models/modalRecipeModel";
import { useState } from "react";
import FILE_EXTENSIONS from "../../../constants/fileExtensions";
import "./recipeStepComponent.css";

function RecipeStepComponent({ formikProps, onBlur }: RecipeStepPropsModel) {
  const { values, handleBlur} = formikProps;
  const [isShowingUploadedPhoto, setIsShowingUploadedPhoto] = useState<boolean>(() => formikProps.values.photo !== null);
  const photoPropertyName = "photo";

  const onChangeFile = (event: React.ChangeEvent<HTMLInputElement>, setFieldValue: (field: string, value: any, shouldValidate?: boolean) => Promise<void | FormikErrors<ModalRecipeModel>>) => {
    setFieldValue(photoPropertyName, event.currentTarget.files![0]);
    setIsShowingUploadedPhoto(false);
  };

  const clearPhoto = (setFieldValue: (field: string, value: any, shouldValidate?: boolean) => Promise<void | FormikErrors<ModalRecipeModel>>) => {
    setFieldValue(photoPropertyName, null);
    setIsShowingUploadedPhoto(false);
  };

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
        <label>Photo</label>
        {isShowingUploadedPhoto && <div>
          <a href={formikProps.values.photo!.name}>Uploaded image</a>
          <button className="button clear-button" onClick={() => clearPhoto(formikProps.setFieldValue)}>Clear</button>
        </div>}
        <input
          id={photoPropertyName}
          type="file"
          accept={FILE_EXTENSIONS.JPG}
          onBlur={(event: React.FocusEvent) => onBlur(event, handleBlur)}
          onChange={(event: React.ChangeEvent<HTMLInputElement>) => onChangeFile(event, formikProps.setFieldValue)}
        />
        <ErrorMessage name={photoPropertyName} render={message =><div className="error-message">{message}</div>} />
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