import {
  useCallback,
  useEffect,
  useState,
} from "react";

import type { FormEvent } from "react";

import {
  Link,
  useNavigate,
  useParams,
} from "react-router-dom";

import { useAuth } from "../../auth/hooks/useAuth";

import {
  getPropertyById,
  getPropertyMedia,
  getPropertyCategories,
  getPropertyComments,
  addPropertyComment,
  requestPropertyInformation,
  scheduleVisit,
} from "../services/realEstateService";

import {
  getAverageRating,
  getUserRating,
  addOrUpdateRating,
} from "../../ratings/services/ratingsService";

import {
  getUserFavorites,
  toggleFavorite,
} from "../../favorites/services/favoritesService";

// ==========================================
// TIPOS
// ==========================================

interface PropertyPrice {
  amount?: number | null;
  currency?: string | null;
}

interface PropertyAddress {
  street?: string | null;
  city?: string | null;
}

interface PropertyCity {
  cityName?: string | null;
}

interface PropertyTypeInfo {
  typeName?: string | null;
}

interface PropertyConsultant {
  fullName?: string | null;
}

interface Property {
  realEstateId: number;
  title: string;
  description?: string | null;
  thumbnailUrl?: string | null;
  status?: string | null;
  price?: PropertyPrice | null;
  address?: PropertyAddress | null;
  city?: PropertyCity | null;
  realEstateType?: PropertyTypeInfo | null;
  consultant?: PropertyConsultant | null;
  externalSourceUrl?: string | null;
}

interface PropertyMedia {
  mediaId?: number;
  mediaUrl: string;
  mediaType: string;
}

interface PropertyCategory {
  categoriesId: number;
  categoryName: string;
}

interface PropertyComment {
  commentsId: number;
  userId: number;
  commentText: string;
  createdAt?: string | null;
  isEdited?: boolean;
  users?: {
    fullName?: string | null;
    userName?: string | null;
  } | null;
}

interface InformationForm {
  clientName: string;
  email: string;
  phone: string;
  message: string;
}

type FeedbackType = "success" | "error" | "";

interface Feedback {
  message: string;
  type: FeedbackType;
}

type VideoEmbed =
  | { type: "youtube"; id: string }
  | { type: "vimeo"; id: string }
  | { type: "direct"; url: string };

// ==========================================
// CONSTANTES
// ==========================================

const FALLBACK_IMAGE =
  "https://images.unsplash.com/photo-1560518883-ce09059eeffa?auto=format&fit=crop&w=1600&q=80";

const EMPTY_FEEDBACK: Feedback = {
  message: "",
  type: "",
};

const INITIAL_INFO_FORM: InformationForm = {
  clientName: "",
  email: "",
  phone: "",
  message: "",
};

// ==========================================
// FUNÇÕES AUXILIARES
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

function isProperty(
  value: unknown
): value is Property {
  return (
    isRecord(value) &&
    typeof value.realEstateId === "number" &&
    typeof value.title === "string"
  );
}

function isMedia(
  value: unknown
): value is PropertyMedia {
  return (
    isRecord(value) &&
    typeof value.mediaUrl === "string" &&
    typeof value.mediaType === "string"
  );
}

function isCategory(
  value: unknown
): value is PropertyCategory {
  return (
    isRecord(value) &&
    typeof value.categoriesId === "number" &&
    typeof value.categoryName === "string"
  );
}

function isComment(
  value: unknown
): value is PropertyComment {
  return (
    isRecord(value) &&
    typeof value.commentsId === "number" &&
    typeof value.userId === "number" &&
    typeof value.commentText === "string"
  );
}

function toArray<T>(
  data: unknown,
  guard: (value: unknown) => value is T
): T[] {
  const items = Array.isArray(data)
    ? data
    : isRecord(data) &&
        Array.isArray(data.value)
      ? data.value
      : [];

  return items.filter(guard);
}

function formatPrice(
  amount?: number | null,
  currency = "EUR"
): string {
  if (
    amount == null ||
    !Number.isFinite(amount)
  ) {
    return "Preço sob consulta";
  }

  try {
    return new Intl.NumberFormat("pt-PT", {
      style: "currency",
      currency,
      maximumFractionDigits: 0,
    }).format(amount);
  } catch {
    return `${amount} ${currency}`;
  }
}

function formatDate(
  value?: string | null
): string {
  if (!value) return "";

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return "";
  }

  return date.toLocaleDateString("pt-PT");
}

function getErrorMessage(
  error: unknown,
  fallback: string
): string {
  if (error instanceof Error) {
    return error.message || fallback;
  }

  if (isRecord(error)) {
    const response = error.response;

    if (isRecord(response)) {
      const data = response.data;

      if (typeof data === "string") {
        return data;
      }

      if (
        isRecord(data) &&
        typeof data.message === "string"
      ) {
        return data.message;
      }
    }
  }

  return fallback;
}

