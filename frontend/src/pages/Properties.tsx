
import {
  useEffect,
  useMemo,
  useRef,
  useState,
} from "react";

import type { ReactNode } from "react";

import {
  Link,
  useSearchParams,
} from "react-router-dom";

import { getPropertiesWithPreview } from "../services/propertyPreviewService";

import PropertyCard, {
  VideoModal,
} from "../components/properties/PropertyCard";

import type { Property } from "../types/property";

// ==========================================
// TIPOS DOS COMPONENTES
// ==========================================

interface CategoryRowProps {
  title: string;
  properties: Property[];
}

interface HeroPropertyProps {
  property: Property;
  onPlayVideo: (property: Property) => void;
}

interface CenterMessageProps {
  children: ReactNode;
}

// ==========================================
// CONSTANTES
// ==========================================

const FALLBACK_IMAGE =
  "https://images.unsplash.com/photo-1560518883-ce09059eeffa?auto=format&fit=crop&w=1600&q=80";

const EURO_FORMATTER = new Intl.NumberFormat(
  "pt-PT",
  {
    style: "currency",
    currency: "EUR",
    maximumFractionDigits: 0,
  }
);

// ==========================================
// FUNÇÕES AUXILIARES
// ==========================================

/**
 * Confirma se o valor recebido
 * é um objeto válido.
 */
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
 * Valida os campos mínimos de um imóvel
 * devolvido pela API.
 *
 * Os restantes campos continuam sujeitos
 * ao contrato definido no serviço.
 */
function isProperty(
  value: unknown
): value is Property {
  if (!isRecord(value)) {
    return false;
  }

  if (
    typeof value.realEstateId !== "number" ||
    typeof value.title !== "string"
  ) {
    return false;
  }

  if (
    value.price != null &&
    (
      !isRecord(value.price) ||
      typeof value.price.amount !== "number"
    )
  ) {
    return false;
  }

  return true;
}

/**
 * Normaliza a resposta da API.
 *
 * Aceita:
 * - Uma lista direta.
 * - Uma resposta com propriedade value.
 */
function normalizeProperties(
  data: unknown
): Property[] {
  const items: unknown[] = Array.isArray(data)
    ? data
    : isRecord(data) &&
        Array.isArray(data.value)
      ? data.value
      : [];

  return items.filter(isProperty);
}

/**
 * Formata o preço em euros.
 */
function formatPrice(
  price: Property["price"]
): string {
  if (
    price?.amount == null ||
    !Number.isFinite(price.amount)
  ) {
    return "Preço sob consulta";
  }

  if (
    !price.currency ||
    price.currency === "EUR"
  ) {
    return EURO_FORMATTER.format(
      price.amount
    );
  }

  try {
    return new Intl.NumberFormat(
      "pt-PT",
      {
        style: "currency",
        currency: price.currency,
        maximumFractionDigits: 0,
      }
    ).format(price.amount);
  } catch {
    return `${price.amount} ${price.currency}`;
  }
}

/**
 * Pesquisa imóveis através dos campos
 * utilizados na listagem.
 *
 * A pesquisa é feita sobre os imóveis
 * já obtidos da API.
 */
function matchesSearch(
  property: Property,
  search: string
): boolean {
  if (!search.trim()) {
    return true;
  }

  const searchableText = [
    property.title,
    property.description,
    property.address?.street,
    property.address?.city,
    property.realEstateType?.typeName,
  ]
    .filter(Boolean)
    .join(" ")
    .toLocaleLowerCase("pt-PT");

  const searchTerms = search
    .trim()
    .toLocaleLowerCase("pt-PT")
    .split(/\s+/)
    .filter(Boolean);

  return searchTerms.every((term) =>
    searchableText.includes(term)
  );
}

// ==========================================
// CATEGORY ROW
// ==========================================

/**
 * Apresenta um carrossel horizontal
 * de imóveis.
 */
