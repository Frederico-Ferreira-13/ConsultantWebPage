import { API_BASE_URL as API_BASE } from "../../../config/api";

import type {
  Lead,
  LeadStatus,
  UpdateLeadStatusRequest,
  AssignLeadRequest,
} from "../types/lead";

import { parseLeads } from "../utils/leadGuard";

/**
 * Devolve uma mensagem adequada
 * ao estado HTTP da resposta.
 */
function getErrorMessage(
  response: Response,
  fallback: string
): string {
  if (response.status === 401) {
    return "A sessão expirou. Inicia sessão novamente.";
  }

  if (response.status === 403) {
    return "Não tens permissão para executar esta operação.";
  }

  if (response.status === 404) {
    return "O recurso solicitado não foi encontrado.";
  }

  return fallback;
}

/**
 * Consulta todas as leads.
 *
 * O Backend reserva esta operação
 * ao proprietário principal do website.
 */
export async function getAllLeads(
  token: string,
  signal?: AbortSignal
): Promise<Lead[]> {
  const response = await fetch(
    `${API_BASE}/Leads/all`,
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
    throw new Error(
      getErrorMessage(
        response,
        "Não foi possível carregar todas as leads."
      )
    );
  }

  const data: unknown = await response.json();

  return parseLeads(data);
}

/**
 * Consulta as leads de um consultor.
 *
 * O Backend verifica se o utilizador
 * autenticado tem acesso ao consultor.
 */
export async function getConsultantLeads(
  consultantId: number,
  token: string,
  signal?: AbortSignal
): Promise<Lead[]> {
  const response = await fetch(
    `${API_BASE}/Leads/consultant/${consultantId}`,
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
    throw new Error(
      getErrorMessage(
        response,
        "Não foi possível carregar as leads."
      )
    );
  }

  const data: unknown = await response.json();

  return parseLeads(data);
}

/**
 * Atualiza o estado de uma lead.
 */
export async function updateLeadStatus(
  leadId: number,
  newStatus: LeadStatus,
  token: string
): Promise<void> {
  const request: UpdateLeadStatusRequest = {
    newStatus,
  };

  const response = await fetch(
    `${API_BASE}/Leads/${leadId}/status`,
    {
      method: "PATCH",
      headers: {
        "Content-Type": "application/json",
        Authorization: `Bearer ${token}`,
      },
      body: JSON.stringify(request),
    }
  );

  if (!response.ok) {
    throw new Error(
      getErrorMessage(
        response,
        "Não foi possível atualizar o estado da lead."
      )
    );
  }
}

/**
 * Atribui uma lead a um consultor.
 *
 * A autorização é sempre validada
 * pelo Backend.
 */
export async function assignLead(
  leadId: number,
  consultantId: number,
  token: string
): Promise<void> {
  const request: AssignLeadRequest = {
    consultantId,
  };

  const response = await fetch(
    `${API_BASE}/Leads/${leadId}/assign`,
    {
      method: "PATCH",
      headers: {
        "Content-Type": "application/json",
        Authorization: `Bearer ${token}`,
      },
      body: JSON.stringify(request),
    }
  );

  if (!response.ok) {
    throw new Error(
      getErrorMessage(
        response,
        "Não foi possível atribuir a lead."
      )
    );
  }
}