function getVideoEmbed(
  url?: string | null
): VideoEmbed | null {
  if (!url) return null;

  const youtube = url.match(
    /(?:youtu\.be\/|youtube\.com\/(?:watch\?v=|embed\/|shorts\/))([^&?/\s]+)/
  );

  if (youtube?.[1]) {
    return {
      type: "youtube",
      id: youtube[1],
    };
  }

  const vimeo = url.match(
    /vimeo\.com\/(\d+)/
  );

  if (vimeo?.[1]) {
    return {
      type: "vimeo",
      id: vimeo[1],
    };
  }

  if (/\.(mp4|webm|ogg)(\?|$)/i.test(url)) {
    return {
      type: "direct",
      url,
    };
  }

  return null;
}

function StarIcon({
  filled,
}: {
  filled: boolean;
}) {
  return (
    <svg
      className={`h-5 w-5 ${
        filled
          ? "fill-accent text-accent"
          : "fill-none text-primary/30"
      }`}
      viewBox="0 0 24 24"
      stroke="currentColor"
      strokeWidth="1.5"
      aria-hidden="true"
    >
      <path
        strokeLinecap="round"
        strokeLinejoin="round"
        d="M11.48 3.499a.562.562 0 011.04 0l2.125 5.111a.563.563 0 00.475.345l5.518.442c.499.04.701.663.321.988l-4.204 3.602a.563.563 0 00-.182.557l1.285 5.385a.562.562 0 01-.84.61l-4.725-2.885a.563.563 0 00-.586 0L6.982 20.54a.562.562 0 01-.84-.61l1.285-5.386a.562.562 0 00-.182-.557l-4.204-3.602a.563.563 0 01.321-.988l5.518-.442a.563.563 0 00.475-.345L11.48 3.5z"
      />
    </svg>
  );
}

function FeedbackMessage({
  feedback,
}: {
  feedback: Feedback;
}) {
  if (!feedback.message) return null;

  return (
    <p
      role={
        feedback.type === "error"
          ? "alert"
          : "status"
      }
      className={`text-xs ${
        feedback.type === "error"
          ? "text-red-400"
          : "text-emerald-400"
      }`}
    >
      {feedback.message}
    </p>
  );
}

// ==========================================
// PROPERTY DETAIL
// ==========================================

