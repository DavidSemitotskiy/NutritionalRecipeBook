import { useContext, useEffect, useState } from "react";
import { UserContext } from "../core/contexts/userContext/userProviderComponent";
import getShoppingList from "./services/shoppingListService";
import { UserShoppingListModel } from "./models/userShoppingListModel";
import STATUS_CODES from "../core/constants/statusCodes";
import { DEFAULT_ERROR_MESSAGE } from "../core/constants/messages";
import SpinnerComponent from "../core/ui/spinner/spinnerComponent";
import ShoppingListIngredientsComponent from "./shoppingListIngredients/shoppingListIngredientsComponent";
import { PDFDownloadLink } from "@react-pdf/renderer";
import ShoppingListPdfComponent from "./shoppingListPdf/shoppingListPdfComponent";

function ShoppingListComponent() {
  const {token} = useContext(UserContext);
  const [isLoading, setIsLoading] = useState(false);
  const [shoppingList, setShoppingList] = useState<UserShoppingListModel | null>(null);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);

  useEffect(() => {
    setIsLoading(true);

    getShoppingList(token)
      .then(async (response) => {
        if (response.status === STATUS_CODES.NO_CONTENT) {
          return;
        }

        const result = await response.json();
        setShoppingList(result);
      })
      .catch(error => setErrorMessage(DEFAULT_ERROR_MESSAGE))
      .finally(() => setIsLoading(false));
  }, [token]);

  if (isLoading) {
    return <SpinnerComponent />;
  }

  if (errorMessage) {
    return <div>{errorMessage}</div>;
  }

  if (!shoppingList) {
    return <div>The shopping list is currently empty.</div>
  }

  const formatTime = (time: number) => {
    return String(time).padStart(2, '0');
  };

  const generateFileName = () => {
    const fileName = "shoppingList";

    const date = new Date();
    const year = date.getFullYear();
    const month = formatTime(date.getMonth() + 1);
    const day = formatTime(date.getDate());
    const hours = formatTime(date.getHours());
    const minutes = formatTime(date.getMinutes());
    const seconds = formatTime(date.getSeconds());

    return `${fileName}_${year}-${month}-${day}-${hours}-${minutes}-${seconds}.pdf`;
  };

  return (
    <div>
      <PDFDownloadLink
        document={<ShoppingListPdfComponent shoppingList={shoppingList} />}
        fileName={generateFileName()}>
          <button className="export-button">Export</button>
      </PDFDownloadLink>
      <ShoppingListIngredientsComponent shoppingListIngredients={shoppingList!.shoppingListIngredients} />
    </div>
  );
}

export default ShoppingListComponent;