import { User } from "oidc-client-ts";

function hasPermission(user: User | null, ownerId: string) {
  if (!user) {
    return false;
  }

  return user.profile.sub.toLowerCase() === ownerId.toLowerCase();
}

export default hasPermission;