function CategoryRow({
  title,
  properties,
}: CategoryRowProps) {
  const scrollRef =
    useRef<HTMLDivElement | null>(null);

  const [canScrollLeft, setCanScrollLeft] =
    useState<boolean>(false);

  const [canScrollRight, setCanScrollRight] =
    useState<boolean>(false);

  // ========================================
  // VERIFICAR SCROLL
  // ========================================

  const checkScroll = (): void => {
    const element = scrollRef.current;

    if (!element) {
      return;
    }

    setCanScrollLeft(
      element.scrollLeft > 1
    );

    setCanScrollRight(
      element.scrollLeft +
        element.clientWidth <
        element.scrollWidth - 10
    );
  };

  // ========================================
  // MOVIMENTAR CARROSSEL
  // ========================================

  const scroll = (
    direction: -1 | 1
  ): void => {
    const element = scrollRef.current;

    if (!element) {
      return;
    }

    element.scrollBy({
      left: direction * 600,
      behavior: "smooth",
    });
  };

  // ========================================
  // OBSERVAR DIMENSÕES
  // ========================================

  useEffect(() => {
    const element = scrollRef.current;

    if (!element) {
      return;
    }

    const updateScroll = (): void => {
      setCanScrollLeft(
        element.scrollLeft > 1
      );

      setCanScrollRight(
        element.scrollLeft +
          element.clientWidth <
          element.scrollWidth - 10
      );
    };

    const observer =
      new ResizeObserver(updateScroll);

    observer.observe(element);

    const frame =
      requestAnimationFrame(updateScroll);

    return () => {
      observer.disconnect();

      cancelAnimationFrame(frame);
    };
  }, [properties]);

  if (properties.length === 0) {
    return null;
  }

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <section className="mb-10">

      {/* TÍTULO DA CATEGORIA */}
      <h2 className="mb-4 px-6 text-lg font-bold text-white md:px-12 md:text-xl">
        {title}
      </h2>

      <div className="group/row relative">

        {/* =================================
            BOTÃO ESQUERDA
           ================================= */}

        {canScrollLeft && (
          <button
            type="button"
            onClick={() => scroll(-1)}
            aria-label={`Deslocar ${title} para a esquerda`}
            className="absolute top-0 bottom-0 left-0 z-20 flex w-12 items-center justify-center bg-linear-to-r from-slate-950 to-transparent opacity-0 transition-opacity group-hover/row:opacity-100 focus:opacity-100"
          >
            <div className="flex h-8 w-8 items-center justify-center rounded-full bg-white/20 transition-all hover:bg-white/30">
              <svg
                className="h-4 w-4 text-white"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
                aria-hidden="true"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth="2"
                  d="M15 19l-7-7 7-7"
                />
              </svg>
            </div>
          </button>
        )}

        {/* =================================
            LISTAGEM HORIZONTAL
           ================================= */}

        <div
          ref={scrollRef}
          onScroll={checkScroll}
          className="scrollbar-hide flex gap-3 overflow-x-auto px-6 pb-4 md:px-12"
          style={{
            scrollSnapType: "x mandatory",
          }}
        >
          {properties.map((property) => (
            <div
              key={property.realEstateId}
              className="w-64 flex-none md:w-72"
              style={{
                scrollSnapAlign: "start",
              }}
            >
              <PropertyCard
                property={property}
              />
            </div>
          ))}
        </div>

        {/* =================================
            BOTÃO DIREITA
           ================================= */}

        {canScrollRight && (
          <button
            type="button"
            onClick={() => scroll(1)}
            aria-label={`Deslocar ${title} para a direita`}
            className="absolute top-0 right-0 bottom-0 z-20 flex w-12 items-center justify-center bg-linear-to-l from-slate-950 to-transparent opacity-0 transition-opacity group-hover/row:opacity-100 focus:opacity-100"
          >
            <div className="flex h-8 w-8 items-center justify-center rounded-full bg-white/20 transition-all hover:bg-white/30">
              <svg
                className="h-4 w-4 text-white"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
                aria-hidden="true"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth="2"
                  d="M9 5l7 7-7 7"
                />
              </svg>
            </div>
          </button>
        )}
      </div>
    </section>
  );
}

// ==========================================
// HERO PROPERTY
// ==========================================

/**
 * Apresenta o imóvel principal
 * em destaque na página.
 */