export default function PropertyDetail() {
  const { id } = useParams<{
    id: string;
  }>();

  const navigate = useNavigate();

  const { user, token } = useAuth();

  const propertyId = id ? Number(id) : NaN;

  const validId =
    Number.isSafeInteger(propertyId) &&
    propertyId > 0;

  const userId = user?.userId;

  // ========================================
  // ESTADOS - IMÓVEL
  // ========================================

  const [property, setProperty] =
    useState<Property | null>(null);

  const [media, setMedia] =
    useState<PropertyMedia[]>([]);

  const [categories, setCategories] =
    useState<PropertyCategory[]>([]);

  const [comments, setComments] =
    useState<PropertyComment[]>([]);

  const [activeMedia, setActiveMedia] =
    useState<number>(0);

  const [loading, setLoading] =
    useState<boolean>(true);

  const [error, setError] =
    useState<string>("");

  // ========================================
  // ESTADOS - AVALIAÇÕES
  // ========================================

  const [avgRating, setAvgRating] =
    useState<number>(0);

  const [userRating, setUserRating] =
    useState<number>(0);

  const [hoverStar, setHoverStar] =
    useState<number>(0);

  const [
    ratingSubmitting,
    setRatingSubmitting,
  ] = useState<boolean>(false);

  const [ratingError, setRatingError] =
    useState<string>("");

  // ========================================
  // ESTADOS - FAVORITOS
  // ========================================

  const [isFavorite, setIsFavorite] =
    useState<boolean>(false);

  const [
    favoriteLoading,
    setFavoriteLoading,
  ] = useState<boolean>(false);

  const [favoriteError, setFavoriteError] =
    useState<string>("");

  // ========================================
  // ESTADOS - COMENTÁRIOS
  // ========================================

  const [newComment, setNewComment] =
    useState<string>("");

  const [
    commentSubmitting,
    setCommentSubmitting,
  ] = useState<boolean>(false);

  const [
    commentFeedback,
    setCommentFeedback,
  ] = useState<string>("");

  // ========================================
  // ESTADOS - INFORMAÇÕES
  // ========================================

  const [infoForm, setInfoForm] =
    useState<InformationForm>({
      ...INITIAL_INFO_FORM,
    });

  const [
    infoSubmitting,
    setInfoSubmitting,
  ] = useState<boolean>(false);

  const [infoFeedback, setInfoFeedback] =
    useState<Feedback>({
      ...EMPTY_FEEDBACK,
    });

  // ========================================
  // ESTADOS - VISITAS
  // ========================================

  const [visitDate, setVisitDate] =
    useState<string>("");

  const [
    visitSubmitting,
    setVisitSubmitting,
  ] = useState<boolean>(false);

  const [visitFeedback, setVisitFeedback] =
    useState<Feedback>({
      ...EMPTY_FEEDBACK,
    });

  // ========================================
  // ATUALIZAR COMENTÁRIOS
  // ========================================

  const refreshComments = useCallback(
    async (): Promise<void> => {
      if (!validId) return;

      try {
        const data: unknown =
          await getPropertyComments(
            propertyId
          );

        setComments(
          toArray(data, isComment)
        );
      } catch (err: unknown) {
        console.error(
          "Erro ao atualizar comentários:",
          err
        );
      }
    },
    [propertyId, validId]
  );

  // ========================================
  // CARREGAR DADOS PÚBLICOS
  // ========================================

  useEffect(() => {
    if (!validId) return;

    let mounted = true;

    async function load(): Promise<void> {
      setLoading(true);
      setError("");

      try {
        const [
          propertyData,
          mediaData,
          categoryData,
          commentsData,
          averageData,
        ] = await Promise.all([
          getPropertyById(propertyId),

          getPropertyMedia(propertyId)
            .catch(() => []),

          getPropertyCategories(propertyId)
            .catch(() => []),

          getPropertyComments(propertyId)
            .catch(() => []),

          getAverageRating(propertyId)
            .catch(() => null),
        ]);

        if (!mounted) return;

        if (!isProperty(propertyData)) {
          throw new Error(
            "A API devolveu dados inválidos para este imóvel."
          );
        }

        setProperty(propertyData);

        setMedia(
          toArray(mediaData, isMedia)
        );

        setCategories(
          toArray(categoryData, isCategory)
        );

        setComments(
          toArray(commentsData, isComment)
        );

        const average: unknown =
          averageData;

        setAvgRating(
          isRecord(average) &&
            typeof average.average === "number"
            ? average.average
            : 0
        );

        setActiveMedia(0);
      } catch (err: unknown) {
        if (!mounted) return;

        console.error(
          "Erro ao carregar imóvel:",
          err
        );

        setError(
          "Não foi possível carregar este imóvel. Pode ter sido removido."
        );
      } finally {
        if (mounted) {
          setLoading(false);
        }
      }
    }

    void load();

    return () => {
      mounted = false;
    };
  }, [propertyId, validId]);

  // ========================================
  // DADOS DO UTILIZADOR
  // ========================================

  useEffect(() => {
    let mounted = true;

    async function syncUserData(): Promise<void> {
      if (
        !validId ||
        userId == null ||
        !token
      ) {
        if (mounted) {
          setUserRating(0);
          setIsFavorite(false);
        }

        return;
      }

      try {
        const [ratingData, favoritesData] =
          await Promise.all([
            getUserRating(
              propertyId,
              userId
            ).catch(() => null),

            getUserFavorites(
              userId
            ).catch(() => []),
          ]);

        if (!mounted) return;

        const rating: unknown =
          ratingData;

        let value = 0;

        if (isRecord(rating)) {
          if (
            isRecord(rating.ratingValue) &&
            typeof rating.ratingValue.value ===
              "number"
          ) {
            value =
              rating.ratingValue.value;
          } else if (
            typeof rating.value === "number"
          ) {
            value = rating.value;
          }
        }

        setUserRating(value);

        const favorites: unknown =
          favoritesData;

        setIsFavorite(
          Array.isArray(favorites) &&
            favorites.some(
              (favorite: unknown) =>
                isRecord(favorite) &&
                Number(
                  favorite.realEstateId
                ) === propertyId
            )
        );
      } catch (err: unknown) {
        console.error(
          "Erro ao consultar dados do utilizador:",
          err
        );
      }
    }

    void syncUserData();

    return () => {
      mounted = false;
    };
  }, [propertyId, validId, userId, token]);

  // ========================================
  // ALTERNAR FAVORITO
  // ========================================

  const handleToggleFavorite =
    async (): Promise<void> => {
      if (userId == null || !token) {
        void navigate("/login");
        return;
      }

      if (!validId || favoriteLoading) {
        return;
      }

      setFavoriteLoading(true);
      setFavoriteError("");

      try {
        const result: unknown =
          await toggleFavorite(propertyId);

        if (
          isRecord(result) &&
          typeof result.isFavorite === "boolean"
        ) {
          setIsFavorite(
            result.isFavorite
          );
        } else {
          // Apenas consulta novamente o estado
          // quando o endpoint não o devolve.
          const favorites: unknown =
            await getUserFavorites(userId);

          setIsFavorite(
            Array.isArray(favorites) &&
              favorites.some(
                (favorite: unknown) =>
                  isRecord(favorite) &&
                  Number(
                    favorite.realEstateId
                  ) === propertyId
              )
          );
        }
      } catch (err: unknown) {
        setFavoriteError(
          getErrorMessage(
            err,
            "Não foi possível atualizar os favoritos."
          )
        );
      } finally {
        setFavoriteLoading(false);
      }
    };

  // ========================================
  // AVALIAR IMÓVEL
  // ========================================

  const handleRate = async (
    stars: number
  ): Promise<void> => {
    if (userId == null || !token) {
      void navigate("/login");
      return;
    }

    if (
      !validId ||
      ratingSubmitting ||
      stars < 1 ||
      stars > 5
    ) {
      return;
    }

    setRatingSubmitting(true);
    setRatingError("");

    try {
      await addOrUpdateRating(
        propertyId,
        stars
      );

      setUserRating(stars);

      const data: unknown =
        await getAverageRating(propertyId);

      if (
        isRecord(data) &&
        typeof data.average === "number"
      ) {
        setAvgRating(data.average);
      }
    } catch (err: unknown) {
      setRatingError(
        getErrorMessage(
          err,
          "Não foi possível guardar a avaliação."
        )
      );
    } finally {
      setRatingSubmitting(false);
    }
  };

  // ========================================
  // PUBLICAR COMENTÁRIO
  // ========================================

  const handleCommentSubmit = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (userId == null || !token) {
      void navigate("/login");
      return;
    }

    if (
      !validId ||
      !newComment.trim() ||
      commentSubmitting
    ) {
      return;
    }

    setCommentSubmitting(true);
    setCommentFeedback("");

    try {
      await addPropertyComment(
        propertyId,
        newComment.trim()
      );

      setNewComment("");
      await refreshComments();

      setCommentFeedback(
        "Comentário publicado."
      );
    } catch (err: unknown) {
      setCommentFeedback(
        getErrorMessage(
          err,
          "Erro ao publicar comentário."
        )
      );
    } finally {
      setCommentSubmitting(false);
    }
  };

  // ========================================
  // PEDIR INFORMAÇÃO
  // ========================================

  const handleInfoSubmit = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (!validId || infoSubmitting) {
      return;
    }

    // Validar campos obrigatórios.
    if (
      !infoForm.clientName.trim() ||
      !infoForm.email.trim() ||
      !infoForm.phone.trim() ||
      !infoForm.message.trim()
    ) {
      setInfoFeedback({
        message: "Preencha todos os campos obrigatórios.",
        type: "error",
      });

      return;
    }

    setInfoSubmitting(true);
    setInfoFeedback({ ...EMPTY_FEEDBACK });

    try {
      const response = await requestPropertyInformation(
        propertyId,
        {
          clientName: infoForm.clientName.trim(),
          email: infoForm.email.trim(),
          phone: infoForm.phone.trim(),
          message: infoForm.message.trim(),
        }
      );

      setInfoFeedback({
        message:
          response.message ||
          "Pedido enviado com sucesso. O consultor entrará em contacto consigo.",
        type: "success",
      });

      setInfoForm({ ...INITIAL_INFO_FORM });

    } catch (err: unknown) {
      setInfoFeedback({
        message: getErrorMessage(
          err,
          "Não foi possível enviar o pedido."
        ),
        type: "error",
      });
    } finally {
      setInfoSubmitting(false);
    }
  };

  // ========================================
  // PEDIR VISITA
  // ========================================

  const handleVisitSubmit = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (userId == null || !token) {
      void navigate("/login");
      return;
    }

    if (
      !validId ||
      !visitDate ||
      visitSubmitting
    ) {
      return;
    }

    const preferredDate =
      new Date(visitDate);

    if (
      Number.isNaN(
        preferredDate.getTime()
      ) ||
      preferredDate <= new Date()
    ) {
      setVisitFeedback({
        message:
          "Escolha uma data futura válida.",
        type: "error",
      });
      return;
    }

    setVisitSubmitting(true);
    setVisitFeedback({
      ...EMPTY_FEEDBACK,
    });

    try {
      await scheduleVisit(
        propertyId,
        preferredDate.toISOString()
      );

      setVisitFeedback({
        message:
          "Pedido de visita enviado. Aguarde a confirmação do consultor.",
        type: "success",
      });

      setVisitDate("");
    } catch (err: unknown) {
      setVisitFeedback({
        message: getErrorMessage(
          err,
          "Erro ao solicitar a visita."
        ),
        type: "error",
      });
    } finally {
      setVisitSubmitting(false);
    }
  };

  // ========================================
  // ID INVÁLIDO
  // ========================================

  if (!validId) {
    return (
      <div className="flex min-h-screen items-center justify-center bg-slate-950 px-6 text-white">
        <div className="text-center">
          <h1 className="mb-4 text-2xl font-bold">
            Imóvel inválido
          </h1>

          <Link
            to="/imoveis"
            className="text-orange-400"
          >
            ← Voltar aos imóveis
          </Link>
        </div>
      </div>
    );
  }

  // ========================================
  // CARREGAMENTO
  // ========================================

  if (loading) {
    return (
      <div
        role="status"
        aria-label="A carregar imóvel"
        className="flex min-h-screen items-center justify-center bg-slate-950"
      >
        <div className="h-8 w-8 animate-spin rounded-full border-2 border-orange-500 border-t-transparent" />
      </div>
    );
  }

  // ========================================
  // ERRO
  // ========================================

  if (error || !property) {
    return (
      <div className="flex min-h-screen items-center justify-center bg-slate-950 px-6">
        <div className="max-w-md rounded-2xl border border-red-500/30 bg-red-500/10 p-8 text-center text-red-400">
          <p role="alert" className="mb-4">
            {error || "Imóvel não encontrado."}
          </p>

          <Link
            to="/imoveis"
            className="text-sm text-white underline"
          >
            ← Voltar aos imóveis
          </Link>
        </div>
      </div>
    );
  }

  // ========================================
  // MEDIA ATIVO
  // ========================================

  const activeItem = media[activeMedia];

  const activeEmbed =
    activeItem?.mediaType.toLowerCase() ===
    "video"
      ? getVideoEmbed(
          activeItem.mediaUrl
        )
      : null;

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="min-h-screen bg-background text-primary">

      {/* =====================================
          BREADCRUMB
         ===================================== */}

      <div className="px-6 pt-4 md:px-12">
        <Link
          to="/imoveis"
          className="inline-flex items-center gap-1 text-sm text-slate-500 transition-colors hover:text-white"
        >
          <span aria-hidden="true">←</span>
          Todos os imóveis
        </Link>
      </div>

      {/* =====================================
          GALERIA
         ===================================== */}

      <div className="px-6 pt-4 md:px-12">
        <div className="relative aspect-video overflow-hidden rounded-2xl border border-primary/10 bg-primary md:aspect-21/9">

          {/* YOUTUBE */}
          {activeEmbed?.type ===
            "youtube" && (
            <iframe
              title="Vídeo do imóvel"
              src={`https://www.youtube.com/embed/${activeEmbed.id}?rel=0`}
              className="h-full w-full"
              allow="autoplay; fullscreen"
              allowFullScreen
            />
          )}

          {/* VIMEO */}
          {activeEmbed?.type ===
            "vimeo" && (
            <iframe
              title="Vídeo do imóvel"
              src={`https://player.vimeo.com/video/${activeEmbed.id}`}
              className="h-full w-full"
              allow="autoplay; fullscreen"
              allowFullScreen
            />
          )}

          {/* VÍDEO DIRETO */}
          {activeEmbed?.type ===
            "direct" && (
            <video
              src={activeEmbed.url}
              className="h-full w-full object-cover"
              controls
              autoPlay
            />
          )}

          {/* IMAGEM */}
          {!activeEmbed && (
            <img
              src={
                activeItem?.mediaType.toLowerCase() ===
                "image"
                  ? activeItem.mediaUrl
                  : property.thumbnailUrl ||
                    FALLBACK_IMAGE
              }
              alt={property.title}
              className="h-full w-full object-cover"
            />
          )}

          {/* ESTADO */}
          {property.status && (
            <span className="absolute top-4 left-4 rounded-lg bg-slate-950/80 px-3 py-1.5 text-xs font-semibold text-white backdrop-blur-md">
              {property.status}
            </span>
          )}
        </div>

        {/* MINIATURAS */}
        {media.length > 1 && (
          <div className="mt-3 flex gap-2 overflow-x-auto pb-1">
            {media.map((item, index) => (
              <button
                key={
                  item.mediaId ?? index
                }
                type="button"
                onClick={() =>
                  setActiveMedia(index)
                }
                aria-label={`Mostrar media ${index + 1}`}
                aria-pressed={
                  index === activeMedia
                }
                className={`relative h-14 w-20 shrink-0 overflow-hidden rounded-lg border-2 transition-all ${
                  index === activeMedia
                    ? "border-orange-500"
                    : "border-transparent opacity-70 hover:opacity-100"
                }`}
              >
                {item.mediaType.toLowerCase() ===
                "video" ? (
                  <div className="flex h-full w-full items-center justify-center bg-slate-800">
                    <svg
                      className="h-4 w-4 fill-current text-white"
                      viewBox="0 0 24 24"
                      aria-hidden="true"
                    >
                      <path d="M8 5v14l11-7z" />
                    </svg>
                  </div>
                ) : (
                  <img
                    src={item.mediaUrl}
                    alt=""
                    className="h-full w-full object-cover"
                  />
                )}
              </button>
            ))}
          </div>
        )}
      </div>

      {/* =====================================
          CONTEÚDO PRINCIPAL
         ===================================== */}

      <div className="mx-auto grid max-w-7xl grid-cols-1 gap-10 px-6 py-10 md:px-12 lg:grid-cols-3">

        {/* ===================================
            COLUNA PRINCIPAL
           =================================== */}

        <div className="space-y-8 lg:col-span-2">

          {/* CABEÇALHO */}
          <div>
            <div className="mb-3 flex flex-wrap items-center gap-2">

              {property.realEstateType
                ?.typeName && (
                <span className="rounded-full border border-orange-500/20 bg-orange-500/10 px-2.5 py-1 text-xs font-semibold text-orange-400">
                  {
                    property.realEstateType
                      .typeName
                  }
                </span>
              )}

              {categories.map((category) => (
                <span
                  key={category.categoriesId}
                  className="rounded-full border border-white/10 bg-white/5 px-2.5 py-1 text-xs font-medium text-slate-300"
                >
                  {category.categoryName}
                </span>
              ))}
            </div>

            <h1 className="mb-2 text-3xl leading-tight font-black md:text-4xl">
              {property.title}
            </h1>

            <p className="flex items-center gap-1.5 text-sm text-slate-400">
              <span aria-hidden="true">📍</span>

              {property.address?.street &&
                `${property.address.street}, `}

              {property.city?.cityName ||
                property.address?.city ||
                "Localização não disponível"}
            </p>

            {/* AVALIAÇÕES */}
            <div className="mt-4 flex flex-wrap items-center gap-3">
              <div className="flex items-center gap-0.5">
                {[1, 2, 3, 4, 5].map(
                  (star) => (
                    <button
                      key={star}
                      type="button"
                      disabled={
                        ratingSubmitting
                      }
                      onMouseEnter={() =>
                        setHoverStar(star)
                      }
                      onMouseLeave={() =>
                        setHoverStar(0)
                      }
                      onClick={() =>
                        void handleRate(star)
                      }
                      aria-label={`Avaliar com ${star} estrelas`}
                      title={
                        user
                          ? "Avaliar este imóvel"
                          : "Inicie sessão para avaliar"
                      }
                    >
                      <StarIcon
                        filled={
                          star <=
                          (hoverStar ||
                            userRating)
                        }
                      />
                    </button>
                  )
                )}
              </div>

              <span className="text-sm text-slate-500">
                {avgRating > 0
                  ? `${avgRating.toFixed(1)} de média`
                  : "Sem avaliações ainda"}
              </span>
            </div>

            {ratingError && (
              <p
                role="alert"
                className="mt-2 text-xs text-red-400"
              >
                {ratingError}
              </p>
            )}
          </div>

          {/* DESCRIÇÃO */}
          {property.description && (
            <section className="rounded-2xl border border-primary/10 bg-background p-6 shadow-sm">
              <h2 className="mb-3 font-semibold text-primary">
                Sobre o imóvel
              </h2>

              <p className="whitespace-pre-line text-sm leading-relaxed text-primary/75">
                {property.description}
              </p>
            </section>
          )}

          {/* LINK ORIGINAL */}
          {property.externalSourceUrl && (
            <a
              href={property.externalSourceUrl}
              target="_blank"
              rel="noopener noreferrer"
              className="inline-flex items-center gap-2 text-sm text-slate-400 transition-colors hover:text-white"
            >
              <span aria-hidden="true">
                ↗
              </span>
              Ver anúncio original
            </a>
          )}

          {/* =================================
              COMENTÁRIOS
             ================================= */}

          <section className="rounded-2xl border border-white/10 bg-slate-900 p-6">
            <h2 className="mb-4 font-semibold text-white">
              Comentários ({comments.length})
            </h2>

            {user ? (
              <form
                onSubmit={(event) =>
                  void handleCommentSubmit(
                    event
                  )
                }
                className="mb-6 space-y-2"
              >
                <textarea
                  id="property-comment"
                  value={newComment}
                  onChange={(event) =>
                    setNewComment(event.target.value)
                  }
                  aria-label="Escrever comentário"
                  placeholder="Escreva a sua pergunta ou comentário sobre este imóvel..."
                  rows={4}
                  maxLength={1000}
                  disabled={commentSubmitting}
                  className="
                    w-full
                    resize-none
                    rounded-xl
                    border
                    border-white/10
                    bg-primary
                    px-4
                    py-3
                    text-sm
                    leading-relaxed
                    text-white
                    placeholder:text-white/40
                    transition-colors
                    focus:border-accent
                    focus:outline-none
                    focus:ring-2
                    focus:ring-accent/20
                    disabled:opacity-50
                  "
                />

                <div className="flex items-center justify-between gap-3">
                  {commentFeedback && (
                    <p
                      role="status"
                      className="text-xs text-slate-400"
                    >
                      {commentFeedback}
                    </p>
                  )}

                  <button
                    type="submit"
                    disabled={
                      commentSubmitting ||
                      !newComment.trim()
                    }
                    className="
                      ml-auto
                      rounded-xl
                      bg-accent
                      px-5
                      py-2.5
                      text-sm
                      font-semibold
                      text-white
                      transition-all
                      hover:brightness-110
                      focus-visible:outline-2
                      focus-visible:outline-offset-2
                      focus-visible:outline-accent
                      disabled:cursor-not-allowed
                      disabled:opacity-50
                    "
                  >
                    {commentSubmitting
                      ? "A publicar..."
                      : "Publicar comentário"}
                  </button>
                </div>
              </form>
            ) : (
              <div className="mb-6 rounded-xl border border-white/10 bg-white/5 p-4 text-sm text-slate-400">
                <Link
                  to="/login"
                  className="font-medium text-orange-400 hover:text-orange-300"
                >
                  Inicie sessão
                </Link>{" "}
                para comentar.
              </div>
            )}

            {comments.length === 0 ? (
              <p className="text-sm text-slate-500">
                Seja o primeiro a comentar
                este imóvel.
              </p>
            ) : (
              <div className="space-y-4">
                {comments.map((comment) => (
                  <article
                    key={comment.commentsId}
                    className="border-t border-white/5 pt-4 first:border-0 first:pt-0"
                  >
                    <div className="mb-1 flex flex-wrap items-center justify-between gap-2">

                      <span className="text-sm font-semibold text-white">
                        {comment.users?.fullName ||
                          comment.users?.userName ||
                          `Utilizador #${comment.userId}`}
                      </span>

                      <span className="text-xs text-slate-500">
                        {formatDate(
                          comment.createdAt
                        )}
                        {comment.isEdited
                          ? " · editado"
                          : ""}
                      </span>
                    </div>

                    <p className="text-sm text-slate-300">
                      {comment.commentText}
                    </p>
                  </article>
                ))}
              </div>
            )}
          </section>
        </div>

        {/* ===================================
            SIDEBAR
           =================================== */}

        <aside className="space-y-4 self-start lg:sticky lg:top-24">

          {/* PREÇO E FAVORITOS */}
          <section className="rounded-2xl border border-white/10 bg-slate-900 p-6">

            <p className="mb-1 text-3xl font-black text-accent">
              {formatPrice(
                property.price?.amount,
                property.price?.currency ??
                  "EUR"
              )}
            </p>

            {property.consultant?.fullName && (
              <p className="text-xs text-slate-500">
                Consultor:{" "}
                {property.consultant.fullName}
              </p>
            )}

            <button
              type="button"
              onClick={() =>
                void handleToggleFavorite()
              }
              disabled={favoriteLoading}
              className={`mt-5 flex w-full items-center justify-center gap-2 rounded-xl border py-2.5 text-sm font-semibold transition-all disabled:opacity-50 ${
                isFavorite
                  ? "border-orange-500/30 bg-orange-500/10 text-orange-400"
                  : "border-white/10 bg-white/5 text-slate-300 hover:border-white/30"
              }`}
            >
              <svg
                className={`h-4 w-4 ${
                  isFavorite
                    ? "fill-current"
                    : ""
                }`}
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

              {favoriteLoading
                ? "A atualizar..."
                : isFavorite
                  ? "Nos favoritos"
                  : "Guardar"}
            </button>

            {favoriteError && (
              <p
                role="alert"
                className="mt-3 text-xs text-red-400"
              >
                {favoriteError}
              </p>
            )}
          </section>

          {/* =================================
              PEDIR INFORMAÇÃO
             ================================= */}

          <section className="rounded-2xl border border-white/10 bg-slate-900 p-6">
            <h3 className="mb-1 text-sm font-semibold text-white">
              Pedir informação
            </h3>

            <p className="mb-4 text-xs text-slate-500">
              Envie a sua questão ao consultor responsável pelo imóvel.
            </p>

            <form
              onSubmit={(event) => void handleInfoSubmit(event)}
              className="space-y-3"
            >
              {/* NOME */}
              <input
                required
                type="text"
                autoComplete="name"
                aria-label="Nome completo"
                placeholder="Nome completo"
                maxLength={150}
                value={infoForm.clientName}
                onChange={(event) =>
                  setInfoForm((current) => ({
                    ...current,
                    clientName: event.target.value,
                  }))
                }
                disabled={infoSubmitting}
                className="w-full rounded-xl border border-white/10 bg-primary px-3 py-2.5 text-sm text-white placeholder:text-white/40 focus:border-accent focus:outline-none disabled:opacity-50"
              />

              {/* EMAIL */}
              <input
                required
                type="email"
                autoComplete="email"
                aria-label="Email"
                placeholder="Email"
                maxLength={254}
                value={infoForm.email}
                onChange={(event) =>
                  setInfoForm((current) => ({
                    ...current,
                    email: event.target.value,
                  }))
                }
                disabled={infoSubmitting}
                className="w-full rounded-xl border border-white/10 bg-primary px-3 py-2.5 text-sm text-white placeholder:text-white/40 focus:border-accent focus:outline-none disabled:opacity-50"
              />

              {/* TELEFONE */}
              <input
                required
                type="tel"
                autoComplete="tel"
                inputMode="tel"
                aria-label="Telefone"
                placeholder="Telefone (ex.: +351 912 345 678)"
                maxLength={25}
                value={infoForm.phone}
                onChange={(event) =>
                  setInfoForm((current) => ({
                    ...current,
                    phone: event.target.value,
                  }))
                }
                disabled={infoSubmitting}
                className="w-full rounded-xl border border-white/10 bg-primary px-3 py-2.5 text-sm text-white placeholder:text-white/40 focus:border-accent focus:outline-none disabled:opacity-50"
              />

              {/* MENSAGEM */}
              <textarea
                required
                rows={4}
                aria-label="Mensagem"
                placeholder="A sua mensagem..."
                maxLength={1000}
                value={infoForm.message}
                onChange={(event) =>
                  setInfoForm((current) => ({
                    ...current,
                    message: event.target.value,
                  }))
                }
                disabled={infoSubmitting}
                className="w-full resize-none rounded-xl border border-white/10 bg-primary px-3 py-2.5 text-sm text-white placeholder:text-white/40 focus:border-accent focus:outline-none disabled:opacity-50"
              />

              {/* FEEDBACK */}
              <FeedbackMessage feedback={infoFeedback} />

              {/* ENVIAR PEDIDO */}
              <button
                type="submit"
                disabled={
                  infoSubmitting ||
                  !infoForm.clientName.trim() ||
                  !infoForm.email.trim() ||
                  !infoForm.phone.trim() ||
                  !infoForm.message.trim()
                }
                className="w-full rounded-xl bg-accent py-2.5 text-sm font-semibold text-white transition-all hover:brightness-110 disabled:cursor-not-allowed disabled:opacity-50"
              >
                {infoSubmitting ? "A enviar..." : "Enviar pedido"}
              </button>
            </form>
          </section>

          {/* =================================
              PEDIR VISITA
             ================================= */}

          <section className="rounded-2xl border border-white/10 bg-slate-900 p-6">

            <h3 className="mb-1 text-sm font-semibold text-white">
              Solicitar visita
            </h3>

            <p className="mb-4 text-xs text-slate-500">
              Escolha a data e hora
              pretendidas. O consultor
              confirmará a disponibilidade.
            </p>

            {user ? (
              <form
                onSubmit={(event) =>
                  void handleVisitSubmit(
                    event
                  )
                }
                className="space-y-3"
              >
                <input
                  required
                  type="datetime-local"
                  aria-label="Data e hora pretendidas"
                  value={visitDate}
                  onChange={(event) =>
                    setVisitDate(
                      event.target.value
                    )
                  }
                  className="w-full rounded-xl border border-primary/15 bg-surface/40 px-3 py-2.5 text-sm text-primary placeholder:text-primary/40 transition-colors focus:border-accent focus:outline-none"
                />

                <FeedbackMessage
                  feedback={visitFeedback}
                />

                <button
                  type="submit"
                  disabled={
                    visitSubmitting ||
                    !visitDate
                  }
                  className="w-full rounded-xl border border-primary/20 bg-surface py-2.5 text-sm font-semibold text-primary transition-all hover:bg-primary hover:text-white disabled:opacity-50"
                >
                  {visitSubmitting
                    ? "A enviar..."
                    : "Solicitar visita"}
                </button>
              </form>
            ) : (
              <Link
                to="/login"
                className="block rounded-xl border border-white/10 bg-white/5 py-2.5 text-center text-sm font-medium text-slate-300 transition-all hover:bg-white/10"
              >
                Inicie sessão para agendar
              </Link>
            )}
          </section>
        </aside>
      </div>
    </div>
  );
}