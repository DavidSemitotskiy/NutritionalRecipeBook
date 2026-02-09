import { Field, FieldProps, getIn } from "formik";
import NestedErrorMessagePropsModel from "./models/nestedErrorMessagePropsModel";

function NestedErrorMessageComponent({ name }: NestedErrorMessagePropsModel) {
  return (
    <Field name={name}>
      {({ form }: FieldProps) => {
        const error = getIn(form.errors, name);
        const touched = getIn(form.touched, name);

        if (!touched || !error) {
          return null;
        }

        return <div className="error-message">{error}</div>;
      }}
    </Field>
  );
}

export default NestedErrorMessageComponent;