import { useContext } from "react";

import { AuthContext } from "../context/AuthContext";

import type { AuthContextValue } from "../types/auth";


export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext);

  if (context === null) {
    throw new Error(
      "useAuth deve ser usado dentro de um AuthProvider"
    );
  }

  return context;
}
