import {
  useCallback,
  useEffect,
  useRef,
  useState,
} from "react";

import type {
  ChangeEventHandler,
  FormEvent,
  ReactNode,
} from "react";

import { useAuth } from "../../../features/auth/hooks/useAuth";
import { API_BASE_URL as API_BASE } from "../../../config/api";

// ==========================================
// TIPOS
// ==========================================

interface SectionProps {
  title: string;
  children: ReactNode;
}

interface FieldProps {
  label: string;
  type?: string;
  value: string;
  onChange: ChangeEventHandler<HTMLInputElement>;
  placeholder?: string;
  required?: boolean;
  hint?: string;
}

interface SelectOption {
  value: string | number;
  label: string;
}

interface SelectProps {
  label: string;
  value: string;
  onChange: ChangeEventHandler<HTMLSelectElement>;
  options: SelectOption[];
  required?: boolean;
  disabled?: boolean;
}

type FeedbackType = "success" | "error" | "";

interface FeedbackState {
  message: string;
  type: FeedbackType;
}

interface PropertyForm {
  title: string;
  description: string;
  externalReferenceId: string;
  externalSourceUrl: string;
  price: string;
  currency: string;
  street: string;
  number: string;
  city: string;
  postalCode: string;
  country: string;
  complement: string;
  realEstateTypeId: string;
  cityId: string;
  status: string;
  isFeatured: boolean;
  typology: string;
}

interface PendingMedia {
  url: string;
  type: "image" | "video";
  isMain: boolean;
}

interface AdminProperty {
  realEstateId: number;
  consultantId: number;
  realEstateTypeId: number;
  cityId: number;
  title: string;
  description: string | null;
  thumbnailUrl: string | null;
  price: number;
  currency: string;
  status: string;
  isFeatured: boolean;
  createdAt: string;
}

interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNext: boolean;
  hasPrevious: boolean;
}

interface CityResponse {
  cityId: number;
  cityName: string;
}

interface CreatedPropertyResponse {
  realEstateId: number;
}

interface CategoryResponse {
  categoriesId: number;
}

interface UploadResponse {
  url: string;
}

interface CreatePropertyRequest {
  title: string;
  description: string | null;
  price: number;
  currency: string;
  street: string;
  number: string;
  city: string;
  postalCode: string;
  country: string;
  complement: string | null;
  realEstateTypeId: number;
  cityId: number;
  thumbnailUrl: string | null;
  externalSourceUrl: string | null;
  externalReferenceId: string | null;
  isFeatured: boolean;
}

type PropertyStatusFilter =
  | "all"
  | "Available"
  | "Inactive";

// ==========================================
// CONSTANTES
// ==========================================

const PAGE_SIZE = 100;

// ID confirmado na base de dados atual.
// Futuramente será substituído por uma
// permissão devolvida pelo Backend.
const ADMIN_ROLE_ID = 8;

const EMPTY_FORM: PropertyForm = {
  title: "",
  description: "",
  externalReferenceId: "",
  externalSourceUrl: "",
  price: "",
  currency: "EUR",
  street: "",
  number: "",
  city: "",
  postalCode: "",
  country: "Portugal",
  complement: "",
  realEstateTypeId: "",
  cityId: "",
  status: "Inactive",
  isFeatured: false,
  typology: "",
};

const PROPERTY_TYPES: SelectOption[] = [
  { value: 1, label: "Apartamento" },
  { value: 2, label: "Moradia" },
  { value: 3, label: "Terreno" },
  { value: 4, label: "Escritório" },
  { value: 5, label: "Armazém" },
  { value: 6, label: "Garagem" },
  { value: 7, label: "Prédio" },
];

const TYPOLOGY_OPTIONS: SelectOption[] = [
  "T0",
  "T1",
  "T2",
  "T3",
  "T4",
  "T5+",
].map((value) => ({
  value,
  label: value,
}));

const CURRENCY_OPTIONS: SelectOption[] = [
  { value: "EUR", label: "EUR (€)" },
  { value: "USD", label: "USD ($)" },
];

const STATUS_OPTIONS: SelectOption[] = [
  { value: "Inactive", label: "Inativo" },
];

const STATUS_FILTERS: {
  value: PropertyStatusFilter;
  label: string;
}[] = [
  { value: "all", label: "Todos" },
  { value: "Available", label: "Ativos" },
  { value: "Inactive", label: "Inativos" },
];

// ==========================================
// VALIDAÇÃO DAS RESPOSTAS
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

function isAdminProperty(
  value: unknown
): value is AdminProperty {
  if (!isRecord(value)) return false;

  return (
    typeof value.realEstateId === "number" &&
    typeof value.title === "string" &&
    typeof value.price === "number" &&
    typeof value.currency === "string" &&
    typeof value.status === "string"
  );
}

function parsePropertyPage(
  data: unknown
): PagedResult<AdminProperty> {
  if (!isRecord(data)) {
    throw new Error(
      "A API não devolveu uma resposta paginada válida."
    );
  }

  if (
    !Array.isArray(data.items) ||
    typeof data.totalCount !== "number" ||
    typeof data.page !== "number" ||
    typeof data.pageSize !== "number" ||
    data.pageSize <= 0
  ) {
    throw new Error(
      "A estrutura da paginação não corresponde ao Backend."
    );
  }

  const items = data.items;

  if (!items.every(isAdminProperty)) {
    throw new Error(
      "A API devolveu imóveis com dados inválidos."
    );
  }

  const page = data.page;
  const pageSize = data.pageSize;
  const totalCount = data.totalCount;

  const totalPages = Math.ceil(
    totalCount / pageSize
  );

  return {
    items,
    totalCount,
    page,
    pageSize,
    totalPages,
    hasNext: page < totalPages,
    hasPrevious: page > 1,
  };
}

