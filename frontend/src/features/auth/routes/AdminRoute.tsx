
import { Navigate, Outlet } from "react-router-dom";

import { useAuth } from "../hooks/useAuth";
import { ROLE_IDS } from "../../../config/roles";

export function AdminRoute() {
  const { user } = useAuth();

  if (!user) {
    return <Navigate to="/login" replace />;
  }

  if (user.usersRoleId !== ROLE_IDS.ADMIN) {
    return <Navigate to="/" replace />;
  }

  return <Outlet />;
}
