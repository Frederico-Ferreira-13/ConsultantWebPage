import { API_BASE_URL } from "../../../config/api";

import type {
  Notification,
  UnreadNotificationCount,
} from "../types/notification";

/**
 * Cria os headers necessários
 * para autenticar os pedidos.
 */
function getHeaders(token: string): HeadersInit {
  return {
    Authorization: `Bearer ${token}`,
    "Content-Type": "application/json",
  };
}

/**
 * Converte respostas de erro HTTP
 * numa mensagem utilizável pelo React.
 */
async function ensureSuccess(
  response: Response
): Promise<void> {
  if (response.ok) {
    return;
  }

  if (response.status === 401) {
    throw new Error(
      "A sessão expirou ou não está autorizada."
    );
  }

  if (response.status === 403) {
    throw new Error(
      "Não tem permissão para esta operação."
    );
  }

  throw new Error(
    `Não foi possível concluir a operação (${response.status}).`
  );
}

/**
 * Consulta as notificações
 * do utilizador autenticado.
 */
export async function getMyNotifications(
  token: string,
  signal?: AbortSignal
): Promise<Notification[]> {
  const response = await fetch(
    `${API_BASE_URL}/notifications`,
    {
      method: "GET",
      headers: getHeaders(token),
      signal,
    }
  );

  await ensureSuccess(response);

  const data: Notification[] = await response.json();

  return data;
}

/**
 * Obtém a quantidade de notificações
 * que ainda não foram lidas.
 */
export async function getUnreadNotificationCount(
  token: string,
  signal?: AbortSignal
): Promise<number> {
  const response = await fetch(
    `${API_BASE_URL}/notifications/unread-count`,
    {
      method: "GET",
      headers: getHeaders(token),
      signal,
    }
  );

  await ensureSuccess(response);

  const data: UnreadNotificationCount =
    await response.json();

  return data.count;
}

/**
 * Marca uma notificação como lida.
 *
 * O Backend verifica que a notificação
 * pertence ao utilizador autenticado.
 */
export async function markNotificationAsRead(
  token: string,
  notificationId: number
): Promise<void> {
  const response = await fetch(
    `${API_BASE_URL}/notifications/${notificationId}/read`,
    {
      method: "PATCH",
      headers: getHeaders(token),
    }
  );

  await ensureSuccess(response);
}