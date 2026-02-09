import { UserManager, WebStorageStateStore } from "oidc-client-ts";
import { BASE_IDENTITY_SERVER_URL } from "../../constants/apiEndpointURLs";

const oidcConfig = {
  authority: BASE_IDENTITY_SERVER_URL,
  client_id: "recipebookui",
  redirect_uri: "http://localhost:3000/signin-oidc",
  post_logout_redirect_uri: "http://localhost:3000/signout-oidc",
  silent_redirect_uri: "http://localhost:3000/signin-oidc",
  scope: "openid profile email recipebookapi",
  response_type: "code",
  code_verifier: true,
  automaticSilentRenew: true,
  loadUserInfo: true,
  stateStore: new WebStorageStateStore({ store: window.sessionStorage })
};

const userManager = new UserManager(oidcConfig);

userManager.events.addAccessTokenExpiring(() => {
  userManager.signinSilent();
});

export default userManager;