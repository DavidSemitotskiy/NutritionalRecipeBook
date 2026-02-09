import React, { useState } from "react";
import UserProviderPropsModel from "./models/userProviderPropsModel";
import { TokenModel, UserContextTypeModel, UserInfoModel } from "../../models/userContextTypeModel";

const UserContext = React.createContext<UserContextTypeModel>({
  token: null,
  changeToken: () => {},
  userInfo: null,
  changeUserInfo: () => {}
});

const UserProviderComponent = ({ children }: UserProviderPropsModel) => {
  const [token, setToken] = useState<TokenModel | null>(null);
  const [userInfo, setUserInfo] = useState<UserInfoModel | null>(null);

  const changeToken = (token: TokenModel | null) => {
    setToken(token);
  };

  const changeUserInfo = (userInfo: UserInfoModel | null) => {
    setUserInfo(userInfo);
  };

  const providedValue: UserContextTypeModel = {
    token,
    changeToken,
    userInfo,
    changeUserInfo
  };

  return (
    <UserContext.Provider value={providedValue}>
      {children}
    </UserContext.Provider>
  );
};

export { UserContext, UserProviderComponent };