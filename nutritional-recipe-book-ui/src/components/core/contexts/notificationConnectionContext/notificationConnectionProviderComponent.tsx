import React, { useCallback, useEffect, useState } from "react";
import { HubConnection, HubConnectionBuilder } from "@microsoft/signalr";
import NotificationConnectionProviderPropsModel from "./models/notificationConnectionProviderPropsModel";
import { NOTIFICATION_HUB_URL } from "../../constants/apiEndpointURLs";
import { RECIEVE_NOTIFICATION_EVENT } from "../../constants/hubEvents";
import { useAuth } from "../authContext/AuthProviderComponent";

const NotificationConnectionContext = React.createContext<HubConnection | null>(null);

function NotificationConnectionProviderComponent({ children, notifyUser }: NotificationConnectionProviderPropsModel) {
  const {user} = useAuth();
  const [connection, setConnection] = useState<HubConnection | null>(null);

  const createConnection = useCallback(() => {
    const notificationHubConnection = new HubConnectionBuilder()
    .withUrl(NOTIFICATION_HUB_URL, {accessTokenFactory: () => user!.access_token})
    .withAutomaticReconnect()
    .build();
  
    notificationHubConnection.on(RECIEVE_NOTIFICATION_EVENT, (message: string) => {
      notifyUser(message);
    });
  
    notificationHubConnection.start().catch((error) => console.log(error));
  
    return notificationHubConnection;
  }, [user, notifyUser]);

  useEffect(() => {
    if (!user) {
      return;
    }

    const notificationHubConnection = createConnection();
    setConnection(notificationHubConnection);

    return () => {
      notificationHubConnection.stop();
      setConnection(null);
    }
  }, [user, createConnection]);

  return (
    <NotificationConnectionContext.Provider value={connection}>
      {children}
    </NotificationConnectionContext.Provider>
  );
}

export { NotificationConnectionContext, NotificationConnectionProviderComponent };