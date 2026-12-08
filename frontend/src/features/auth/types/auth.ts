export interface AuthUser {
    userId: number;
    name: string;
    userName: string;
    email: string;

    usersRoleId: number;

    role?: string;
}

export interface LoginResponse {
    token: string;
    expiration?: string;
    user: AuthUser;
}

export interface AuthContextValue {
    user: AuthUser | null;
    token: string | null;
    loading: boolean;

    login: (
        identifier: string,
        password: string
    ) => Promise<AuthUser>;

    logout: () => void;
}