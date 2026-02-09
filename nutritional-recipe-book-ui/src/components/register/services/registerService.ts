import { REGISTER_URL } from "../../core/constants/apiEndpointURLs";
import { sendPost } from "../../core/services/apiRequestsService";
import UserRegistrationModel from "../models/userRegistrationModel";

function registerUser(userRegistration: UserRegistrationModel) {
  const responsePromise = sendPost(REGISTER_URL, userRegistration);

  return responsePromise;
}

export default registerUser;