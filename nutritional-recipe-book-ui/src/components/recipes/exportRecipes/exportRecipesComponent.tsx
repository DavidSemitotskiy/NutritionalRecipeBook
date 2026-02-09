import toast from "react-hot-toast";
import exportRecipes from "./services/exportRecipesService";
import ExportRecipesPropsModel from "./models/exportRecipesPropsModel";
import { DEFAULT_ERROR_MESSAGE, SELECT_RECIPES_TO_EXPORT_MESSAGE } from "../../core/constants/messages";

function ExportRecipesComponent({ ids, onExportCompleted }: ExportRecipesPropsModel) {
  const exportedFileName = "recipes.json";

  const downloadFile = () => {
    if (ids.length === 0) {
      toast.error(SELECT_RECIPES_TO_EXPORT_MESSAGE);

      return;
    }

    exportRecipes(ids)
      .then(async (response) => {
        return await response.blob()
      })
      .then(blob => {
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement("a");
        link.href = url;
        link.setAttribute(
          "download",
          exportedFileName
        );

        document.body.appendChild(link);
        link.click();

        document.body.removeChild(link);
        window.URL.revokeObjectURL(url);
      })
      .then(() => onExportCompleted())
      .catch(error => toast.error(DEFAULT_ERROR_MESSAGE));
  };

  return (
    <button onClick={downloadFile} className="export-button">Export</button>
  );
}

export default ExportRecipesComponent;