function HeroProperty({
  property,
  onPlayVideo,
}: HeroPropertyProps) {
  return (
    <section className="relative mb-8 h-[60vh] overflow-hidden md:h-[70vh]">

      {/* IMAGEM PRINCIPAL */}
      <img
        src={
          property.thumbnailUrl ||
          FALLBACK_IMAGE
        }
        alt={property.title}
        className="absolute inset-0 h-full w-full object-cover"
        fetchPriority="high"
      />

      {/* GRADIENTES */}
      <div className="absolute inset-0 bg-linear-to-r from-slate-950 via-slate-950/60 to-transparent" />

      <div className="absolute inset-0 bg-linear-to-t from-slate-950 via-transparent to-transparent" />

      {/* INFORMAÇÃO */}
      <div className="relative flex h-full items-end px-6 pb-12 md:px-12">

        <div className="max-w-lg">

          {/* DESTAQUE */}
          <span className="mb-4 inline-block rounded-full bg-orange-500 px-3 py-1 text-[10px] font-bold tracking-widest text-white uppercase">
            Destaque
          </span>

          {/* TÍTULO */}
          <h1 className="mb-3 text-3xl leading-tight font-black text-white md:text-4xl">
            {property.title}
          </h1>

          {/* LOCALIZAÇÃO */}
          <p className="mb-2 text-sm text-slate-300">
            {property.address?.city &&
              `${property.address.city} · `}

            {property.status ?? ""}
          </p>

          {/* PREÇO */}
          <p className="mb-6 text-2xl font-black text-orange-500">
            {formatPrice(property.price)}
          </p>

          {/* AÇÕES */}
          <div className="flex flex-wrap items-center gap-3">

            {/* VÍDEO */}
            {property.hasVideo && (
              <button
                type="button"
                onClick={() =>
                  onPlayVideo(property)
                }
                className="flex items-center gap-2 rounded-xl bg-white px-5 py-2.5 text-sm font-bold text-slate-900 transition-all hover:bg-orange-500 hover:text-white"
              >
                <svg
                  className="ml-0.5 h-4 w-4 fill-current"
                  viewBox="0 0 24 24"
                  aria-hidden="true"
                >
                  <path d="M8 5v14l11-7z" />
                </svg>

                Ver apresentação
              </button>
            )}

            {/* DETALHES */}
            <Link
              to={`/imoveis/${property.realEstateId}`}
              className="rounded-xl border border-white/30 bg-white/20 px-5 py-2.5 text-sm font-semibold text-white transition-all hover:bg-white/30"
            >
              Ver detalhes
            </Link>

            {/* SITE EXTERNO */}
            {property.externalSourceUrl && (
              <a
                href={
                  property.externalSourceUrl
                }
                target="_blank"
                rel="noopener noreferrer"
                className="rounded-xl border border-white/30 bg-white/20 px-5 py-2.5 text-sm font-semibold text-white transition-all hover:bg-white/30"
              >
                Ver no site
              </a>
            )}
          </div>
        </div>
      </div>
    </section>
  );
}

// ==========================================
// CENTER MESSAGE
// ==========================================

/**
 * Apresenta mensagens de erro
 * ou ausência de resultados.
 */
function CenterMessage({
  children,
}: CenterMessageProps) {
  return (
    <div className="flex min-h-[60vh] items-center justify-center px-6">
      <div className="max-w-md rounded-2xl border border-white/10 bg-white/5 p-10 text-center text-sm text-slate-300">
        {children}
      </div>
    </div>
  );
}

// ==========================================
// PROPERTIES PAGE
// ==========================================

