import {
  useCallback,
  useEffect,
  useRef,
  useState,
} from "react";

import { useNavigate } from "react-router-dom";

import { useAuth } from "../../auth/hooks/useAuth";

import {
  getMyNotifications,
  getUnreadNotificationCount,
  markNotificationAsRead,
} from "../services/notificationService";

import {
  NotificationType,
} from "../types/notification";

import type {
  Notification,
} from "../types/notification";

// ==========================================
// CONSTANTES
// ==========================================

const REFRESH_INTERVAL = 30000;

// ==========================================
// FUNÇÕES AUXILIARES
// ==========================================

/**
 * Determina a página relacionada
 * com o tipo de notificação.
 */
function getNotificationRoute(
  type: NotificationType
): string {
  switch (type) {
    case NotificationType.LeadReceived:
      return "/admin/leads";

    case NotificationType.VisitRequested:
      return "/admin/visitas";

    case NotificationType.PropertyEvaluationRequested:
      return "/admin/avaliacoes";

    case NotificationType.DiscProfileSubmitted:
      return "/admin/disc";

    case NotificationType.AssignmentReceived:
      return "/admin";

    default:
      return "/admin";
  }
}

/**
 * Formata a data de criação
 * para português de Portugal.
 *
 * O Backend guarda as datas em UTC.
 */
function formatNotificationDate(
  value: string
): string {
  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return "";
  }

  return date.toLocaleString("pt-PT", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
    hour: "2-digit",
    minute: "2-digit",
  });
}

/**
 * Devolve um símbolo adequado
 * ao tipo de acontecimento.
 */
function getNotificationIcon(
  type: NotificationType
): string {
  switch (type) {
    case NotificationType.LeadReceived:
      return "✉";

    case NotificationType.VisitRequested:
      return "📅";

    case NotificationType.PropertyEvaluationRequested:
      return "⌂";

    case NotificationType.DiscProfileSubmitted:
      return "◈";

    case NotificationType.AssignmentReceived:
      return "↗";

    default:
      return "●";
  }
}

// ==========================================
// COMPONENTE
// ==========================================

