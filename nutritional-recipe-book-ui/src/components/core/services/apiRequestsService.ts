import CONTENT_TYPES from "../constants/contentTypes";
import HTTP_METHODS from "../constants/httpMethods";
import { TokenModel } from "../models/userContextTypeModel";

function sendPost(url: string, body: any, token?: TokenModel | null) {
  const responsePromise = fetch(url, {
    method: HTTP_METHODS.POST,
    headers: getHeaders(token),
    body: JSON.stringify(body)
  });
  
  return responsePromise;
}

function sendFile(url: string, formData: FormData, token?: TokenModel | null, method: string = HTTP_METHODS.POST) {
  const responsePromise = fetch(url, {
    method: method,
    headers: getHeaders(token, false),
    body: formData
  });

  return responsePromise;
}

function sendGet(url: string, token?: TokenModel | null) {
  const responsePromise = fetch(url, {
    method: HTTP_METHODS.GET,
    headers: getHeaders(token, false)
  });

  return responsePromise;
}

function sendDelete(url: string, token: TokenModel | null) {
  const responsePromise = fetch(url, {
    method: HTTP_METHODS.DELETE,
    headers: getHeaders(token)
  });

  return responsePromise;
}

function sendPut(url: string, body: any, token: TokenModel | null) {
  const responsePromise = fetch(url, {
    method: HTTP_METHODS.PUT,
    headers: getHeaders(token),
    body: JSON.stringify(body)
  });

  return responsePromise;
}

function getHeaders(token: TokenModel | null | undefined, isContentTypeRequired: boolean = true) {
  const headers: { [key: string]: string } = {};

  if (isContentTypeRequired) {
    headers["Content-Type"] = CONTENT_TYPES.JSON;
  }

  if (token) {
    headers["Authorization"] = `Bearer ${token.accessToken}`;
  }

  return headers;
}

export { sendPost, sendGet, sendDelete, sendPut, sendFile };