// ==========================================
// ESTADOS DOS IMÓVEIS
// ==========================================

function isPropertyActive(
  status: string
): boolean {
  return (
    status === "Available" ||
    status === "Disponível"
  );
}

function getPropertyStatusLabel(
  status: string
): string {
  if (isPropertyActive(status)) {
    return "Ativo";
  }

  if (status === "Inactive") {
    return "Inativo";
  }

  return status;
}

// ==========================================
// COMPONENTES AUXILIARES
// ==========================================

function Section({
  title,
  children,
}: SectionProps) {
  return (
    <section className="mb-6 overflow-hidden rounded-2xl border border-white/10 bg-primary">
      <div className="border-b border-white/10 px-6 py-4">
        <h2 className="text-sm font-semibold text-white">
          {title}
        </h2>
      </div>

      <div className="p-6">
        {children}
      </div>
    </section>
  );
}

function Field({
  label,
  type = "text",
  value,
  onChange,
  placeholder,
  required = false,
  hint,
}: FieldProps) {
  return (
    <div>
      <label className="mb-1.5 block text-xs font-medium text-surface/75">
        {label}

        {required && (
          <span className="ml-1 text-red-400">
            *
          </span>
        )}
      </label>

      <input
        type={type}
        value={value}
        onChange={onChange}
        placeholder={placeholder}
        required={required}
        min={type === "number" ? 0 : undefined}
        step={type === "number" ? "any" : undefined}
        className="w-full rounded-xl border border-white/10 bg-white/5 px-4 py-2.5 text-sm text-white placeholder:text-surface/35 focus:border-accent focus:outline-none"
      />

      {hint && (
        <p className="mt-1 text-xs text-surface/60">
          {hint}
        </p>
      )}
    </div>
  );
}

function Select({
  label,
  value,
  onChange,
  options,
  required = false,
  disabled = false,
}: SelectProps) {
  return (
    <div>
      <label className="mb-1.5 block text-xs font-medium text-surface/75">
        {label}

        {required && (
          <span className="ml-1 text-red-400">
            *
          </span>
        )}
      </label>

      <select
        value={value}
        onChange={onChange}
        required={required}
        disabled={disabled}
        className="w-full rounded-xl border border-white/10 bg-white/5 px-4 py-2.5 text-sm text-white focus:border-accent focus:outline-none disabled:opacity-50"
      >
        <option value="">Selecionar...</option>

        {options.map((option) => (
          <option
            key={option.value}
            value={option.value}
          >
            {option.label}
          </option>
        ))}
      </select>
    </div>
  );
}

function Feedback({
  message,
  type,
}: FeedbackState) {
  if (!message) return null;

  return (
    <p
      role={type === "error" ? "alert" : "status"}
      className={`mt-3 text-sm ${
        type === "error"
          ? "text-red-400"
          : "text-emerald-400"
      }`}
    >
      {type === "success" ? "✓ " : "✕ "}
      {message}
    </p>
  );
}

// ==========================================
// COMPONENTE PRINCIPAL
// ==========================================

