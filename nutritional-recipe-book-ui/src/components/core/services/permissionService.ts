import { UserInfoModel } from "../models/userContextTypeModel";

function hasPermission(userInfo: UserInfoModel | null, ownerId: number) {
  if (!userInfo) {
    return false;
  }

  return userInfo.id === ownerId;
}

export default hasPermission;