import CONTENT_TYPES from "../constants/contentTypes";
import HTTP_METHODS from "../constants/httpMethods";

function sendPost(url: string, body: any, accessToken?: string) {
  const responsePromise = fetch(url, {
    method: HTTP_METHODS.POST,
    headers: getHeaders(accessToken),
    body: JSON.stringify(body)
  });
  
  return responsePromise;
}

function sendFile(url: string, formData: FormData, accessToken?: string, method: string = HTTP_METHODS.POST) {
  const responsePromise = fetch(url, {
    method: method,
    headers: getHeaders(accessToken, false),
    body: formData
  });

  return responsePromise;
}

function sendGet(url: string, accessToken?: string) {
  const responsePromise = fetch(url, {
    method: HTTP_METHODS.GET,
    headers: getHeaders(accessToken, false)
  });

  return responsePromise;
}

function sendDelete(url: string, accessToken: string) {
  const responsePromise = fetch(url, {
    method: HTTP_METHODS.DELETE,
    headers: getHeaders(accessToken)
  });

  return responsePromise;
}

function sendPut(url: string, body: any, accessToken: string) {
  const responsePromise = fetch(url, {
    method: HTTP_METHODS.PUT,
    headers: getHeaders(accessToken),
    body: JSON.stringify(body)
  });

  return responsePromise;
}

function getHeaders(accessToken: string | undefined, isContentTypeRequired: boolean = true) {
  const headers: { [key: string]: string } = {};

  if (isContentTypeRequired) {
    headers["Content-Type"] = CONTENT_TYPES.JSON;
  }

  if (accessToken) {
    headers["Authorization"] = `Bearer ${accessToken}`;
  }

  return headers;
}

export { sendPost, sendGet, sendDelete, sendPut, sendFile };