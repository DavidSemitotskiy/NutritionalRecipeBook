import { ReactNode } from "react";

export default interface NotificationConnectionProviderPropsModel {
  children: ReactNode;
  notifyUser: (message: string) => void;
}