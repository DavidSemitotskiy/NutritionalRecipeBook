import { sendGet, sendPost } from "../../core/services/apiRequestsService";
import { GET_USER_INFO_URL, LOGIN_URL } from '../../core/constants/apiEndpointURLs';
import { TokenModel } from '../../core/models/userContextTypeModel';
import UserLoginModel from "../models/userLoginModel";

function loginUser(userLogin: UserLoginModel) {
  const responsePromise = sendPost(LOGIN_URL, userLogin);

  return responsePromise;
}

function getUserInfo(token: TokenModel | null) {
  const responsePromise = sendGet(GET_USER_INFO_URL, token);

  return responsePromise;
}

export {loginUser, getUserInfo};