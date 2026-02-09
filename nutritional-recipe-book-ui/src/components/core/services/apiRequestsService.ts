import { TokenModel } from "../models/userContextTypeModel";

function sendPost(url: string, body: any, token?: TokenModel | null) {
  const responsePromise = fetch(url, {
    method: "POST",
    headers: getHeaders(token),
    body: JSON.stringify(body)
  });
  
  return responsePromise;
}

function sendFile(url: string, formData: FormData, token?: TokenModel | null) {
  const responsePromise = fetch(url, {
    method: "POST",
    headers: getHeaders(token, false),
    body: formData
  });

  return responsePromise;
}

function sendGet(url: string, token?: TokenModel | null) {
  const responsePromise = fetch(url, {
    method: "GET",
    headers: getHeaders(token, false)
  });

  return responsePromise;
}

function sendDelete(url: string, token: TokenModel | null) {
  const responsePromise = fetch(url, {
    method: "DELETE",
    headers: getHeaders(token)
  });

  return responsePromise;
}

function sendPut(url: string, body: any, token: TokenModel | null) {
  const responsePromise = fetch(url, {
    method: "PUT",
    headers: getHeaders(token),
    body: JSON.stringify(body)
  });

  return responsePromise;
}

function getHeaders(token: TokenModel | null | undefined, isContentTypeRequired: boolean = true) {
  const headers: { [key: string]: string } = {};

  if (isContentTypeRequired) {
    headers["Content-Type"] = "application/json"
  }

  if (token) {
    headers["Authorization"] = `Bearer ${token.accessToken}`;
  }

  return headers;
}

export { sendPost, sendGet, sendDelete, sendPut, sendFile };