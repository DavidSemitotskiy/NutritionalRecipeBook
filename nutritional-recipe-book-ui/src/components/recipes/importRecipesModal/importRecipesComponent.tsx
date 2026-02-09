import { ErrorMessage, Form, Formik, FormikErrors, FormikHelpers } from "formik";
import importFileSchema from "./schemas/importFileSchema";
import importRecipes from "./services/importRecipesService";
import { useContext, useState } from "react";
import { UserContext } from "../../core/contexts/userContext/userProviderComponent";
import ImportRecipesModalPropsModel from "./models/importRecipesModalPropsModel";
import ImportedFileModel from "./models/importedFileModel";
import ValidationErrorModel from "../../core/models/validationErrorModel";
import STATUS_CODES from "../../core/constants/statusCodes";
import { DEFAULT_ERROR_MESSAGE } from "../../core/constants/messages";
import FILE_EXTENSIONS from "../../core/constants/fileExtensions";

function ImportRecipesModalComponent({onUploadCompleted, onClose}: ImportRecipesModalPropsModel) {
  const {token} = useContext(UserContext);
  const [errorMessages, setErrorMessages] = useState<string[]>([]);
  const filePropertyName = "file";

  const uploadFile = (importedFile: ImportedFileModel, formikHelpers: FormikHelpers<ImportedFileModel>) => {
    const formData = new FormData();
    formData.append(filePropertyName, importedFile.file!);

    importRecipes(formData, token)
      .then(async (response) => {
        const result = await response.json();

        if (response.status === STATUS_CODES.BAD_REQUEST) {
          const errorMessages = result.errors?.map((error: ValidationErrorModel) => `${error.propertyName} - ${error.errorMessage}`) ?? [result];

          return { success: false, errorMessages};
        }

        return {success: true, result};
      })
      .then(data => {
        if (!data.success) {
          setErrorMessages(data.errorMessages);

          return;
        }

        onUploadCompleted(data.result)
      })
      .catch(error => setErrorMessages([DEFAULT_ERROR_MESSAGE]))
      .finally(() => formikHelpers.setSubmitting(false));
  };

  const onChangeFile = (event: React.ChangeEvent<HTMLInputElement>, setFieldValue: (field: string, value: any, shouldValidate?: boolean) => Promise<void | FormikErrors<ImportedFileModel>>) => {
    setFieldValue(filePropertyName, event.currentTarget.files![0]);
  }

  return (
    <div className="modal-overlay">
      <div className="modal-content">
        <Formik
          initialValues={new ImportedFileModel()}
          validationSchema={importFileSchema}
          onSubmit={uploadFile}>
          {({ setFieldValue, isValid, isSubmitting }) => (
            <Form>
              {errorMessages.length !== 0 && (
                errorMessages.map((errorMessage, index) => (
                  <div key={index} className="form-group error-message">{errorMessage}</div>
                ))
              )}
              <div className="form-group">
                <label htmlFor={filePropertyName}>Import recipes</label>
                <input
                  id={filePropertyName}
                  type="file"
                  accept={FILE_EXTENSIONS.JSON}
                  onChange={(event: React.ChangeEvent<HTMLInputElement>) => onChangeFile(event, setFieldValue)}
                />
                <ErrorMessage name="file" render={message =><div className="error-message">{message}</div>} />
              </div>
              <div className="form-group">
                <input type="submit" className="submit-button" value="Upload" disabled={!isValid || isSubmitting} />
                <input type="button" onClick={onClose} className="close-button" value="Close" />
              </div>
            </Form>
          )}
        </Formik>
      </div>
    </div>
  );
}

export default ImportRecipesModalComponent;