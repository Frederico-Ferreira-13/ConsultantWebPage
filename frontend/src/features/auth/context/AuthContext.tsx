import { createContext, useState } from "react";
import type { ReactNode } from "react";

import { API_BASE_URL } from "../../../config/api";

import type {
  AuthContextValue,
  AuthUser,
  LoginResponse,
} from "../types/auth";

// ==========================================
// TIPOS
// ==========================================

interface AuthProviderProps {
  children: ReactNode;
}

// ==========================================
// CONTEXTO DE AUTENTICAÇÃO
// ==========================================

export const AuthContext = createContext<
  AuthContextValue | null
>(null);

// ==========================================
// RECUPERAR UTILIZADOR
// ==========================================

function getStoredUser(): AuthUser | null {
  const saved = localStorage.getItem("user");

  if (!saved) return null;

  try {
    const parsed: unknown = JSON.parse(saved);

    if (
      typeof parsed !== "object" ||
      parsed === null ||
      Array.isArray(parsed)
    ) {
      return null;
    }

    return parsed as AuthUser;
  } catch {
    return null;
  }
}

// ==========================================
// AUTH PROVIDER
// ==========================================

export function AuthProvider({
  children,
}: AuthProviderProps) {
  const [token, setToken] = useState<string | null>(
    () => localStorage.getItem("token")
  );

  const [user, setUser] = useState<AuthUser | null>(
    getStoredUser
  );

  const [loading, setLoading] =
    useState<boolean>(false);

  // ========================================
  // LOGIN
  // ========================================

  const login = async (
    identifier: string,
    password: string
  ): Promise<AuthUser> => {
    setLoading(true);

    try {
      const response = await fetch(
        `${API_BASE_URL}/auth/login`,
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
          },
          body: JSON.stringify({
            identifier,
            password,
          }),
        }
      );

      if (!response.ok) {
        const message = await response.text();

        throw new Error(
          message || "Credenciais inválidas."
        );
      }

      const data: LoginResponse = await response.json();

      if (!data.token || !data.user) {
        throw new Error(
          "Resposta de autenticação inválida."
        );
      }

      localStorage.setItem("token", data.token);
      localStorage.setItem(
        "user",
        JSON.stringify(data.user)
      );

      setToken(data.token);
      setUser(data.user);

      return data.user;
    } finally {
      setLoading(false);
    }
  };

  // ========================================
  // LOGOUT
  // ========================================

  const logout = (): void => {
    localStorage.removeItem("token");
    localStorage.removeItem("user");

    setToken(null);
    setUser(null);
  };

  // ========================================
  // PROVIDER
  // ========================================

  const value: AuthContextValue = {
    user,
    token,
    loading,
    login,
    logout,
  };

  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
}