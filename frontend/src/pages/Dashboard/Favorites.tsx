
import { useEffect, useState } from "react";
import { Link } from "react-router-dom";

import { useAuth } from "../../context/useAuth";
import { API_BASE_URL } from "../../config/api";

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
 * Mantém compatibilidade com os dois
 * formatos usados no código original.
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

function formatPrice(
  price?: number | null
): string {
  if (
    price == null ||
    !Number.isFinite(price)
  ) {
    return "—";
  }

  return PRICE_FORMATTER.format(price);
}

function FavoriteCard({
  property,
  onRemove,
  removing,
}: FavoriteCardProps) {
  return (
    <article className="group overflow-hidden rounded-2xl border border-slate-200 bg-white transition-shadow hover:shadow-md">

      {/* IMAGEM */}
      <div className="relative aspect-video overflow-hidden bg-slate-100">
        <img
          src={
            property.thumbnailUrl ||
            FALLBACK_IMAGE
          }
          alt={property.title}
          loading="lazy"
          className="h-full w-full object-cover transition-transform duration-500 group-hover:scale-105"
        />

        {/* REMOVER FAVORITO */}
        <button
          type="button"
          onClick={() =>
            void onRemove(
              property.realEstateId
            )
          }
          disabled={removing}
          className="absolute top-3 right-3 flex h-8 w-8 items-center justify-center rounded-full bg-white text-red-400 shadow-md transition-all hover:scale-110 hover:text-red-600 disabled:cursor-not-allowed disabled:opacity-50"
          title="Remover dos favoritos"
          aria-label={`Remover ${property.title} dos favoritos`}
        >
          <svg
            className="h-4 w-4 fill-current"
            viewBox="0 0 24 24"
            aria-hidden="true"
          >
            <path d="M4.318 6.318a4.5 4.5 0 000 6.364L12 20.364l7.682-7.682a4.5 4.5 0 00-6.364-6.364L12 7.636l-1.318-1.318a4.5 4.5 0 00-6.364 0z" />
          </svg>
        </button>

        {/* ESTADO DO IMÓVEL */}
        <div className="absolute bottom-3 left-3">
          <span className="rounded-lg bg-white/90 px-2 py-1 text-[10px] font-semibold text-slate-700 backdrop-blur-sm">
            {property.status ?? "Disponível"}
          </span>
        </div>
      </div>

      {/* INFORMAÇÃO */}
      <div className="p-4">
        <h3 className="mb-1 line-clamp-1 text-sm font-semibold text-slate-900">
          {property.title}
        </h3>

        <p className="mb-3 line-clamp-1 text-xs text-slate-500">
          {property.address ??
            property.city ??
            "Localização não disponível"}
        </p>

        <div className="flex items-center justify-between gap-3">

          {/* PREÇO */}
          <span className="text-sm font-bold text-orange-600">
            {formatPrice(property.price)}
          </span>

          {/* DETALHE */}
          <Link
            to={`/imoveis/${property.realEstateId}`}
            className="text-xs font-medium text-slate-500 transition-colors hover:text-orange-600"
          >
            Ver imóvel →
          </Link>
        </div>
      </div>
    </article>
  );
}

function EmptyFavorites() {
  return (
    <div className="flex flex-col items-center justify-center py-24 text-center">

      <div className="mb-6 flex h-16 w-16 items-center justify-center rounded-2xl bg-orange-50">
        <svg
          className="h-8 w-8 text-orange-300"
          fill="none"
          stroke="currentColor"
          viewBox="0 0 24 24"
          aria-hidden="true"
        >
          <path
            strokeLinecap="round"
            strokeLinejoin="round"
            strokeWidth="1.5"
            d="M4.318 6.318a4.5 4.5 0 000 6.364L12 20.364l7.682-7.682a4.5 4.5 0 00-6.364-6.364L12 7.636l-1.318-1.318a4.5 4.5 0 00-6.364 0z"
          />
        </svg>
      </div>

      <h3 className="mb-2 text-lg font-semibold text-slate-800">
        Ainda não tem favoritos
      </h3>

      <p className="mb-8 max-w-xs text-sm text-slate-500">
        Guarde os imóveis que lhe interessam
        para os encontrar facilmente mais tarde.
      </p>

      <Link
        to="/imoveis"
        className="rounded-xl bg-orange-500 px-6 py-2.5 text-sm font-medium text-white transition-all hover:bg-orange-600"
      >
        Explorar imóveis
      </Link>
    </div>
  );
}

export default function Favorites() {
  const { user, token } = useAuth();

  const userId = user?.userId;

  const [favorites, setFavorites] =
    useState<Favorite[]>([]);

  const [loading, setLoading] =
    useState<boolean>(true);

  const [error, setError] =
    useState<string>("");

  const [removingId, setRemovingId] =
    useState<number | null>(null);

  useEffect(() => {
    if (userId == null || !token) {
      return;
    }

    const controller = new AbortController();

    const fetchFavorites = async (): Promise<void> => {
      setLoading(true);
      setError("");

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

  /**
   * Remove o imóvel dos favoritos.
   *
   * Só atualiza a interface após
   * confirmação de sucesso pela API.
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

  if (userId == null || !token) {
    return (
      <div
        role="alert"
        className="rounded-2xl border border-slate-200 bg-white p-6 text-sm text-slate-600"
      >
        É necessário iniciar sessão para
        consultar os seus favoritos.
      </div>
    );
  }

  return (
    <div>

      {/* CABEÇALHO */}
      <div className="mb-8">
        <h1 className="text-2xl font-bold text-slate-900">
          Os meus favoritos
        </h1>

        <p className="mt-1 text-sm text-slate-500">
          {favorites.length > 0
            ? `${favorites.length} ${
                favorites.length === 1
                  ? "imóvel guardado"
                  : "imóveis guardados"
              }`
            : "Imóveis que guardou para consultar mais tarde"}
        </p>
      </div>

      {/* ERRO */}
      {error && (
        <div
          role="alert"
          className="mb-6 rounded-2xl border border-red-200 bg-red-50 p-4 text-sm text-red-600"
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
          className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3"
        >
          {[1, 2, 3].map((item) => (
            <div
              key={item}
              className="animate-pulse overflow-hidden rounded-2xl border border-slate-200 bg-white"
            >
              <div className="aspect-video bg-slate-100" />

              <div className="space-y-2 p-4">
                <div className="h-4 w-3/4 rounded bg-slate-100" />
                <div className="h-3 w-1/2 rounded bg-slate-100" />
                <div className="mt-3 h-4 w-1/4 rounded bg-slate-100" />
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
        favorites.length > 0 && (
          <div className="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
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