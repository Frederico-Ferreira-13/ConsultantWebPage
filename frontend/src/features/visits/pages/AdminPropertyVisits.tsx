import { useCallback, useEffect, useState } from "react";
import { useAuth } from "../../../features/auth/hooks/useAuth";
import { API_BASE_URL as API_BASE } from "../../../config/api";

type VisitStatus = "Pending" | "Confirmed" | "Rejected" | "Cancelled";

type PropertyVisit = {
  propertyVisitId: number;
  realEstateId: number;
  userId: number;
  preferredDate: string;
  status: VisitStatus;
  createdAt: string;
  propertyTitle: string;
  externalReferenceId: string | null;
  clientName: string;
};

type VisitsResponse = {
  items: PropertyVisit[];
  totalCount: number;
  page: number;
  pageSize: number;
};

const PAGE_SIZE = 10;
const STATUS_OPTIONS: { value: VisitStatus; label: string }[] = [
  { value: "Pending", label: "Pendentes" },
  { value: "Confirmed", label: "Confirmadas" },
  { value: "Rejected", label: "Rejeitadas" },
  { value: "Cancelled", label: "Canceladas" },
];

function formatDate(value: string) {
  const date = new Date(value);
  return Number.isNaN(date.getTime())
    ? "Data indisponível"
    : new Intl.DateTimeFormat("pt-PT", {
        dateStyle: "medium",
        timeStyle: "short",
        timeZone: "Europe/Lisbon",
      }).format(date);
}

async function getErrorMessage(response: Response): Promise<string> {
  try {
    const data: unknown = await response.json();
    if (typeof data === "object" && data !== null) {
      if ("message" in data && typeof data.message === "string") return data.message;
      if ("title" in data && typeof data.title === "string") return data.title;
    }
  } catch {
    // Uma resposta sem JSON usa a mensagem HTTP.
  }
  return `O pedido falhou (HTTP ${response.status}).`;
}

