import { SHOPPING_LIST_URL } from "../../core/constants/apiEndpointURLs";
import { TokenModel } from "../../core/models/userContextTypeModel";
import { sendGet } from "../../core/services/apiRequestsService";

function getShoppingList(token: TokenModel | null) {
  const responsePromise = sendGet(SHOPPING_LIST_URL, token);

  return responsePromise;
}

export default getShoppingList;