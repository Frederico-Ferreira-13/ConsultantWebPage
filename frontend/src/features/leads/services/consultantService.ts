import { API_BASE_URL as API_BASE }
  from "../../../config/api";

import type {
  LeadAssignmentConsultant,
} from "../components/LeadAssignment";

/**
 * Consulta os utilizadores disponíveis
 * para receber leads.
 *
 * O Backend confirma se o utilizador
 * autenticado é o proprietário do website.
 */
export async function getAssignableConsultants(
  token: string,
  signal?: AbortSignal
): Promise<LeadAssignmentConsultant[]> {
  const response = await fetch(
    `${API_BASE}/Users/assignable-consultants`,
    {
      method: "GET",
      headers: {
        Authorization: `Bearer ${token}`,
        Accept: "application/json",
      },
      signal,
    }
  );

  if (!response.ok) {
    if (response.status === 401) {
      throw new Error(
        "A sessão expirou. Inicia sessão novamente."
      );
    }

    if (response.status === 403) {
      throw new Error(
        "Não tens permissão para consultar os consultores."
      );
    }

    throw new Error(
      "Não foi possível carregar os consultores."
    );
  }

  const data: unknown = await response.json();

  if (!Array.isArray(data)) {
    throw new Error(
      "A API devolveu uma lista de consultores inválida."
    );
  }

  const consultants: LeadAssignmentConsultant[] = [];

  for (const item of data) {
    if (
      typeof item !== "object" ||
      item === null ||
      !("userId" in item) ||
      !("fullName" in item) ||
      typeof item.userId !== "number" ||
      !Number.isInteger(item.userId) ||
      item.userId <= 0 ||
      typeof item.fullName !== "string"
    ) {
      throw new Error(
        "A API devolveu dados inválidos de consultores."
      );
    }

    consultants.push({
      userId: item.userId,
      fullName: item.fullName,
    });
  }

  return consultants;
}