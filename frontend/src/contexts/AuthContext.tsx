import { createContext, useContext, useState } from "react";
import type { ReactNode } from "react";
import {
  useLoginMutation,
  useRegisterMutation,
} from "../graphql/generated/graphql";

interface User {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
}

interface AuthContextType {
  user: User | null;
  token: string | null;
  login: (email: string, password: string) => Promise<void>;
  register: (
    email: string,
    password: string,
    firstName: string,
    lastName: string,
  ) => Promise<void>;
  logout: () => void;
  isAuthenticated: boolean;
  isAdmin: boolean;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
  // Initialize state from localStorage
  const [user, setUser] = useState<User | null>(() => {
    const storedUser = localStorage.getItem("user");
    return storedUser ? JSON.parse(storedUser) : null;
  });
  const [token, setToken] = useState<string | null>(() => {
    return localStorage.getItem("token");
  });

  const [loginMutation] = useLoginMutation();
  const [registerMutation] = useRegisterMutation();

  const login = async (email: string, password: string) => {
    const { data } = await loginMutation({
      variables: {
        input: { email, password },
      },
    });

    if (!data?.login) throw new Error("Login failed");
    const { token, user } = data.login;

    setToken(token);
    const mappedUser: User = {
      id: user.id,
      email: user.email.value,
      firstName: user.firstName,
      lastName: user.lastName,
      role: user.role,
    };
    setUser(mappedUser);
    localStorage.setItem("token", token);
    localStorage.setItem("user", JSON.stringify(mappedUser));
  };

  const register = async (
    email: string,
    password: string,
    firstName: string,
    lastName: string,
  ) => {
    const { data } = await registerMutation({
      variables: {
        input: { email, password, firstName, lastName },
      },
    });

    if (!data?.register) throw new Error("Registration failed");
    const { token, user } = data.register;

    setToken(token);
    const mappedUser: User = {
      id: user.id,
      email: user.email.value,
      firstName: user.firstName,
      lastName: user.lastName,
      role: user.role,
    };
    setUser(mappedUser);
    localStorage.setItem("token", token);
    localStorage.setItem("user", JSON.stringify(mappedUser));
  };

  const logout = () => {
    setToken(null);
    setUser(null);
    localStorage.removeItem("token");
    localStorage.removeItem("user");
  };

  const value = {
    user,
    token,
    login,
    register,
    logout,
    isAuthenticated: !!token && !!user,
    isAdmin: user?.role === "Admin",
  };

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

// eslint-disable-next-line react-refresh/only-export-components
export function useAuth() {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error("useAuth must be used within an AuthProvider");
  }
  return context;
}