export default function AdminPropertyVisits() {
  const { token } = useAuth();
  const [status, setStatus] = useState<VisitStatus>("Pending");
  const [page, setPage] = useState(1);
  const [visits, setVisits] = useState<PropertyVisit[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [processingId, setProcessingId] = useState<number | null>(null);
  const [reloadKey, setReloadKey] = useState(0);

  const loadVisits = useCallback(async (signal: AbortSignal) => {
    if (!token) {
      setLoading(false);
      setError("É necessário iniciar sessão como administrador.");
      return;
    }

    setLoading(true);
    setError("");
    try {
      const params = new URLSearchParams({
        status,
        page: String(page),
        pageSize: String(PAGE_SIZE),
      });
      const response = await fetch(`${API_BASE}/PropertyVisits?${params}`, {
        headers: { Authorization: `Bearer ${token}` },
        signal,
      });
      if (!response.ok) throw new Error(await getErrorMessage(response));
      const data: VisitsResponse = await response.json();
      if (!Array.isArray(data.items) || typeof data.totalCount !== "number") {
        throw new Error("A API devolveu um formato de visitas inesperado.");
      }
      if (!signal.aborted) {
        setVisits(data.items);
        setTotalCount(data.totalCount);
      }
    } catch (reason) {
      if (!signal.aborted) {
        setVisits([]);
        setTotalCount(0);
        setError(reason instanceof Error ? reason.message : "Erro ao carregar visitas.");
      }
    } finally {
      if (!signal.aborted) setLoading(false);
    }
  }, [page, status, token]);

  useEffect(() => {
    const controller = new AbortController();
    void loadVisits(controller.signal);
    return () => controller.abort();
  }, [loadVisits, reloadKey]);

  async function changeStatus(id: number, action: "confirm" | "reject") {
    if (!token || processingId !== null) return;
    const verb = action === "confirm" ? "confirmar" : "rejeitar";
    if (!window.confirm(`Pretendes ${verb} a visita #${id}?`)) return;

    setProcessingId(id);
    setError("");
    setNotice("");
    try {
      const response = await fetch(`${API_BASE}/PropertyVisits/${id}/${action}`, {
        method: "PATCH",
        headers: { Authorization: `Bearer ${token}` },
      });
      if (!response.ok) throw new Error(await getErrorMessage(response));
      setNotice(action === "confirm" ? "Visita confirmada." : "Visita rejeitada.");
      // Se a última visita desta página saiu da lista, regressar à anterior.
      if (status === "Pending" && visits.length === 1 && page > 1) {
        setPage((current) => current - 1);
      } else {
        setReloadKey((current) => current + 1);
      }
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : "Não foi possível atualizar a visita.");
    } finally {
      setProcessingId(null);
    }
  }

  const totalPages = Math.max(1, Math.ceil(totalCount / PAGE_SIZE));
  const statusLabels: Record<VisitStatus, string> = {
    Pending: "Pendente",
    Confirmed: "Confirmada",
    Rejected: "Rejeitada",
    Cancelled: "Cancelada",
  };
  const statusStyles: Record<VisitStatus, string> = {
    Pending: "border-amber-400/25 bg-amber-400/10 text-amber-300",
    Confirmed: "border-emerald-400/25 bg-emerald-400/10 text-emerald-300",
    Rejected: "border-red-400/25 bg-red-400/10 text-red-300",
    Cancelled: "border-white/10 bg-white/5 text-surface/65",
  };

  return (
    <div className="space-y-7">
      {/* Cabeçalho alinhado com o Overview */}
      <header>
        <p className="text-xs font-semibold uppercase tracking-[0.18em] text-accent">
          CRM / VISITAS
        </p>
        <h1 className="mt-2 text-2xl font-bold text-white">
          Gestão de visitas
        </h1>
        <p className="mt-2 text-sm text-surface/65">
          Consulta os pedidos de visita aos imóveis e decide sobre as solicitações pendentes.
        </p>
      </header>

      <section className="overflow-hidden rounded-2xl border border-white/10 bg-primary shadow-sm">
        {/* Barra de filtros */}
        <div className="flex flex-wrap items-center justify-between gap-4 border-b border-white/10 px-5 py-5 sm:px-6">
          <div className="flex flex-wrap items-center gap-4">
            <label htmlFor="visit-status" className="text-sm font-medium text-surface/75">
              Estado
            </label>
            <select
              id="visit-status"
              className="rounded-xl border border-white/15 bg-[#1d2b40] px-4 py-2.5 text-sm font-medium text-white outline-none transition focus:border-accent focus:ring-2 focus:ring-accent/20"
              value={status}
              onChange={(event) => {
                setStatus(event.target.value as VisitStatus);
                setPage(1);
                setNotice("");
              }}
            >
              {STATUS_OPTIONS.map((option) => (
                <option key={option.value} value={option.value}>
                  {option.label}
                </option>
              ))}
            </select>
          </div>
          <div className="flex items-center gap-3">
            <span className="text-sm text-surface/60">
              {loading ? "A carregar…" : `${totalCount} pedido(s)`}
            </span>
            <button
              type="button"
              onClick={() => setReloadKey((current) => current + 1)}
              disabled={loading}
              className="rounded-xl border border-white/15 bg-white/5 px-4 py-2.5 text-sm font-semibold text-surface/85 transition hover:border-accent/40 hover:bg-accent/10 hover:text-white disabled:cursor-not-allowed disabled:opacity-40"
            >
              Atualizar
            </button>
          </div>
        </div>

        {error && (
          <div role="alert" className="mx-5 mt-5 rounded-xl border border-red-500/30 bg-red-500/10 p-4 text-sm text-red-300 sm:mx-6">
            {error}
          </div>
        )}
        {notice && (
          <div role="status" className="mx-5 mt-5 rounded-xl border border-emerald-500/30 bg-emerald-500/10 p-4 text-sm text-emerald-300 sm:mx-6">
            {notice}
          </div>
        )}

        <div className="overflow-x-auto">
          <table className="min-w-full text-left text-sm">
            <thead className="border-b border-white/10 bg-white/3 text-xs uppercase tracking-wider text-surface/55">
              <tr>
                <th scope="col" className="whitespace-nowrap px-6 py-4 font-semibold">Pedido</th>
                <th scope="col" className="whitespace-nowrap px-6 py-4 font-semibold">Imóvel</th>
                <th scope="col" className="whitespace-nowrap px-6 py-4 font-semibold">Cliente</th>
                <th scope="col" className="whitespace-nowrap px-6 py-4 font-semibold">Data pretendida</th>
                <th scope="col" className="whitespace-nowrap px-6 py-4 font-semibold">Estado</th>
                <th scope="col" className="whitespace-nowrap px-6 py-4 font-semibold">Ações</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-white/10">
              {loading && visits.length === 0 && (
                <tr>
                  <td colSpan={6} className="px-6 py-12 text-center text-surface/65">
                    A carregar pedidos de visita…
                  </td>
                </tr>
              )}
              {!loading && visits.length === 0 && (
                <tr>
                  <td colSpan={6} className="px-6 py-14 text-center">
                    <div className="mx-auto mb-4 flex h-12 w-12 items-center justify-center rounded-full border border-accent/25 bg-accent/10 text-accent">
                      <svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.5" className="h-6 w-6">
                        <rect x="3" y="5" width="18" height="16" rx="2" />
                        <path d="M7 3v4M17 3v4M3 10h18" strokeLinecap="round" />
                      </svg>
                    </div>
                    <p className="font-semibold text-white">Sem pedidos para apresentar</p>
                    <p className="mt-1 text-sm text-surface/60">
                      {error ? "Não foi possível carregar as visitas." : "Não existem visitas com o estado selecionado."}
                    </p>
                  </td>
                </tr>
              )}
              {visits.map((visit) => (
                <tr key={visit.propertyVisitId} className="transition-colors hover:bg-white/3.5">
                  <td className="whitespace-nowrap px-6 py-5 font-semibold text-accent">
                    #{visit.propertyVisitId}
                  </td>
                  <td className="px-6 py-5 text-white">
                    <div className="min-w-52">
                      <p className="font-semibold">{visit.propertyTitle || `Imóvel #${visit.realEstateId}`}</p>
                      {visit.externalReferenceId && (
                        <p className="mt-1 text-xs text-surface/60">
                          Ref. {visit.externalReferenceId}
                        </p>
                      )}
                    </div>
                  </td>
                  <td className="px-6 py-5 text-surface/75">
                    {visit.clientName || `Utilizador #${visit.userId}`}
                  </td>
                  <td className="whitespace-nowrap px-6 py-5 text-surface/75">
                    {formatDate(visit.preferredDate)}
                  </td>
                  <td className="px-6 py-5">
                    <span className={`inline-flex rounded-full border px-3 py-1 text-xs font-semibold ${statusStyles[visit.status]}`}>
                      {statusLabels[visit.status]}
                    </span>
                  </td>
                  <td className="whitespace-nowrap px-6 py-5">
                    {visit.status === "Pending" ? (
                      <div className="flex items-center gap-2">
                        <button
                          type="button"
                          disabled={processingId !== null}
                          onClick={() => void changeStatus(visit.propertyVisitId, "confirm")}
                          className="rounded-lg border border-emerald-500/30 bg-emerald-500/15 px-3.5 py-2 text-xs font-semibold text-emerald-300 transition hover:border-emerald-400/50 hover:bg-emerald-500/25 disabled:cursor-not-allowed disabled:opacity-40"
                        >
                          {processingId === visit.propertyVisitId ? "A processar…" : "Confirmar"}
                        </button>
                        <button
                          type="button"
                          disabled={processingId !== null}
                          onClick={() => void changeStatus(visit.propertyVisitId, "reject")}
                          className="rounded-lg border border-red-500/30 bg-red-500/10 px-3.5 py-2 text-xs font-semibold text-red-300 transition hover:border-red-400/50 hover:bg-red-500/20 disabled:cursor-not-allowed disabled:opacity-40"
                        >
                          Rejeitar
                        </button>
                      </div>
                    ) : (
                      <span className="text-surface/40">—</span>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {/* Paginação */}
        <div className="flex flex-wrap items-center justify-between gap-3 border-t border-white/10 px-5 py-4 sm:px-6">
          <span className="text-sm text-surface/60">Página {page} de {totalPages}</span>
          <div className="flex gap-2">
            <button
              type="button"
              disabled={loading || page <= 1}
              onClick={() => setPage((current) => current - 1)}
              className="rounded-xl border border-white/15 bg-white/5 px-4 py-2 text-sm font-medium text-surface/80 transition hover:bg-white/10 disabled:cursor-not-allowed disabled:opacity-30"
            >
              Anterior
            </button>
            <button
              type="button"
              disabled={loading || page >= totalPages}
              onClick={() => setPage((current) => current + 1)}
              className="rounded-xl border border-white/15 bg-white/5 px-4 py-2 text-sm font-medium text-surface/80 transition hover:bg-white/10 disabled:cursor-not-allowed disabled:opacity-30"
            >
              Seguinte
            </button>
          </div>
        </div>
      </section>
    </div>
  );
}