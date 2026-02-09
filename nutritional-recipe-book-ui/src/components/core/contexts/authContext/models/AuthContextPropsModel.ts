import { User } from "oidc-client-ts";

export default interface AuthContextPropsModel {
  user: User | null,
  login: () => Promise<void>;
  logout: () => Promise<void>;
}