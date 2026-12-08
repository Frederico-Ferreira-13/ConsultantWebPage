import { Navigate, Outlet } from "react-router";
import { useAuth } from "../features/auth/hooks/useAuth";

export function ClientRoute () {
    const { user } = useAuth();

    if (!user) {
        return <Navigate to="/login" replace />;
    }

    if (user.usersRoleId === 0) {
        return <Navigate to="/admin" replace />;
    }

    if (user.usersRoleId !== 10) {
        return <Navigate to="/" replace />;
    } 
    
    return <Outlet />;
}