import { SHOPPING_LIST_URL } from "../../core/constants/apiEndpointURLs";
import { sendGet } from "../../core/services/apiRequestsService";

function getShoppingList(accessToken: string) {
  const responsePromise = sendGet(SHOPPING_LIST_URL, accessToken);

  return responsePromise;
}

export default getShoppingList;