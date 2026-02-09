import React, { useContext, useEffect, useState } from "react";
import AuthProviderPropsModel from "./models/AuthProviderPropsModel";
import { User } from "oidc-client-ts";
import userManager from "../../oidc/constants/oidcConfig";
import AuthContextPropsModel from "./models/AuthContextPropsModel";

const AuthContext = React.createContext<AuthContextPropsModel | undefined>(undefined);

function AuthProviderComponent({ children }: AuthProviderPropsModel) {
  const [user, setUser] = useState<User | null>(null);

  useEffect(() => {
    const loadUser = async () => {
      const currentUser = await userManager.getUser();
      setUser(currentUser);
    };

    loadUser();

    const onUserLoaded = (loadedUser: User) => setUser(loadedUser);
    const onUserUnloaded = () => setUser(null);

    userManager.events.addUserLoaded(onUserLoaded);
    userManager.events.addUserUnloaded(onUserUnloaded);

    return () => {
        userManager.events.removeUserLoaded(onUserLoaded);
        userManager.events.removeUserUnloaded(onUserUnloaded);
    }
  }, []);

  const login = async () => {
      await userManager.signinRedirect();
  };

  const logout = async () => {
    await userManager.clearStaleState();
    await userManager.signoutRedirect();
  };

  return (
    <AuthContext.Provider value={{user, login, logout}}>
      {children}
    </AuthContext.Provider>
  );
}

function useAuth() {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }

  return context;
}

export { AuthProviderComponent, useAuth };