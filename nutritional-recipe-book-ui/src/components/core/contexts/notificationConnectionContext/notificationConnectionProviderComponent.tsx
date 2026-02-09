import React, { useCallback, useContext, useEffect, useState } from "react";
import { HubConnection, HubConnectionBuilder } from "@microsoft/signalr";
import { UserContext } from "../userContext/userProviderComponent";
import NotificationConnectionProviderPropsModel from "./models/notificationConnectionProviderPropsModel";
import { NOTIFICATION_HUB_URL } from "../../constants/apiEndpointURLs";
import { RECIEVE_NOTIFICATION_EVENT } from "../../constants/hubEvents";

const NotificationConnectionContext = React.createContext<HubConnection | null>(null);

function NotificationConnectionProviderComponent({ children, notifyUser }: NotificationConnectionProviderPropsModel) {
  const { token } = useContext(UserContext);
  const [connection, setConnection] = useState<HubConnection | null>(null);

  const createConnection = useCallback(() => {
    const notificationHubConnection = new HubConnectionBuilder()
    .withUrl(NOTIFICATION_HUB_URL, {accessTokenFactory: () => token!.accessToken})
    .withAutomaticReconnect()
    .build();
  
    notificationHubConnection.on(RECIEVE_NOTIFICATION_EVENT, (message: string) => {
      notifyUser(message);
    });
  
    notificationHubConnection.start().catch((error) => console.log(error));
  
    return notificationHubConnection;
  }, [token, notifyUser]);

  useEffect(() => {
    if (!token) {
      return;
    }

    const notificationHubConnection = createConnection();
    setConnection(notificationHubConnection);

    return () => {
      notificationHubConnection.stop();
      setConnection(null);
    }
  }, [token, createConnection]);

  return (
    <NotificationConnectionContext.Provider value={connection}>
      {children}
    </NotificationConnectionContext.Provider>
  );
}

export { NotificationConnectionContext, NotificationConnectionProviderComponent };