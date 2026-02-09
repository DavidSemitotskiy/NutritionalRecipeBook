export interface UserContextTypeModel {
  token: TokenModel | null;
  changeToken: (token: TokenModel | null) => void;
  userInfo: UserInfoModel | null;
  changeUserInfo: (userInfo: UserInfoModel | null) => void;
}

export interface TokenModel {
  tokenType: string;
  accessToken: string;
  expiresIn: number;
  refreshToken: string;
}

export interface UserInfoModel {
  id: number;
  userName: string;
  email: string;
  firstName: string;
  lastName: string;
}