export default function Properties() {
  // ========================================
  // PARÂMETROS DA PESQUISA
  // ========================================

  const [searchParams] =
    useSearchParams();

  const search =
    searchParams.get("search")?.trim() ?? "";

  // ========================================
  // ESTADOS
  // ========================================

  const [properties, setProperties] =
    useState<Property[]>([]);

  const [loading, setLoading] =
    useState<boolean>(true);

  const [error, setError] =
    useState<string>("");

  const [
    activeVideoProperty,
    setActiveVideoProperty,
  ] = useState<Property | null>(null);

  // ========================================
  // CARREGAR IMÓVEIS
  // ========================================

  useEffect(() => {
    let mounted = true;

    async function loadProperties(): Promise<void> {
      setLoading(true);
      setError("");

      try {
        const data: unknown =
          await getPropertiesWithPreview();

        if (!mounted) {
          return;
        }

        setProperties(
          normalizeProperties(data)
        );
      } catch (err: unknown) {
        if (!mounted) {
          return;
        }

        console.error(
          "Erro ao carregar imóveis:",
          err
        );

        setError(
          "Não foi possível carregar os imóveis. Tente novamente mais tarde."
        );

        setProperties([]);
      } finally {
        if (mounted) {
          setLoading(false);
        }
      }
    }

    void loadProperties();

    return () => {
      mounted = false;
    };
  }, []);

  // ========================================
  // FILTRAR POR PESQUISA
  // ========================================

  const filteredProperties = useMemo(
    () =>
      properties.filter((property) =>
        matchesSearch(property, search)
      ),
    [properties, search]
  );

  // ========================================
  // ORGANIZAR IMÓVEIS
  // ========================================

  const featured =
    filteredProperties.find(
      (property) => property.isFeatured
    ) ?? filteredProperties[0];

  const withVideo =
    filteredProperties.filter(
      (property) => property.hasVideo
    );

  const available =
    filteredProperties.filter(
      (property) =>
        property.status === "Available" ||
        property.status === "Disponível"
    );

  const apartments =
    filteredProperties.filter((property) =>
      property.realEstateType?.typeName
        ?.toLowerCase()
        .includes("apartamento")
    );

  const houses =
    filteredProperties.filter((property) =>
      property.realEstateType?.typeName
        ?.toLowerCase()
        .includes("moradia")
    );

  const others =
    filteredProperties.filter((property) => {
      const typeName =
        property.realEstateType?.typeName
          ?.toLowerCase() ?? "";

      return (
        !typeName.includes("apartamento") &&
        !typeName.includes("moradia")
      );
    });

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="min-h-screen bg-slate-950">

      {/* =====================================
          CARREGAMENTO
         ===================================== */}

      {loading && (
        <div
          role="status"
          aria-label="A carregar imóveis"
          className="flex min-h-[70vh] items-center justify-center"
        >
          <div className="h-8 w-8 animate-spin rounded-full border-2 border-orange-500 border-t-transparent" />
        </div>
      )}

      {/* =====================================
          ERRO
         ===================================== */}

      {!loading && error && (
        <CenterMessage>
          <p
            role="alert"
            className="text-red-400"
          >
            {error}
          </p>
        </CenterMessage>
      )}

      {/* =====================================
          SEM IMÓVEIS
         ===================================== */}

      {!loading &&
        !error &&
        filteredProperties.length === 0 && (
          <CenterMessage>

            <p className="mb-2 font-semibold text-white">
              {search
                ? "Nenhum imóvel corresponde à pesquisa"
                : "Ainda não há imóveis disponíveis"}
            </p>

            {search ? (
              <>
                <p className="mb-4 text-slate-400">
                  Não foram encontrados imóveis
                  para «{search}».
                </p>

                <Link
                  to="/imoveis"
                  className="font-semibold text-orange-400 hover:text-orange-300"
                >
                  Ver todos os imóveis
                </Link>
              </>
            ) : (
              <p className="text-slate-500">
                Volte brevemente — novas
                angariações são adicionadas
                regularmente.
              </p>
            )}
          </CenterMessage>
        )}

      {/* =====================================
          LISTAGEM DE IMÓVEIS
         ===================================== */}

      {!loading &&
        !error &&
        filteredProperties.length > 0 && (
          <>

            {/* RESULTADOS DA PESQUISA */}
            {search && (
              <div className="px-6 pt-8 md:px-12">
                <p className="text-sm text-slate-400">
                  {filteredProperties.length}{" "}
                  {filteredProperties.length === 1
                    ? "imóvel encontrado"
                    : "imóveis encontrados"}{" "}
                  para{" "}
                  <strong className="text-white">
                    {search}
                  </strong>
                </p>
              </div>
            )}

            {/* IMÓVEL EM DESTAQUE */}
            {featured && (
              <HeroProperty
                property={featured}
                onPlayVideo={
                  setActiveVideoProperty
                }
              />
            )}

            {/* IMÓVEIS COM VÍDEO */}
            <CategoryRow
              title="🎬 Com vídeo de apresentação"
              properties={withVideo}
            />

            {/* DISPONÍVEIS */}
            <CategoryRow
              title="✅ Disponíveis agora"
              properties={available}
            />

            {/* APARTAMENTOS */}
            <CategoryRow
              title="🏢 Apartamentos"
              properties={apartments}
            />

            {/* MORADIAS */}
            <CategoryRow
              title="🏡 Moradias"
              properties={houses}
            />

            {/* OUTROS */}
            <CategoryRow
              title="📦 Outros imóveis"
              properties={others}
            />

            {/* TODOS OS IMÓVEIS */}
            <section className="px-6 pb-16 md:px-12">

              <h2 className="mb-6 text-lg font-bold text-white md:text-xl">
                {search
                  ? "Resultados da pesquisa"
                  : "Todos os imóveis"}
              </h2>

              <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">
                {filteredProperties.map(
                  (property) => (
                    <PropertyCard
                      key={property.realEstateId}
                      property={property}
                    />
                  )
                )}
              </div>
            </section>
          </>
        )}

      {/* =====================================
          MODAL DO VÍDEO
         ===================================== */}

      {activeVideoProperty && (
        <VideoModal
          property={activeVideoProperty}
          onClose={() =>
            setActiveVideoProperty(null)
          }
        />
      )}
    </div>
  );
}
