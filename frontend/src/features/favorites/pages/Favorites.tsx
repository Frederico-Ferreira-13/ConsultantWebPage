
import { useEffect, useState } from "react";
import { Link } from "react-router-dom";

import { useAuth } from "../../auth/hooks/useAuth";
import { API_BASE_URL } from "../../../config/api";

// ==========================================
// TIPOS
// ==========================================

/**
 * Informação do imóvel apresentada
 * no cartão de favoritos.
 */
interface FavoriteProperty {
  realEstateId: number;
  title: string;
  thumbnailUrl?: string | null;
  status?: string | null;
  address?: string | null;
  city?: string | null;
  price?: number | null;
}

/**
 * Representa um favorito recebido
 * da API.
 *
 * O imóvel pode estar diretamente
 * no objeto ou dentro de realEstate.
 */
interface Favorite {
  favoritesId?: number;
  realEstateId: number;
  realEstate?: FavoriteProperty | null;
  title?: string;
  thumbnailUrl?: string | null;
  status?: string | null;
  address?: string | null;
  city?: string | null;
  price?: number | null;
}

interface FavoriteCardProps {
  property: FavoriteProperty;
  onRemove: (realEstateId: number) => Promise<void>;
  removing: boolean;
}

// ==========================================
// CONSTANTES
// ==========================================

const FALLBACK_IMAGE =
  "https://images.unsplash.com/photo-1560518883-ce09059eeffa?auto=format&fit=crop&w=600&q=80";

const PRICE_FORMATTER = new Intl.NumberFormat(
  "pt-PT",
  {
    style: "currency",
    currency: "EUR",
    maximumFractionDigits: 0,
  }
);

// ==========================================
// VALIDAÇÃO
// ==========================================

function isRecord(
  value: unknown
): value is Record<string, unknown> {
  return (
    typeof value === "object" &&
    value !== null &&
    !Array.isArray(value)
  );
}

/**
 * Confirma que o objeto contém
 * os dados essenciais de um favorito.
 */
function isFavorite(
  value: unknown
): value is Favorite {
  if (!isRecord(value)) {
    return false;
  }

  const property = value.realEstate;

  return (
    typeof value.realEstateId === "number" &&
    (
      value.favoritesId == null ||
      typeof value.favoritesId === "number"
    ) &&
    (
      value.title == null ||
      typeof value.title === "string"
    ) &&
    (
      property == null ||
      (
        isRecord(property) &&
        typeof property.realEstateId === "number" &&
        typeof property.title === "string"
      )
    )
  );
}

/**
 * Obtém o imóvel associado a um favorito.
 *
 * Mantém compatibilidade com os
 * formatos já utilizados pela API.
 */
function getFavoriteProperty(
  favorite: Favorite
): FavoriteProperty {
  if (favorite.realEstate) {
    return favorite.realEstate;
  }

  return {
    realEstateId: favorite.realEstateId,
    title: favorite.title ?? "Imóvel",
    thumbnailUrl: favorite.thumbnailUrl,
    status: favorite.status,
    address: favorite.address,
    city: favorite.city,
    price: favorite.price,
  };
}

/**
 * Formata os preços em euros.
 */
function formatPrice(
  price?: number | null
): string {
  if (
    price == null ||
    !Number.isFinite(price)
  ) {
    return "Preço sob consulta";
  }

  return PRICE_FORMATTER.format(price);
}

// ==========================================
// ÍCONE DE FAVORITO
// ==========================================

function HeartIcon({
  filled = false,
}: {
  filled?: boolean;
}) {
  return (
    <svg
      className="h-5 w-5"
      viewBox="0 0 24 24"
      fill={filled ? "currentColor" : "none"}
      stroke="currentColor"
      strokeWidth="1.7"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
    >
      <path d="M20.84 4.61a5.5 5.5 0 0 0-7.78 0L12 5.67l-1.06-1.06a5.5 5.5 0 0 0-7.78 7.78L12 21.23l8.84-8.84a5.5 5.5 0 0 0 0-7.78Z" />
    </svg>
  );
}