export default function AdminProperties() {
  const { token, user } = useAuth();

  // Mantém a validação do utilizador
  // autenticado, sem enviar consultantId
  // para a consulta administrativa.
  const consultantId = user?.userId;

  const canPublish =
    user?.usersRoleId === ADMIN_ROLE_ID;

  const [properties, setProperties] =
    useState<AdminProperty[]>([]);

  const [loading, setLoading] =
    useState<boolean>(true);

  const [showForm, setShowForm] =
    useState<boolean>(false);

  const [showImport, setShowImport] =
    useState<boolean>(false);

  const [cities, setCities] =
    useState<SelectOption[]>([]);

  const [citiesLoading, setCitiesLoading] =
    useState<boolean>(true);

  const [formData, setFormData] =
    useState<PropertyForm>({ ...EMPTY_FORM });

  const [mediaList, setMediaList] =
    useState<PendingMedia[]>([]);

  const [videoUrl, setVideoUrl] =
    useState<string>("");

  const [uploadingMedia, setUploadingMedia] =
    useState<boolean>(false);

  const videoInputRef =
    useRef<HTMLInputElement | null>(null);

  const [importUrl, setImportUrl] =
    useState<string>("");

  const [feedback, setFeedback] =
    useState<FeedbackState>({
      message: "",
      type: "",
    });

  const [submitting, setSubmitting] =
    useState<boolean>(false);

  // NOVO: filtros de gestão
  const [statusFilter, setStatusFilter] =
    useState<PropertyStatusFilter>("all");

  // NOVO: evita operações simultâneas
  // de ativação/desativação.
  const [changingStatusId, setChangingStatusId] =
    useState<number | null>(null);

  // ========================================
  // CARREGAR CIDADES
  // ========================================

  useEffect(() => {
    if (!token) {
      setCities([]);
      setCitiesLoading(false);
      return;
    }

    const controller = new AbortController();

    const fetchCities = async (): Promise<void> => {
      setCitiesLoading(true);

      try {
        const response = await fetch(
          `${API_BASE}/cities`,
          {
            headers: {
              Authorization: `Bearer ${token}`,
            },
            signal: controller.signal,
          }
        );

        if (!response.ok) {
          throw new Error(
            `Erro HTTP ${response.status} ao carregar cidades.`
          );
        }

        const data: unknown =
          await response.json();

        if (controller.signal.aborted) {
          return;
        }

        if (!Array.isArray(data)) {
          throw new Error(
            "Resposta de cidades inválida."
          );
        }

        const formatted: SelectOption[] = data
          .filter(
            (city): city is CityResponse =>
              isRecord(city) &&
              typeof city.cityId === "number" &&
              typeof city.cityName === "string"
          )
          .map((city) => ({
            value: city.cityId,
            label: city.cityName,
          }));

        setCities(formatted);
      } catch (error: unknown) {
        if (controller.signal.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar cidades:",
          error
        );

        setFeedback({
          message: "Não foi possível carregar as cidades.",
          type: "error",
        });
      } finally {
        if (!controller.signal.aborted) {
          setCitiesLoading(false);
        }
      }
    };

    void fetchCities();

    return () => controller.abort();
  }, [token]);

  // ========================================
  // CARREGAR IMÓVEIS PARA GESTÃO
  // ========================================

  /**
   * Utiliza a consulta administrativa.
   *
   * Inclui imóveis ativos e inativos.
   *
   * O Backend determina a identidade
   * e valida as permissões.
   */
  const fetchProperties = useCallback(
    async (signal?: AbortSignal): Promise<void> => {
      if (!token || !user) {
        setProperties([]);
        setLoading(false);
        return;
      }

      setLoading(true);

      try {
        const allProperties: AdminProperty[] = [];

        let currentPage = 1;
        let hasNext = true;

        while (hasNext) {
          if (signal?.aborted) {
            return;
          }

          const params = new URLSearchParams({
            page: String(currentPage),
            pageSize: String(PAGE_SIZE),
          });

          const response = await fetch(
            `${API_BASE}/realestate/management?${params.toString()}`,
            {
              method: "GET",
              headers: {
                Authorization: `Bearer ${token}`,
              },
              signal,
            }
          );

          if (!response.ok) {
            const details = await response.text();

            throw new Error(
              `Não foi possível carregar os imóveis. ` +
                `HTTP ${response.status}. ${details}`
            );
          }

          const data: unknown =
            await response.json();

          if (signal?.aborted) {
            return;
          }

          const result = parsePropertyPage(data);

          allProperties.push(...result.items);

          hasNext = result.hasNext;
          currentPage++;
        }

        if (!signal?.aborted) {
          setProperties(allProperties);

          setFeedback((current) =>
            current.type === "error"
              ? { message: "", type: "" }
              : current
          );
        }
      } catch (error: unknown) {
        if (signal?.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar imóveis:",
          error
        );

        setProperties([]);

        setFeedback({
          message:
            error instanceof Error
              ? error.message
              : "Não foi possível carregar os imóveis.",
          type: "error",
        });
      } finally {
        if (!signal?.aborted) {
          setLoading(false);
        }
      }
    },
    [token, user]
  );

  useEffect(() => {
    const controller = new AbortController();

    void fetchProperties(controller.signal);

    return () => controller.abort();
  }, [fetchProperties]);

  // ========================================
  // FILTRAGEM DOS IMÓVEIS
  // ========================================

  const filteredProperties = properties.filter(
    (property) => {
      if (statusFilter === "all") {
        return true;
      }

      if (statusFilter === "Available") {
        return isPropertyActive(
          property.status
        );
      }

      return property.status === "Inactive";
    }
  );

  const activeCount = properties.filter(
    (property) =>
      isPropertyActive(property.status)
  ).length;

  const inactiveCount = properties.filter(
    (property) =>
      property.status === "Inactive"
  ).length;

  // ========================================
  // FORMULÁRIO
  // ========================================

  const updateField = (
    field: keyof PropertyForm,
    value: string | boolean
  ): void => {
    setFormData((current) => ({
      ...current,
      [field]: value,
    }));
  };

  const getCityName = (
    cityId: string
  ): string => {
    const city = cities.find(
      (item) =>
        Number(item.value) === Number(cityId)
    );

    return city?.label ?? "";
  };

  const resetForm = (): void => {
    setFormData({ ...EMPTY_FORM });
    setMediaList([]);
    setVideoUrl("");
  };

  // ========================================
  // UPLOAD DE MEDIA
  // ========================================

  const uploadMedia = async (
    file: File,
    mediaKind: "image" | "video"
  ): Promise<string> => {
    if (!token) {
      throw new Error(
        "É necessário iniciar sessão."
      );
    }

    const uploadForm = new FormData();

    uploadForm.append("file", file);

    const response = await fetch(
      `${API_BASE}/mediaupload/${mediaKind}`,
      {
        method: "POST",
        headers: {
          Authorization: `Bearer ${token}`,
        },
        body: uploadForm,
      }
    );

    if (!response.ok) {
      const message = await response.text();

      throw new Error(
        message ||
          "Erro no upload do ficheiro."
      );
    }

    const data: UploadResponse =
      await response.json();

    if (!data.url) {
      throw new Error(
        "O Backend não devolveu o URL do ficheiro."
      );
    }

    return data.url;
  };

  // ========================================
  // CARREGAR FOTOGRAFIAS
  // ========================================

  const handleImageUpload = async (
    event: React.ChangeEvent<HTMLInputElement>
  ): Promise<void> => {
    const files = Array.from(
      event.target.files ?? []
    );

    if (
      files.length === 0 ||
      uploadingMedia
    ) {
      return;
    }

    setUploadingMedia(true);

    setFeedback({
      message: "",
      type: "",
    });

    try {
      const uploads = await Promise.all(
        files.map((file) =>
          uploadMedia(file, "image")
        )
      );

      setMediaList((current) => {
        const hasMainImage = current.some(
          (item) =>
            item.type === "image" &&
            item.isMain
        );

        const newMedia: PendingMedia[] =
          uploads.map((url, index) => ({
            url,
            type: "image",
            isMain:
              !hasMainImage &&
              index === 0,
          }));

        return [
          ...current,
          ...newMedia,
        ];
      });
    } catch (error: unknown) {
      setFeedback({
        message:
          error instanceof Error
            ? error.message
            : "Erro ao carregar fotografias.",
        type: "error",
      });
    } finally {
      setUploadingMedia(false);

      event.target.value = "";
    }
  };

  // ========================================
  // CARREGAR VÍDEO
  // ========================================

  const handleVideoUpload = async (
    event: React.ChangeEvent<HTMLInputElement>
  ): Promise<void> => {
    const file = event.target.files?.[0];

    if (!file || uploadingMedia) {
      return;
    }

    setUploadingMedia(true);

    setFeedback({
      message: "",
      type: "",
    });

    try {
      const url = await uploadMedia(
        file,
        "video"
      );

      setMediaList((current) => [
        ...current,
        {
          url,
          type: "video",
          isMain: false,
        },
      ]);
    } catch (error: unknown) {
      setFeedback({
        message:
          error instanceof Error
            ? error.message
            : "Erro ao carregar o vídeo.",
        type: "error",
      });
    } finally {
      setUploadingMedia(false);

      if (videoInputRef.current) {
        videoInputRef.current.value = "";
      }
    }
  };

  // ========================================
  // ADICIONAR URL DE VÍDEO
  // ========================================

  const handleVideoUrlAdd = (): void => {
    const url = videoUrl.trim();

    if (!url) {
      return;
    }

    try {
      const parsed = new URL(url);

      if (
        parsed.protocol !== "http:" &&
        parsed.protocol !== "https:"
      ) {
        throw new Error();
      }
    } catch {
      setFeedback({
        message: "Introduza um URL válido.",
        type: "error",
      });

      return;
    }

    setMediaList((current) => [
      ...current,
      {
        url,
        type: "video",
        isMain: false,
      },
    ]);

    setVideoUrl("");

    setFeedback({
      message: "",
      type: "",
    });
  };

  // ========================================
  // REMOVER MEDIA
  // ========================================

  const removeMedia = (
    index: number
  ): void => {
    setMediaList((current) => {
      const updated = current.filter(
        (_, currentIndex) =>
          currentIndex !== index
      );

      const hasMainImage = updated.some(
        (item) =>
          item.type === "image" &&
          item.isMain
      );

      if (hasMainImage) {
        return updated;
      }

      const firstImageIndex =
        updated.findIndex(
          (item) =>
            item.type === "image"
        );

      return updated.map(
        (item, currentIndex) => ({
          ...item,
          isMain:
            item.type === "image" &&
            currentIndex === firstImageIndex,
        })
      );
    });
  };

  // ========================================
  // DEFINIR IMAGEM PRINCIPAL
  // ========================================

  const setMainImage = (
    index: number
  ): void => {
    setMediaList((current) =>
      current.map((item, currentIndex) => ({
        ...item,
        isMain:
          item.type === "image" &&
          currentIndex === index,
      }))
    );
  };

  // ========================================
  // CRIAR IMÓVEL
  // ========================================

  const handleCreate = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (
      submitting ||
      uploadingMedia
    ) {
      return;
    }

    if (!token || consultantId == null) {
      setFeedback({
        message:
          "É necessário iniciar sessão para criar imóveis.",
        type: "error",
      });

      return;
    }

    const price = Number(
      formData.price
    );

    const realEstateTypeId = Number(
      formData.realEstateTypeId
    );

    const cityId = Number(
      formData.cityId
    );

    if (
      !formData.price.trim() ||
      !Number.isFinite(price) ||
      price < 0 ||
      realEstateTypeId <= 0 ||
      cityId <= 0
    ) {
      setFeedback({
        message:
          "Verifique o preço, o tipo de imóvel e a cidade.",
        type: "error",
      });

      return;
    }

    setSubmitting(true);

    setFeedback({
      message: "",
      type: "",
    });

    let createdPropertyId: number | null = null;

    try {
      const mainImage = mediaList.find(
        (item) =>
          item.type === "image" &&
          item.isMain
      );

      const firstImage = mediaList.find(
        (item) =>
          item.type === "image"
      );

      const thumbnail =
        mainImage?.url ??
        firstImage?.url ??
        null;

      const payload: CreatePropertyRequest = {
        title: formData.title.trim(),
        description:
          formData.description.trim() ||
          null,
        price,
        currency: formData.currency,
        street: formData.street.trim(),
        number: formData.number.trim(),
        city: formData.city,
        postalCode:
          formData.postalCode.trim(),
        country:
          formData.country.trim(),
        complement:
          formData.complement.trim() ||
          null,
        realEstateTypeId,
        cityId,
        thumbnailUrl: thumbnail,
        externalSourceUrl:
          formData.externalSourceUrl.trim() || null,
        externalReferenceId:
          formData.externalReferenceId.trim() || null,
        isFeatured: formData.isFeatured,
      };

      const response = await fetch(
        `${API_BASE}/realestate`,
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`,
          },
          body: JSON.stringify(payload),
        }
      );

      if (!response.ok) {
        const details =
          await response.text();

        throw new Error(
          details ||
            "Não foi possível criar o imóvel."
        );
      }

      const propertyData: CreatedPropertyResponse =
        await response.json();

      if (!propertyData.realEstateId) {
        throw new Error(
          "O Backend não devolveu o ID do imóvel."
        );
      }

      createdPropertyId =
        propertyData.realEstateId;

      // ====================================
      // ASSOCIAR TIPOLOGIA
      // ====================================

      let typologyWarning = false;

      if (formData.typology) {
        try {
          const categoryResponse = await fetch(
            `${API_BASE}/category/by-name/${encodeURIComponent(
              formData.typology
            )}`,
            {
              headers: {
                Authorization: `Bearer ${token}`,
              },
            }
          );

          if (!categoryResponse.ok) {
            throw new Error(
              "Categoria de tipologia não encontrada."
            );
          }

          const category: CategoryResponse =
            await categoryResponse.json();

          const syncResponse = await fetch(
            `${API_BASE}/realestate/${createdPropertyId}/categories`,
            {
              method: "PUT",
              headers: {
                "Content-Type": "application/json",
                Authorization: `Bearer ${token}`,
              },
              body: JSON.stringify({
                categoryIds: [
                  category.categoriesId,
                ],
              }),
            }
          );

          if (!syncResponse.ok) {
            throw new Error(
              "Erro ao associar a tipologia."
            );
          }
        } catch (error: unknown) {
          console.warn(
            "Não foi possível associar a tipologia:",
            error
          );

          typologyWarning = true;
        }
      }

      // ====================================
      // ASSOCIAR FOTOGRAFIAS E VÍDEOS
      // ====================================

      if (mediaList.length > 0) {
        const mediaPayload = mediaList.map(
          (item) => ({
            realEstateId:
              createdPropertyId,
            mediaUrl: item.url,
            mediaType: item.type,
            isMain: item.isMain,
          })
        );

        const mediaResponse = await fetch(
          `${API_BASE}/realestatemedia/batch`,
          {
            method: "POST",
            headers: {
              "Content-Type": "application/json",
              Authorization: `Bearer ${token}`,
            },
            body: JSON.stringify({
              mediaList: mediaPayload,
            }),
          }
        );

        if (!mediaResponse.ok) {
          throw new Error(
            "O imóvel foi criado, mas ocorreu um erro ao associar os media."
          );
        }
      }

      resetForm();
      setShowForm(false);

      setFeedback({
        message: typologyWarning
          ? "Imóvel criado. Não foi possível associar a tipologia."
          : "Imóvel criado com sucesso! Está inativo até ser publicado.",
        type: typologyWarning
          ? "error"
          : "success",
      });

      await fetchProperties();
    } catch (error: unknown) {
      const message =
        error instanceof Error
          ? error.message
          : "Erro ao criar imóvel.";

      setFeedback({
        message:
          createdPropertyId !== null
            ? `Imóvel ${createdPropertyId} criado, mas a operação não foi concluída: ${message}`
            : message,
        type: "error",
      });

      if (createdPropertyId !== null) {
        await fetchProperties();
      }
    } finally {
      setSubmitting(false);
    }
  };

  // ========================================
  // IMPORTAR IMÓVEL
  // ========================================

  /**
   * O endpoint atual importa os dados,
   * mas não cria automaticamente o imóvel.
   */
  const handleImport = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (!token || submitting) {
      return;
    }

    setSubmitting(true);

    setFeedback({
      message: "",
      type: "",
    });

    try {
      const response = await fetch(
        `${API_BASE}/realestate/import`,
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`,
          },
          body: JSON.stringify({
            url: importUrl.trim(),
          }),
        }
      );

      if (!response.ok) {
        throw new Error(
          (await response.text()) ||
            "Não foi possível importar os dados."
        );
      }

      const importedData: unknown =
        await response.json();

      console.info(
        "Dados do anúncio importado:",
        importedData
      );

      setFeedback({
        message:
          "Dados importados com sucesso. O imóvel ainda não foi guardado na plataforma.",
        type: "success",
      });
    } catch (error: unknown) {
      setFeedback({
        message:
          error instanceof Error
            ? error.message
            : "Erro ao importar o imóvel.",
        type: "error",
      });
    } finally {
      setSubmitting(false);
    }
  };

  // ========================================
  // ATIVAR / DESATIVAR IMÓVEL
  // ========================================

  const handleStatusChange = async (
    id: number,
    isActive: boolean
  ): Promise<void> => {
    if (
      !token ||
      !canPublish ||
      changingStatusId !== null
    ) {
      return;
    }

    setChangingStatusId(id);

    setFeedback({
      message: "",
      type: "",
    });

    try {
      const response = await fetch(
        `${API_BASE}/realestate/${id}/status`,
        {
          method: "PATCH",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`,
          },
          body: JSON.stringify({
            isActive,
          }),
        }
      );

      if (!response.ok) {
        const details =
          await response.text();

        throw new Error(
          `Não foi possível alterar o estado. ` +
            `HTTP ${response.status}. ${details}`
        );
      }

      await fetchProperties();

      setFeedback({
        message: isActive
          ? "Imóvel ativado com sucesso."
          : "Imóvel desativado com sucesso.",
        type: "success",
      });
    } catch (error: unknown) {
      setFeedback({
        message:
          error instanceof Error
            ? error.message
            : "Erro ao alterar o estado do imóvel.",
        type: "error",
      });
    } finally {
      setChangingStatusId(null);
    }
  };

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="space-y-6">

      {/* =====================================
          CABEÇALHO
         ===================================== */}

      <div className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold text-white">
            Imóveis
          </h1>

          <p className="mt-1 text-sm text-surface/60">
            Gerir, publicar e desativar imóveis
            associados à sua conta.
          </p>
        </div>

        <div className="flex items-center gap-3">
          <button
            type="button"
            onClick={() => {
              setShowImport(
                (current) => !current
              );

              setShowForm(false);

              setFeedback({
                message: "",
                type: "",
              });
            }}
            className="rounded-xl border border-white/10 bg-white/5 px-4 py-2.5 text-sm text-surface/80 hover:bg-white/10"
          >
            {showImport
              ? "Cancelar"
              : "Importar URL"}
          </button>

          <button
            type="button"
            onClick={() => {
              setShowForm(
                (current) => !current
              );

              setShowImport(false);

              setFeedback({
                message: "",
                type: "",
              });
            }}
            className="rounded-xl bg-accent px-4 py-2.5 text-sm font-medium text-white transition-colors hover:bg-white hover:text-primary"
          >
            {showForm
              ? "Cancelar"
              : "+ Novo Imóvel"}
          </button>
        </div>
      </div>

      {/* FEEDBACK GLOBAL */}
      {!showForm && !showImport && (
        <Feedback {...feedback} />
      )}

      {/* =====================================
          IMPORTAR URL
         ===================================== */}

      {showImport && (
        <Section title="Importar dados de um anúncio">
          <form
            onSubmit={(event) =>
              void handleImport(event)
            }
            className="space-y-4"
          >
            <Field
              label="URL do imóvel"
              value={importUrl}
              onChange={(event) =>
                setImportUrl(
                  event.target.value
                )
              }
              placeholder="https://..."
              required
            />

            <p className="text-xs text-surface/75">
              A importação atual consulta os dados
              do anúncio, mas não os guarda
              automaticamente na base de dados.
            </p>

            <Feedback {...feedback} />

            <button
              type="submit"
              disabled={submitting}
              className="rounded-xl bg-accent px-5 py-2.5 text-sm font-medium text-white transition-colors hover:bg-white hover:text-primary disabled:opacity-50"
            >
              {submitting
                ? "A importar..."
                : "Importar dados"}
            </button>
          </form>
        </Section>
      )}

      {/* =====================================
          NOVO IMÓVEL
         ===================================== */}

      {showForm && (
        <Section title="Novo Imóvel">
          <form
            onSubmit={(event) =>
              void handleCreate(event)
            }
            className="space-y-6"
          >

            {/* DADOS BÁSICOS */}
            <div className="grid grid-cols-1 gap-4 md:grid-cols-2">

              <Field
                label="Título"
                value={formData.title}
                onChange={(event) =>
                  updateField(
                    "title",
                    event.target.value
                  )
                }
                placeholder="T3 em Lisboa"
                required
              />

              <Field
                label="Referência comercial do imóvel"
                value={formData.externalReferenceId}
                onChange={(event) =>
                  updateField(
                    "externalReferenceId",
                    event.target.value
                  )
                }
                placeholder="Ex.: 123751698-16 ou KWPT-043550"
                hint="Introduza a referência original da imobiliária, sem alterar o formato."
              />

              <Field
                label="URL do anúncio original"
                type="url"
                value={formData.externalSourceUrl}
                onChange={(event) =>
                  updateField(
                    "externalSourceUrl",
                    event.target.value
                  )
                }
                placeholder="https://..."
                hint="Opcional: endereço do anúncio na imobiliária de origem."
              />

              <Select
                label="Tipo de Imóvel"
                value={formData.realEstateTypeId}
                onChange={(event) =>
                  updateField(
                    "realEstateTypeId",
                    event.target.value
                  )
                }
                options={PROPERTY_TYPES}
                required
              />

              <Select
                label="Tipologia"
                value={formData.typology}
                onChange={(event) =>
                  updateField(
                    "typology",
                    event.target.value
                  )
                }
                options={TYPOLOGY_OPTIONS}
              />

              <Field
                label="Preço"
                type="number"
                value={formData.price}
                onChange={(event) =>
                  updateField(
                    "price",
                    event.target.value
                  )
                }
                placeholder="250000"
                required
              />

              <Select
                label="Moeda"
                value={formData.currency}
                onChange={(event) =>
                  updateField(
                    "currency",
                    event.target.value
                  )
                }
                options={CURRENCY_OPTIONS}
              />

              <Field
                label="Rua"
                value={formData.street}
                onChange={(event) =>
                  updateField(
                    "street",
                    event.target.value
                  )
                }
                placeholder="Avenida da Liberdade"
                required
              />

              <Field
                label="Número"
                value={formData.number}
                onChange={(event) =>
                  updateField(
                    "number",
                    event.target.value
                  )
                }
                placeholder="123"
                required
              />

              <Select
                label="Cidade"
                value={formData.cityId}
                onChange={(event) => {
                  const cityId =
                    event.target.value;

                  setFormData((current) => ({
                    ...current,
                    cityId,
                    city: getCityName(cityId),
                  }));
                }}
                options={cities}
                required
                disabled={citiesLoading}
              />

              <Field
                label="Código Postal"
                value={formData.postalCode}
                onChange={(event) =>
                  updateField(
                    "postalCode",
                    event.target.value
                  )
                }
                placeholder="1000-001"
                required
              />

              <Field
                label="País"
                value={formData.country}
                onChange={(event) =>
                  updateField(
                    "country",
                    event.target.value
                  )
                }
                required
              />

              <Field
                label="Complemento"
                value={formData.complement}
                onChange={(event) =>
                  updateField(
                    "complement",
                    event.target.value
                  )
                }
                placeholder="3.º Esq."
              />

              <Select
                label="Estado inicial"
                value={formData.status}
                onChange={(event) =>
                  updateField(
                    "status",
                    event.target.value
                  )
                }
                options={STATUS_OPTIONS}
                disabled
              />

            </div>

            <p className="text-xs text-surface/60">
              O imóvel será criado como inativo.
              Depois de guardar, um administrador
              poderá ativá-lo na gestão de imóveis.
            </p>

            {/* =================================
                DESTAQUE
               ================================= */}

            <div className="flex items-center gap-2">
              <input
                type="checkbox"
                id="isFeatured"
                checked={formData.isFeatured}
                onChange={(event) =>
                  updateField(
                    "isFeatured",
                    event.target.checked
                  )
                }
                className="rounded border-white/10 bg-white/5 text-accent"
              />

              <label
                htmlFor="isFeatured"
                className="text-sm text-surface/75"
              >
                Destacar imóvel
              </label>
            </div>

            {/* =================================
                DESCRIÇÃO
               ================================= */}

            <div>
              <label className="mb-1.5 block text-xs font-medium text-surface/75">
                Descrição
              </label>

              <textarea
                value={formData.description}
                onChange={(event) =>
                  updateField(
                    "description",
                    event.target.value
                  )
                }
                placeholder="Descrição detalhada do imóvel..."
                rows={4}
                className="w-full resize-none rounded-xl border border-white/10 bg-white/5 px-4 py-2.5 text-sm text-white focus:border-accent focus:outline-none"
              />
            </div>

            {/* =================================
                FOTOS E VÍDEOS
               ================================= */}

            <div className="border-t border-white/10 pt-6">
              <h3 className="mb-4 text-sm font-semibold text-white">
                Fotos e Vídeos
              </h3>

              {/* IMAGENS */}
              <div className="mb-4">
                <label className="flex cursor-pointer items-center justify-center rounded-xl border border-dashed border-white/10 bg-white/5 px-4 py-3 text-xs text-surface/80 hover:bg-white/10">
                  {uploadingMedia
                    ? "A carregar..."
                    : "Carregar fotografias"}

                  <input
                    type="file"
                    accept="image/*"
                    multiple
                    disabled={uploadingMedia}
                    className="hidden"
                    onChange={(event) =>
                      void handleImageUpload(event)
                    }
                  />
                </label>
              </div>

              {/* VÍDEOS */}
              <div className="mb-4 grid grid-cols-1 gap-4 md:grid-cols-2">

                <label className="flex cursor-pointer items-center justify-center rounded-xl border border-dashed border-white/10 bg-white/5 px-4 py-3 text-xs text-surface/80 hover:bg-white/10">
                  {uploadingMedia
                    ? "A carregar..."
                    : "Carregar vídeo"}

                  <input
                    ref={videoInputRef}
                    type="file"
                    accept="video/*"
                    disabled={uploadingMedia}
                    className="hidden"
                    onChange={(event) =>
                      void handleVideoUpload(event)
                    }
                  />
                </label>

                <div className="flex gap-2">
                  <input
                    type="url"
                    value={videoUrl}
                    onChange={(event) =>
                      setVideoUrl(
                        event.target.value
                      )
                    }
                    placeholder="URL do vídeo"
                    className="min-w-0 flex-1 rounded-xl border border-white/10 bg-white/5 px-4 py-2.5 text-sm text-white"
                  />

                  <button
                    type="button"
                    onClick={handleVideoUrlAdd}
                    className="rounded-xl bg-white/10 px-3 py-2 text-xs text-white hover:bg-white/20"
                  >
                    Adicionar
                  </button>
                </div>
              </div>

              {/* PRÉ-VISUALIZAÇÃO */}
              {mediaList.length > 0 && (
                <div className="grid grid-cols-3 gap-2 sm:grid-cols-4 md:grid-cols-6">

                  {mediaList.map(
                    (media, index) => (
                      <div
                        key={`${media.url}-${index}`}
                        className="group relative aspect-square overflow-hidden rounded-xl border border-white/10 bg-white/10"
                      >
                        {media.type === "image" ? (
                          <img
                            src={media.url}
                            alt={`Fotografia ${index + 1}`}
                            className="h-full w-full object-cover"
                          />
                        ) : (
                          <div className="flex h-full items-center justify-center text-xs text-surface/75">
                            VÍDEO
                          </div>
                        )}

                        {media.isMain && (
                          <span className="absolute top-1 right-1 rounded bg-accent px-1.5 py-0.5 text-[9px] font-bold text-white">
                            PRINCIPAL
                          </span>
                        )}

                        <div className="absolute inset-0 flex items-center justify-center gap-1 bg-black/70 opacity-0 transition-opacity group-hover:opacity-100">
                          {media.type === "image" &&
                            !media.isMain && (
                              <button
                                type="button"
                                onClick={() =>
                                  setMainImage(index)
                                }
                                className="rounded bg-accent px-2 py-1 text-[10px] text-white"
                              >
                                Principal
                              </button>
                            )}

                          <button
                            type="button"
                            onClick={() =>
                              removeMedia(index)
                            }
                            className="rounded bg-red-500 px-2 py-1 text-[10px] text-white"
                          >
                            Remover
                          </button>
                        </div>
                      </div>
                    )
                  )}
                </div>
              )}
            </div>

            {/* FEEDBACK DO FORMULÁRIO */}
            <Feedback {...feedback} />

            <button
              type="submit"
              disabled={
                submitting ||
                uploadingMedia
              }
              className="rounded-xl bg-accent px-5 py-2.5 text-sm font-medium text-white hover:bg-white hover:text-primary disabled:opacity-50"
            >
              {submitting
                ? "A guardar..."
                : "Criar Imóvel"}
            </button>

          </form>
        </Section>
      )}

      {/* =====================================
          LISTAGEM ADMINISTRATIVA
         ===================================== */}

      <Section
        title={`Gestão de Imóveis (${properties.length})`}
      >

        {/* FILTROS DE ESTADO */}
        <div className="mb-5 flex flex-wrap items-center gap-2">
          {STATUS_FILTERS.map((filter) => {
            const count =
              filter.value === "all"
                ? properties.length
                : filter.value === "Available"
                  ? activeCount
                  : inactiveCount;

            return (
              <button
                key={filter.value}
                type="button"
                onClick={() =>
                  setStatusFilter(
                    filter.value
                  )
                }
                className={`rounded-lg px-4 py-2 text-sm transition ${
                  statusFilter === filter.value
                    ? "bg-accent text-white"
                    : "border border-white/10 bg-white/5 text-surface/70 hover:bg-white/10"
                }`}
              >
                {filter.label} ({count})
              </button>
            );
          })}
        </div>

        {/* CARREGAMENTO */}
        {loading ? (
          <div className="space-y-2">
            {[1, 2, 3].map((item) => (
              <div
                key={item}
                className="h-16 animate-pulse rounded-xl bg-white/5"
              />
            ))}
          </div>
        ) : filteredProperties.length === 0 ? (

          /* SEM RESULTADOS */
          <p className="text-sm text-surface/60">
            Nenhum imóvel encontrado para
            o filtro selecionado.
          </p>

        ) : (

          /* LISTAGEM */
          <div className="space-y-3">
            {filteredProperties.map(
              (property) => {
                const isActive =
                  isPropertyActive(
                    property.status
                  );

                const isChanging =
                  changingStatusId ===
                  property.realEstateId;

                return (
                  <div
                    key={property.realEstateId}
                    className="flex flex-wrap items-center justify-between gap-4 rounded-xl border border-white/10 bg-white/5 px-4 py-3"
                  >

                    {/* INFORMAÇÃO DO IMÓVEL */}
                    <div className="flex min-w-0 items-center gap-3">
                      {property.thumbnailUrl ? (
                        <img
                          src={property.thumbnailUrl}
                          alt={property.title}
                          className="h-12 w-12 shrink-0 rounded-lg object-cover"
                        />
                      ) : (
                        <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-white/10">
                          🏠
                        </div>
                      )}

                      <div className="min-w-0">
                        <p className="truncate text-sm font-medium text-white">
                          {property.title}
                        </p>

                        <p className="mt-1 text-xs text-surface/60">
                          {property.price.toLocaleString(
                            "pt-PT",
                            {
                              style: "currency",
                              currency:
                                property.currency ||
                                "EUR",
                            }
                          )}
                        </p>

                        <span
                          className={`mt-2 inline-flex rounded-full px-2.5 py-1 text-xs font-medium ${
                            isActive
                              ? "bg-emerald-500/10 text-emerald-400"
                              : "bg-amber-500/10 text-amber-400"
                          }`}
                        >
                          {getPropertyStatusLabel(
                            property.status
                          )}
                        </span>
                      </div>
                    </div>

                    {/* ATIVAR / DESATIVAR */}
                    {canPublish && (
                      <button
                        type="button"
                        disabled={
                          changingStatusId !== null
                        }
                        onClick={() =>
                          void handleStatusChange(
                            property.realEstateId,
                            !isActive
                          )
                        }
                        className={`shrink-0 rounded-lg border px-4 py-2 text-sm font-medium transition disabled:cursor-not-allowed disabled:opacity-50 ${
                          isActive
                            ? "border-red-500/20 bg-red-500/10 text-red-400 hover:bg-red-500/20"
                            : "border-emerald-500/20 bg-emerald-500/10 text-emerald-400 hover:bg-emerald-500/20"
                        }`}
                      >
                        {isChanging
                          ? "A atualizar..."
                          : isActive
                            ? "Desativar"
                            : "Ativar imóvel"}
                      </button>
                    )}

                  </div>
                );
              }
            )}
          </div>
        )}
      </Section>
    </div>
  );
}