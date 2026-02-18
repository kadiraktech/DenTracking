import { createContext, useContext, useEffect, useState } from "react";
import { api } from "../api";
import { setTokenProvider } from "../api/client";

type User = {
  userId: number;
  email: string;
  fullName: string;
};

type AuthContextValue = {
  token: string | null;
  user: User | null;
  isAuthenticated: boolean;
  login: (email: string, password: string) => Promise<string | null>;
  register: (payload: { email: string; password: string; fullName: string; birthDate: string }) => Promise<string | null>;
  logout: () => void;
};

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

export const AuthProvider = ({ children }: { children: React.ReactNode }) => {
  const [token, setToken] = useState<string | null>(null);
  const [user, setUser] = useState<User | null>(null);

  useEffect(() => {
    setTokenProvider(() => token);
  }, [token]);

  const login = async (email: string, password: string) => {
    const response = await api.login({ email, password });
    if (!response.success || !response.accessToken || !response.userId || !response.email || !response.fullName) {
      return response.message;
    }

    setToken(response.accessToken);
    setUser({ userId: response.userId, email: response.email, fullName: response.fullName });
    return null;
  };

  const register = async (payload: { email: string; password: string; fullName: string; birthDate: string }) => {
    const response = await api.register(payload);
    return response.success ? null : response.message;
  };

  const logout = () => {
    setToken(null);
    setUser(null);
  };

  return (
    <AuthContext.Provider value={{ token, user, isAuthenticated: !!token, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth must be used inside AuthProvider");
  }

  return context;
};