// ==========================================
// CARTÃO DE FAVORITO
// ==========================================

function FavoriteCard({
  property,
  onRemove,
  removing,
}: FavoriteCardProps) {
  return (
    <article
      className="
        group flex h-full flex-col
        overflow-hidden rounded-2xl
        border border-primary/10
        bg-background shadow-sm
        transition-all duration-300
        hover:-translate-y-1
        hover:border-accent/40
        hover:shadow-lg
        hover:shadow-primary/10
      "
    >
      {/* IMAGEM */}
      <div className="relative aspect-video overflow-hidden bg-surface/40">
        <img
          src={
            property.thumbnailUrl ||
            FALLBACK_IMAGE
          }
          alt={property.title}
          loading="lazy"
          className="
            h-full w-full object-cover
            transition-transform duration-500
            group-hover:scale-105
          "
        />

        {/* SOBREPOSIÇÃO */}
        <div className="pointer-events-none absolute inset-0 bg-linear-to-t from-primary/25 to-transparent" />

        {/* REMOVER FAVORITO */}
        <button
          type="button"
          onClick={() =>
            void onRemove(property.realEstateId)
          }
          disabled={removing}
          className="
            absolute top-3 right-3
            flex h-10 w-10 items-center
            justify-center rounded-full
            border border-white/70 bg-white/95
            text-accent shadow-md
            transition-all duration-300
            hover:scale-105
            hover:bg-red-50 hover:text-red-600
            focus-visible:outline-2
            focus-visible:outline-offset-2
            focus-visible:outline-accent
            disabled:cursor-not-allowed
            disabled:opacity-50
          "
          title="Remover dos favoritos"
          aria-label={`Remover ${property.title} dos favoritos`}
        >
          <HeartIcon filled />
        </button>

        {/* ESTADO DO IMÓVEL */}
        <div className="absolute bottom-3 left-3">
          <span
            className="
              inline-flex rounded-lg
              border border-white/20
              bg-primary/85 px-3 py-1.5
              text-[10px] font-semibold
              text-white backdrop-blur-sm
            "
          >
            {property.status ?? "Disponível"}
          </span>
        </div>
      </div>

      {/* INFORMAÇÃO */}
      <div className="flex flex-1 flex-col p-5">
        <h3
          className="
            mb-2 line-clamp-2 text-lg
            leading-snug font-bold
            text-primary
            transition-colors
            group-hover:text-accent
          "
        >
          {property.title}
        </h3>

        {/* LOCALIZAÇÃO */}
        <div className="mb-5 flex items-start gap-2">
          <svg
            className="mt-0.5 h-4 w-4 shrink-0 text-accent"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            strokeWidth="1.7"
            strokeLinecap="round"
            strokeLinejoin="round"
            aria-hidden="true"
          >
            <path d="M20 10c0 5-8 11-8 11S4 15 4 10a8 8 0 1 1 16 0Z" />
            <circle cx="12" cy="10" r="2.5" />
          </svg>

          <p className="line-clamp-2 text-sm leading-relaxed text-primary/60">
            {property.address ??
              property.city ??
              "Localização não disponível"}
          </p>
        </div>

        {/* PREÇO E DETALHES */}
        <div
          className="
            mt-auto flex flex-wrap
            items-center justify-between
            gap-3 border-t border-primary/10
            pt-4
          "
        >
          <span className="text-base font-bold text-accent">
            {formatPrice(property.price)}
          </span>

          <Link
            to={`/imoveis/${property.realEstateId}`}
            className="
              inline-flex items-center gap-2
              text-xs font-semibold
              text-primary
              transition-colors
              hover:text-accent
            "
          >
            Ver imóvel
            <span aria-hidden="true">→</span>
          </Link>
        </div>
      </div>
    </article>
  );
}

// ==========================================
// ESTADO SEM FAVORITOS
// ==========================================