export default function NotificationBell() {
  const { token } = useAuth();

  const navigate = useNavigate();

  const containerRef = useRef<HTMLDivElement>(null);

  const requestInProgress = useRef(false);

  const [isOpen, setIsOpen] =
    useState<boolean>(false);

  const [notifications, setNotifications] =
    useState<Notification[]>([]);

  const [unreadCount, setUnreadCount] =
    useState<number>(0);

  const [loading, setLoading] =
    useState<boolean>(false);

  const [error, setError] =
    useState<string | null>(null);

  const [processingId, setProcessingId] =
    useState<number | null>(null);

  // ========================================
  // CONSULTAR NOTIFICAÇÕES
  // ========================================

  const refreshNotifications = useCallback(
    async () => {
      if (!token || requestInProgress.current) {
        return;
      }

      requestInProgress.current = true;

      try {
        const [items, count] = await Promise.all([
          getMyNotifications(token),
          getUnreadNotificationCount(token),
        ]);

        setNotifications(items);
        setUnreadCount(count);
        setError(null);
      } catch (caughtError: unknown) {
        setError(
          caughtError instanceof Error
            ? caughtError.message
            : "Erro ao consultar notificações."
        );
      } finally {
        requestInProgress.current = false;
      }
    },
    [token]
  );

  // ========================================
  // CARREGAMENTO INICIAL E POLLING
  // ========================================

  useEffect(() => {
    if (!token) {
      setNotifications([]);
      setUnreadCount(0);
      setError(null);
      return;
    }

    void refreshNotifications();

    const intervalId = window.setInterval(
      () => {
        void refreshNotifications();
      },
      REFRESH_INTERVAL
    );

    return () => {
      window.clearInterval(intervalId);
    };
  }, [token, refreshNotifications]);

  // ========================================
  // FECHAR AO CLICAR FORA
  // ========================================

  useEffect(() => {
    if (!isOpen) {
      return;
    }

    function handleOutsideClick(
      event: MouseEvent
    ): void {
      if (
        containerRef.current &&
        !containerRef.current.contains(
          event.target as Node
        )
      ) {
        setIsOpen(false);
      }
    }

    function handleEscape(
      event: KeyboardEvent
    ): void {
      if (event.key === "Escape") {
        setIsOpen(false);
      }
    }

    document.addEventListener(
      "mousedown",
      handleOutsideClick
    );

    document.addEventListener(
      "keydown",
      handleEscape
    );

    return () => {
      document.removeEventListener(
        "mousedown",
        handleOutsideClick
      );

      document.removeEventListener(
        "keydown",
        handleEscape
      );
    };
  }, [isOpen]);

  // ========================================
  // ABRIR CAMPainha
  // ========================================

  function handleToggle(): void {
    const nextOpen = !isOpen;

    setIsOpen(nextOpen);

    if (nextOpen) {
      void refreshNotifications();
    }
  }

  // ========================================
  // ABRIR NOTIFICAÇÃO
  // ========================================

  async function handleNotificationClick(
    notification: Notification
  ): Promise<void> {
    if (!token || processingId !== null) {
      return;
    }

    setProcessingId(notification.notificationId);
    setLoading(true);

    try {
      if (!notification.isRead) {
        await markNotificationAsRead(
          token,
          notification.notificationId
        );

        setNotifications((current) =>
          current.map((item) =>
            item.notificationId ===
            notification.notificationId
              ? {
                  ...item,
                  isRead: true,
                  readAtUtc: new Date().toISOString(),
                }
              : item
          )
        );

        setUnreadCount((current) =>
          Math.max(0, current - 1)
        );
      }

      setError(null);
      setIsOpen(false);

      void navigate(
        getNotificationRoute(notification.type)
      );
    } catch (caughtError: unknown) {
      setError(
        caughtError instanceof Error
          ? caughtError.message
          : "Erro ao atualizar a notificação."
      );
    } finally {
      setProcessingId(null);
      setLoading(false);
    }
  }

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div
      ref={containerRef}
      className="relative"
    >
      {/* =====================================
          BOTÃO DA CAMPainha
         ===================================== */}

      <button
        type="button"
        onClick={handleToggle}
        aria-label={
          unreadCount > 0
            ? `Notificações: ${unreadCount} não lidas`
            : "Notificações"
        }
        aria-expanded={isOpen}
        aria-haspopup="dialog"
        title="Notificações"
        className="relative flex h-9 w-9 items-center justify-center rounded-xl text-slate-400 transition-colors hover:bg-white/5 hover:text-white"
      >
        <svg
          className="h-5 w-5"
          fill="none"
          stroke="currentColor"
          viewBox="0 0 24 24"
          aria-hidden="true"
        >
          <path
            strokeLinecap="round"
            strokeLinejoin="round"
            strokeWidth="1.5"
            d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9"
          />
        </svg>

        {unreadCount > 0 && (
          <span
            className="absolute -top-1 -right-1 flex min-h-4 min-w-4 items-center justify-center rounded-full bg-red-500 px-1 text-[10px] font-bold text-white"
          >
            {unreadCount > 99
              ? "99+"
              : unreadCount}
          </span>
        )}
      </button>

      {/* =====================================
          PAINEL DE NOTIFICAÇÕES
         ===================================== */}

      {isOpen && (
        <div
          role="dialog"
          aria-label="Painel de notificações"
          className="absolute top-12 right-0 z-50 w-[min(22rem,calc(100vw-2rem))] overflow-hidden rounded-2xl border border-white/10 bg-primary shadow-2xl"
        >
          {/* CABEÇALHO */}

          <div className="flex items-center justify-between border-b border-white/10 px-4 py-4">
            <div>
              <h2 className="text-sm font-bold text-white">
                Notificações
              </h2>

              <p className="mt-1 text-xs text-slate-400">
                {unreadCount === 0
                  ? "Sem notificações por ler"
                  : `${unreadCount} por ler`}
              </p>
            </div>

            <button
              type="button"
              onClick={() =>
                void refreshNotifications()
              }
              className="rounded-lg px-2 py-1 text-xs text-accent transition-colors hover:bg-white/5"
              aria-label="Atualizar notificações"
            >
              Atualizar
            </button>
          </div>

          {/* ERRO */}

          {error && (
            <p
              role="alert"
              className="border-b border-red-500/20 bg-red-500/10 px-4 py-3 text-xs text-red-300"
            >
              {error}
            </p>
          )}

          {/* LISTA */}

          <div className="max-h-96 overflow-y-auto">
            {notifications.length === 0 ? (
              <div className="px-4 py-10 text-center">
                <p className="text-sm text-slate-300">
                  Não existem notificações.
                </p>

                <p className="mt-2 text-xs text-slate-500">
                  Os novos acontecimentos
                  serão apresentados aqui.
                </p>
              </div>
            ) : (
              <ul className="divide-y divide-white/5">
                {notifications.map((notification) => (
                  <li
                    key={notification.notificationId}
                  >
                    <button
                      type="button"
                      disabled={loading}
                      onClick={() =>
                        void handleNotificationClick(
                          notification
                        )
                      }
                      className={`flex w-full items-start gap-3 px-4 py-4 text-left transition-colors hover:bg-white/5 disabled:cursor-wait disabled:opacity-60 ${
                        notification.isRead
                          ? "bg-transparent"
                          : "bg-accent/5"
                      }`}
                    >
                      {/* ÍCONE */}

                      <span className="flex h-9 w-9 shrink-0 items-center justify-center rounded-xl border border-white/10 bg-white/5 text-lg text-accent">
                        {getNotificationIcon(
                          notification.type
                        )}
                      </span>

                      {/* CONTEÚDO */}

                      <span className="min-w-0 flex-1">
                        <span className="block text-xs font-semibold text-white">
                          {notification.title}
                        </span>

                        <span className="mt-1 block text-xs leading-relaxed text-slate-400">
                          {notification.message}
                        </span>

                        <span className="mt-2 block text-[10px] text-slate-500">
                          {formatNotificationDate(
                            notification.createdAtUtc
                          )}
                        </span>
                      </span>

                      {/* INDICADOR NÃO LIDA */}

                      {!notification.isRead && (
                        <span
                          className="mt-1 h-2 w-2 shrink-0 rounded-full bg-accent"
                          aria-label="Não lida"
                        />
                      )}
                    </button>
                  </li>
                ))}
              </ul>
            )}
          </div>

          {/* RODAPÉ */}

          <div className="border-t border-white/10 px-4 py-3">
            <p className="text-center text-[11px] text-slate-500">
              As notificações são atualizadas
              automaticamente.
            </p>
          </div>
        </div>
      )}
    </div>
  );
}