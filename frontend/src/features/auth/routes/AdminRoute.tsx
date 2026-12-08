import { Navigate, Outlet } from 'react-router-dom';

import { useAuth } from "../features/auth/hooks/useAuth";
import { ROLES } from "../config/roles";

export function AdminRoute() {
    const { user } = useAuth();
    
    if (!user) {
        return <Navigate to="/login" replace />;
    }

    if (user.usersRoleId !== 8) {
        return <Navigate to="/" replace />;
    }
    
    return <Outlet />;
}