function EmptyFavorites() {
  return (
    <div
      className="
        flex flex-col items-center
        justify-center rounded-2xl
        border border-primary/10
        bg-surface/20 px-6
        py-20 text-center
      "
    >
      <div
        className="
          mb-6 flex h-20 w-20
          items-center justify-center
          rounded-2xl border
          border-accent/20
          bg-accent/10 text-accent
        "
      >
        <svg
          className="h-9 w-9"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          strokeWidth="1.5"
          strokeLinecap="round"
          strokeLinejoin="round"
          aria-hidden="true"
        >
          <path d="M20.84 4.61a5.5 5.5 0 0 0-7.78 0L12 5.67l-1.06-1.06a5.5 5.5 0 0 0-7.78 7.78L12 21.23l8.84-8.84a5.5 5.5 0 0 0 0-7.78Z" />
        </svg>
      </div>

      <h2 className="mb-3 text-xl font-bold text-primary">
        Ainda não tem favoritos
      </h2>

      <p className="mb-7 max-w-md text-sm leading-relaxed text-primary/60">
        Guarde os imóveis que mais lhe interessam
        e encontre-os facilmente na sua área pessoal.
      </p>

      <Link
        to="/imoveis"
        className="
          inline-flex items-center gap-2
          rounded-xl bg-accent
          px-6 py-3 text-sm
          font-semibold text-white
          shadow-sm transition-all
          duration-300 hover:bg-primary
          hover:shadow-md
        "
      >
        Explorar imóveis
        <span aria-hidden="true">→</span>
      </Link>
    </div>
  );
}

// ==========================================
// COMPONENTE PRINCIPAL
// ==========================================

/**
 * Página de favoritos do cliente.
 *
 * Responsabilidades:
 * - Consultar os favoritos pela API.
 * - Apresentar os imóveis guardados.
 * - Permitir remover favoritos.
 * - Manter a interface sincronizada
 *   com o resultado da operação.
 *
 * Os pedidos usam o token de autenticação
 * fornecido pelo AuthContext.
 */
