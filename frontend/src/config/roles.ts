export const ROLES = {
  ADMIN: "ADMINISTRADOR",
  CONSULTANT: "CONSULTOR",
  CLIENT: "CLIENTE",
} as const;

export type UserRole =
  (typeof ROLES)[keyof typeof ROLES];

export function isUserRole(
  value: unknown
): value is UserRole {
  return (
    typeof value === "string" &&
    Object.values(ROLES).some(
      (role) => role === value
    )
  );
}