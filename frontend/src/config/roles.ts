
export const ROLES = {
  ADMIN: "ADMINISTRADOR",
  CONSULTANT: "CONSULTOR",
  CLIENT: "CLIENTE",
} as const;

export const ROLE_IDS = {
  ADMIN: 8,
  CONSULTANT: 9,
  CLIENT: 10,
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