export default function Favorites() {
  const { user, token } = useAuth();

  const userId = user?.userId;

  // ========================================
  // ESTADOS
  // ========================================

  const [favorites, setFavorites] =
    useState<Favorite[]>([]);

  const [loading, setLoading] =
    useState<boolean>(true);

  const [error, setError] =
    useState<string>("");

  const [removingId, setRemovingId] =
    useState<number | null>(null);

  // ========================================
  // CARREGAR FAVORITOS
  // ========================================

  useEffect(() => {
    if (userId == null || !token) {
      setFavorites([]);
      setLoading(false);
      return;
    }

    const controller = new AbortController();

    const fetchFavorites = async (): Promise<void> => {
      setLoading(true);
      setError("");
      setFavorites([]);

      try {
        const response = await fetch(
          `${API_BASE_URL}/favorites/${userId}`,
          {
            headers: {
              Authorization: `Bearer ${token}`,
            },
            signal: controller.signal,
          }
        );

        if (!response.ok) {
          throw new Error(
            "Não foi possível carregar os favoritos."
          );
        }

        const data: unknown =
          await response.json();

        if (controller.signal.aborted) {
          return;
        }

        if (!Array.isArray(data)) {
          throw new Error(
            "A API devolveu uma lista de favoritos inválida."
          );
        }

        if (!data.every(isFavorite)) {
          throw new Error(
            "A API devolveu favoritos com dados inválidos."
          );
        }

        setFavorites(data);
      } catch (err: unknown) {
        if (controller.signal.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar favoritos:",
          err
        );

        setError(
          err instanceof Error
            ? err.message
            : "Não foi possível carregar os favoritos."
        );
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    };

    void fetchFavorites();

    return () => {
      controller.abort();
    };
  }, [userId, token]);

  // ========================================
  // REMOVER FAVORITO
  // ========================================

  /**
   * Mantemos o endpoint de toggle atual.
   *
   * A interface só remove o favorito
   * depois de a API confirmar sucesso.
   */
  const handleRemove = async (
    realEstateId: number
  ): Promise<void> => {
    if (
      !token ||
      userId == null ||
      removingId !== null
    ) {
      return;
    }

    setRemovingId(realEstateId);
    setError("");

    try {
      const response = await fetch(
        `${API_BASE_URL}/favorites/toggle/${realEstateId}`,
        {
          method: "POST",
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      if (!response.ok) {
        throw new Error(
          "Não foi possível remover este imóvel dos favoritos."
        );
      }

      setFavorites((current) =>
        current.filter(
          (favorite) =>
            favorite.realEstateId !== realEstateId
        )
      );
    } catch (err: unknown) {
      console.error(
        "Erro ao remover favorito:",
        err
      );

      setError(
        err instanceof Error
          ? err.message
          : "Não foi possível remover o favorito."
      );
    } finally {
      setRemovingId(null);
    }
  };

  // ========================================
  // UTILIZADOR NÃO AUTENTICADO
  // ========================================

  if (userId == null || !token) {
    return (
      <div
        role="alert"
        className="
          rounded-2xl border
          border-primary/10
          bg-background p-6
          text-sm text-primary/65
        "
      >
        É necessário iniciar sessão para
        consultar os seus favoritos.
      </div>
    );
  }

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="w-full">

      {/* =====================================
          CABEÇALHO
         ===================================== */}

      <header className="mb-9">
        <div
          className="
            mb-4 inline-flex items-center
            gap-2 rounded-full
            border border-accent/20
            bg-accent/10 px-4 py-1.5
            text-xs font-semibold
            tracking-wide text-accent
          "
        >
          <HeartIcon />
          A sua seleção
        </div>

        <h1 className="text-3xl font-black tracking-tight text-primary">
          Os meus favoritos
        </h1>

        <p className="mt-3 text-sm leading-relaxed text-primary/60">
          {favorites.length > 0
            ? `${favorites.length} ${
                favorites.length === 1
                  ? "imóvel guardado"
                  : "imóveis guardados"
              }`
            : "Guarde os imóveis que despertam o seu interesse e consulte-os sempre que quiser."}
        </p>
      </header>

      {/* =====================================
          ERRO
         ===================================== */}

      {error && (
        <div
          role="alert"
          className="
            mb-7 rounded-xl
            border border-red-200
            bg-red-50 px-5 py-4
            text-sm text-red-700
          "
        >
          {error}
        </div>
      )}

      {/* =====================================
          CARREGAMENTO
         ===================================== */}

      {loading && (
        <div
          role="status"
          aria-label="A carregar favoritos"
          className="
            grid grid-cols-1
            gap-6 sm:grid-cols-2
            lg:grid-cols-3
          "
        >
          {[1, 2, 3].map((item) => (
            <div
              key={item}
              className="
                animate-pulse overflow-hidden
                rounded-2xl border
                border-primary/10
                bg-background shadow-sm
              "
            >
              <div className="aspect-video bg-surface/60" />

              <div className="space-y-3 p-5">
                <div className="h-5 w-3/4 rounded bg-surface" />
                <div className="h-3 w-full rounded bg-surface/70" />
                <div className="h-3 w-1/2 rounded bg-surface/60" />
              </div>
            </div>
          ))}
        </div>
      )}

      {/* =====================================
          SEM FAVORITOS
         ===================================== */}

      {!loading &&
        !error &&
        favorites.length === 0 && (
          <EmptyFavorites />
        )}

      {/* =====================================
          LISTA DE FAVORITOS
         ===================================== */}

      {!loading &&
        !error &&
        favorites.length > 0 && (
          <div
            className="
              grid grid-cols-1 gap-6
              sm:grid-cols-2 lg:grid-cols-3
            "
          >
            {favorites.map((favorite) => {
              const property =
                getFavoriteProperty(favorite);

              return (
                <FavoriteCard
                  key={
                    favorite.favoritesId ??
                    favorite.realEstateId
                  }
                  property={property}
                  onRemove={handleRemove}
                  removing={
                    removingId ===
                    property.realEstateId
                  }
                />
              );
            })}
          </div>
        )}
    </div>
  );
}