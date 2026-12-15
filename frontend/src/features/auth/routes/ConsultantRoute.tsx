import { Navigate, Outlet } from "react-router-dom";

import { useAuth } from "../hooks/useAuth";
import { ROLE_IDS } from "../../../config/roles";

/**
 * Protege as páginas reservadas aos consultores.
 *
 * O utilizador precisa de estar autenticado
 * e possuir o perfil CONSULTANT.
 */
export function ConsultantRoute() {
  const { user } = useAuth();

  if (!user) {
    return <Navigate to="/login" replace />;
  }

  if (user.usersRoleId !== ROLE_IDS.CONSULTANT) {
    return <Navigate to="/" replace />;
  }

  return <Outlet />;
}
