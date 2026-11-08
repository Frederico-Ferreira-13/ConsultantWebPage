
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

import { useAuth } from "../../../context/useAuth";
import { API_BASE_URL as API_BASE } from "../../../config/api";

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
  thumbnailUrl: string;
  status: string;
  isFeatured: boolean;
  typology: string;
}

interface PendingMedia {
  url: string;
  type: "image" | "video";
  isMain: boolean;
}

interface PropertyPrice {
  amount: number;
  currency: string;
}

interface AdminProperty {
  realEstateId: number;
  title: string;
  thumbnailUrl?: string | null;
  price?: PropertyPrice | null;
  status?: string | null;
  isActive?: boolean;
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
  externalSourceUrl: null;
  externalReferenceId: null;
  status: string;
  isFeatured: boolean;
  consultantId: number;
}

const EMPTY_FORM: PropertyForm = {
  title: "",
  description: "",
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
  thumbnailUrl: "",
  status: "Disponível",
  isFeatured: false,
  typology: "",
};

const EMPTY_FEEDBACK: FeedbackState = {
  message: "",
  type: "",
};

// Temporário: confirmar os IDs reais no Backend.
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
  { value: "Disponível", label: "Disponível" },
  { value: "Reservado", label: "Reservado" },
  { value: "Vendido", label: "Vendido" },
];

function Section({
  title,
  children,
}: SectionProps) {
  return (
    <section className="mb-6 overflow-hidden rounded-2xl border border-white/10 bg-slate-900">
      <div className="border-b border-white/5 px-6 py-4">
        <h2 className="text-sm font-semibold text-white">
          {title}
        </h2>
      </div>

      <div className="p-6">{children}</div>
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
      <label className="mb-1.5 block text-xs font-medium text-slate-400">
        {label}

        {required && (
          <span className="ml-1 text-red-400">*</span>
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
        className="w-full rounded-xl border border-white/10 bg-slate-950 px-4 py-2.5 text-sm text-white placeholder-slate-600 transition-colors focus:border-orange-500 focus:outline-none"
      />

      {hint && (
        <p className="mt-1 text-xs text-slate-600">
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
      <label className="mb-1.5 block text-xs font-medium text-slate-400">
        {label}

        {required && (
          <span className="ml-1 text-red-400">*</span>
        )}
      </label>

      <select
        value={value}
        onChange={onChange}
        required={required}
        disabled={disabled}
        className="w-full rounded-xl border border-white/10 bg-slate-950 px-4 py-2.5 text-sm text-white transition-colors focus:border-orange-500 focus:outline-none disabled:opacity-50"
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
      className={`mt-2 text-xs ${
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

export default function AdminProperties() {
  const { token, user } = useAuth();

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
    useState<FeedbackState>(EMPTY_FEEDBACK);

  const [submitting, setSubmitting] =
    useState<boolean>(false);

  useEffect(() => {
    if (!token) {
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
            "Não foi possível carregar as cidades."
          );
        }

        const data: unknown = await response.json();

        if (controller.signal.aborted) return;

        if (!Array.isArray(data)) {
          throw new Error(
            "Resposta de cidades inválida."
          );
        }

        const formatted: SelectOption[] = (
          data as CityResponse[]
        ).map((city) => ({
          value: city.cityId,
          label: city.cityName,
        }));

        setCities(formatted);
      } catch (error: unknown) {
        if (controller.signal.aborted) return;

        console.error(
          "Erro ao carregar cidades:",
          error
        );

        setFeedback({
          message:
            "Não foi possível carregar as cidades.",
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

  const fetchProperties = useCallback(
    async (signal?: AbortSignal): Promise<void> => {
      if (!token) {
        setLoading(false);
        return;
      }

      setLoading(true);

      try {
        const response = await fetch(
          `${API_BASE}/realestate`,
          {
            headers: {
              Authorization: `Bearer ${token}`,
            },
            signal,
          }
        );

        if (!response.ok) {
          throw new Error(
            "Não foi possível carregar os imóveis."
          );
        }

        const data: unknown = await response.json();

        if (signal?.aborted) return;

        if (!Array.isArray(data)) {
          throw new Error(
            "Resposta de imóveis inválida."
          );
        }

        setProperties(data as AdminProperty[]);
      } catch (error: unknown) {
        if (signal?.aborted) return;

        console.error(
          "Erro ao carregar imóveis:",
          error
        );

        setFeedback({
          message:
            "Não foi possível carregar a lista de imóveis.",
          type: "error",
        });
      } finally {
        if (!signal?.aborted) {
          setLoading(false);
        }
      }
    },
    [token]
  );

  useEffect(() => {
    const controller = new AbortController();

    void fetchProperties(controller.signal);

    return () => controller.abort();
  }, [fetchProperties]);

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
      (item) => Number(item.value) === Number(cityId)
    );

    return city?.label ?? "";
  };

  /**
   * Envia um ficheiro para o Backend.
   *
   * O Backend é responsável por validar
   * o ficheiro e comunicar com o Cloudinary.
   */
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
        message || "Erro no upload do ficheiro."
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

  const handleImageUpload = async (
    event: React.ChangeEvent<HTMLInputElement>
  ): Promise<void> => {
    const files = Array.from(
      event.target.files ?? []
    );

    if (files.length === 0 || uploadingMedia) {
      return;
    }

    setUploadingMedia(true);
    setFeedback(EMPTY_FEEDBACK);

    try {
      const uploads = await Promise.all(
        files.map((file) =>
          uploadMedia(file, "image")
        )
      );

      setMediaList((current) => {
        const hasMainImage = current.some(
          (item) =>
            item.type === "image" && item.isMain
        );

        const newMedia: PendingMedia[] =
          uploads.map((url, index) => ({
            url,
            type: "image",
            isMain: !hasMainImage && index === 0,
          }));

        return [...current, ...newMedia];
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

  const handleVideoUpload = async (
    event: React.ChangeEvent<HTMLInputElement>
  ): Promise<void> => {
    const file = event.target.files?.[0];

    if (!file || uploadingMedia) return;

    setUploadingMedia(true);
    setFeedback(EMPTY_FEEDBACK);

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

  const handleVideoUrlAdd = (): void => {
    const url = videoUrl.trim();

    if (!url) return;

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
    setFeedback(EMPTY_FEEDBACK);
  };

  const removeMedia = (
    index: number
  ): void => {
    setMediaList((current) => {
      const updated = current.filter(
        (_, currentIndex) => currentIndex !== index
      );

      const hasMainImage = updated.some(
        (item) =>
          item.type === "image" && item.isMain
      );

      if (hasMainImage) return updated;

      const firstImageIndex = updated.findIndex(
        (item) => item.type === "image"
      );

      return updated.map((item, currentIndex) => ({
        ...item,
        isMain:
          currentIndex === firstImageIndex &&
          item.type === "image",
      }));
    });
  };

  const setMainImage = (
    index: number
  ): void => {
    setMediaList((current) => {
      if (current[index]?.type !== "image") {
        return current;
      }

      return current.map((item, currentIndex) => ({
        ...item,
        isMain:
          item.type === "image" &&
          currentIndex === index,
      }));
    });
  };

  const resetForm = (): void => {
    setFormData({ ...EMPTY_FORM });
    setMediaList([]);
    setVideoUrl("");
  };

  const handleCreate = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (submitting || uploadingMedia) return;

    if (user?.userId == null || !token) {
      setFeedback({
        message:
          "É necessário iniciar sessão para criar imóveis.",
        type: "error",
      });
      return;
    }

    const price = Number(formData.price);

    const realEstateTypeId = Number(
      formData.realEstateTypeId
    );

    const cityId = Number(formData.cityId);

    if (
      !formData.price.trim() ||
      !Number.isFinite(price) ||
      price < 0 ||
      !Number.isInteger(realEstateTypeId) ||
      realEstateTypeId <= 0 ||
      !Number.isInteger(cityId) ||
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
    setFeedback(EMPTY_FEEDBACK);

    // Permite distinguir uma falha de criação
    // de uma falha posterior nos media.
    let createdPropertyId: number | null = null;

    try {
      const mainImage = mediaList.find(
        (item) =>
          item.type === "image" && item.isMain
      );

      const firstImage = mediaList.find(
        (item) => item.type === "image"
      );

      const thumbnail =
        mainImage?.url ?? firstImage?.url ?? null;

      const payload: CreatePropertyRequest = {
        title: formData.title.trim(),
        description:
          formData.description.trim() || null,
        price,
        currency: formData.currency,
        street: formData.street.trim(),
        number: formData.number.trim(),
        city: formData.city,
        postalCode: formData.postalCode.trim(),
        country: formData.country.trim(),
        complement:
          formData.complement.trim() || null,
        realEstateTypeId,
        cityId,
        thumbnailUrl: thumbnail,
        externalSourceUrl: null,
        externalReferenceId: null,
        status: formData.status,
        isFeatured: formData.isFeatured,
        consultantId: user.userId,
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
        throw new Error(
          (await response.text()) ||
            "Não foi possível criar o imóvel."
        );
      }

      const propertyData: CreatedPropertyResponse =
        await response.json();

      if (!propertyData.realEstateId) {
        throw new Error(
          "O Backend não devolveu o ID do imóvel criado."
        );
      }

      createdPropertyId = propertyData.realEstateId;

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
            `${API_BASE}/realestatecategories/property/${createdPropertyId}/sync`,
            {
              method: "PUT",
              headers: {
                "Content-Type": "application/json",
                Authorization: `Bearer ${token}`,
              },
              body: JSON.stringify({
                categoryIds: [category.categoriesId],
              }),
            }
          );

          if (!syncResponse.ok) {
            throw new Error(
              "Erro ao associar tipologia."
            );
          }
        } catch (error) {
          console.warn(
            "Não foi possível associar a tipologia:",
            error
          );

          typologyWarning = true;
        }
      }

      if (mediaList.length > 0) {
        const mediaPayload = mediaList.map(
          (item) => ({
            realEstateId: createdPropertyId,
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
            "O imóvel foi criado, mas não foi possível associar as fotografias e vídeos."
          );
        }
      }

      resetForm();
      setShowForm(false);

      setFeedback({
        message: typologyWarning
          ? "Imóvel criado, mas não foi possível associar a tipologia."
          : "Imóvel criado com sucesso!",
        type: typologyWarning ? "error" : "success",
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

      // Atualiza a lista caso o imóvel
      // já tenha sido criado no Backend.
      if (createdPropertyId !== null) {
        await fetchProperties();
      }
    } finally {
      setSubmitting(false);
    }
  };

  const handleImport = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (!token || submitting) return;

    setSubmitting(true);
    setFeedback(EMPTY_FEEDBACK);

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
            "Não foi possível importar o imóvel."
        );
      }

      setImportUrl("");
      setShowImport(false);

      setFeedback({
        message: "Imóvel importado com sucesso!",
        type: "success",
      });

      await fetchProperties();
    } catch (error: unknown) {
      setFeedback({
        message:
          error instanceof Error
            ? error.message
            : "Erro ao importar imóvel.",
        type: "error",
      });
    } finally {
      setSubmitting(false);
    }
  };

  const handleStatusChange = async (
    id: number,
    isActive: boolean
  ): Promise<void> => {
    if (!token) return;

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
        throw new Error(
          "Não foi possível alterar o estado do imóvel."
        );
      }

      await fetchProperties();
    } catch (error: unknown) {
      setFeedback({
        message:
          error instanceof Error
            ? error.message
            : "Erro ao alterar estado.",
        type: "error",
      });
    }
  };

  return (
    <div className="space-y-6">

      {/* CABEÇALHO */}
      <div className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold text-white">
            Imóveis
          </h1>

          <p className="mt-1 text-sm text-slate-500">
            Gira os imóveis da plataforma.
          </p>
        </div>

        <div className="flex items-center gap-3">
          <button
            type="button"
            onClick={() => {
              setShowImport((current) => !current);
              setShowForm(false);
              setFeedback(EMPTY_FEEDBACK);
            }}
            className="rounded-xl border border-white/10 bg-white/5 px-4 py-2.5 text-sm font-medium text-slate-300 transition-all hover:bg-white/10"
          >
            {showImport ? "Cancelar" : "Importar URL"}
          </button>

          <button
            type="button"
            onClick={() => {
              setShowForm((current) => !current);
              setShowImport(false);
              setFeedback(EMPTY_FEEDBACK);
            }}
            className="rounded-xl bg-orange-500 px-4 py-2.5 text-sm font-medium text-white transition-all hover:bg-orange-600"
          >
            {showForm ? "Cancelar" : "+ Novo Imóvel"}
          </button>
        </div>
      </div>

      {/* FEEDBACK GLOBAL */}
      {!showForm && !showImport && (
        <Feedback {...feedback} />
      )}

      {/* =====================================
          IMPORTAR POR URL
         ===================================== */}

      {showImport && (
        <Section title="Importar por URL">
          <form
            onSubmit={(event) =>
              void handleImport(event)
            }
            className="space-y-4"
          >
            <Field
              label="URL do imóvel (RE/MAX, Century 21, etc.)"
              value={importUrl}
              onChange={(event) =>
                setImportUrl(event.target.value)
              }
              placeholder="https://www.remax.pt/..."
              required
            />

            <Feedback {...feedback} />

            <button
              type="submit"
              disabled={submitting}
              className="rounded-xl bg-orange-500 px-5 py-2.5 text-sm font-medium text-white transition-all hover:bg-orange-600 disabled:opacity-50"
            >
              {submitting
                ? "A importar..."
                : "Importar"}
            </button>
          </form>
        </Section>
      )}

      {/* =====================================
          CRIAR IMÓVEL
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
                  const cityId = event.target.value;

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
                placeholder="Portugal"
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
                label="Estado"
                value={formData.status}
                onChange={(event) =>
                  updateField(
                    "status",
                    event.target.value
                  )
                }
                options={STATUS_OPTIONS}
              />
            </div>

            {/* DESTACAR */}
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
                className="rounded border-white/10 bg-slate-950 text-orange-500 focus:ring-orange-500"
              />

              <label
                htmlFor="isFeatured"
                className="text-sm text-slate-400"
              >
                Destacar imóvel
              </label>
            </div>

            {/* DESCRIÇÃO */}
            <div>
              <label className="mb-1.5 block text-xs font-medium text-slate-400">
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
                className="w-full resize-none rounded-xl border border-white/10 bg-slate-950 px-4 py-2.5 text-sm text-white placeholder-slate-600 transition-colors focus:border-orange-500 focus:outline-none"
              />
            </div>

            {/* =================================
                FOTOGRAFIAS E VÍDEOS
               ================================= */}

            <div className="border-t border-white/10 pt-6">
              <h3 className="mb-4 text-sm font-semibold text-white">
                Fotos e Vídeos
              </h3>

              {/* CARREGAR IMAGENS */}
              <div className="mb-4">
                <label className="flex cursor-pointer items-center justify-center gap-2 rounded-xl border border-dashed border-white/10 bg-white/5 px-4 py-3 text-xs font-medium text-slate-300 transition-colors hover:bg-white/10">
                  <svg
                    className="h-4 w-4"
                    fill="none"
                    stroke="currentColor"
                    viewBox="0 0 24 24"
                    aria-hidden="true"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      strokeWidth="2"
                      d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L20 14m-6-6h.01M6 20h12a2 2 0 002-2V6a2 2 0 00-2-2H6a2 2 0 00-2 2v12a2 2 0 002 2z"
                    />
                  </svg>

                  {uploadingMedia
                    ? "A carregar..."
                    : "Carregar fotos"}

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

              {/* CARREGAR VÍDEO */}
              <div className="mb-4 grid grid-cols-1 gap-4 md:grid-cols-2">
                <label className="flex cursor-pointer items-center justify-center gap-2 rounded-xl border border-dashed border-white/10 bg-white/5 px-4 py-3 text-xs font-medium text-slate-300 transition-colors hover:bg-white/10">
                  <svg
                    className="h-4 w-4"
                    fill="none"
                    stroke="currentColor"
                    viewBox="0 0 24 24"
                    aria-hidden="true"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      strokeWidth="2"
                      d="M15 10l4.553-2.276A1 1 0 0121 8.618v6.764a1 1 0 01-1.447.894L15 14M5 18h8a2 2 0 002-2V8a2 2 0 00-2-2H5a2 2 0 00-2 2v8a2 2 0 002 2z"
                    />
                  </svg>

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

                {/* URL DE VÍDEO */}
                <div className="flex gap-2">
                  <input
                    type="url"
                    value={videoUrl}
                    onChange={(event) =>
                      setVideoUrl(event.target.value)
                    }
                    placeholder="YouTube, Vimeo..."
                    className="min-w-0 flex-1 rounded-xl border border-white/10 bg-slate-950 px-4 py-2.5 text-sm text-white placeholder-slate-600 focus:border-orange-500 focus:outline-none"
                  />

                  <button
                    type="button"
                    onClick={handleVideoUrlAdd}
                    className="rounded-xl bg-white/10 px-3 py-2 text-xs font-medium text-white transition-all hover:bg-white/20"
                  >
                    Adicionar
                  </button>
                </div>
              </div>

              {/* PRÉ-VISUALIZAÇÃO DOS MEDIA */}
              {mediaList.length > 0 && (
                <div className="grid grid-cols-3 gap-2 sm:grid-cols-4 md:grid-cols-6">
                  {mediaList.map((media, index) => (
                    <div
                      key={`${media.url}-${index}`}
                      className="group relative aspect-square overflow-hidden rounded-xl border border-white/10 bg-slate-800"
                    >
                      {media.type === "image" ? (
                        <img
                          src={media.url}
                          alt={`Fotografia ${index + 1}`}
                          className="h-full w-full object-cover"
                        />
                      ) : (
                        <div className="flex h-full w-full items-center justify-center">
                          <svg
                            className="h-8 w-8 text-slate-500"
                            fill="none"
                            stroke="currentColor"
                            viewBox="0 0 24 24"
                            aria-hidden="true"
                          >
                            <path
                              strokeLinecap="round"
                              strokeLinejoin="round"
                              strokeWidth="1.5"
                              d="M15 10l4.553-2.276A1 1 0 0121 8.618v6.764a1 1 0 01-1.447.894L15 14M5 18h8a2 2 0 002-2V8a2 2 0 00-2-2H5a2 2 0 00-2 2v8a2 2 0 002 2z"
                            />
                          </svg>
                        </div>
                      )}

                      <span
                        className={`absolute top-1 left-1 rounded px-1.5 py-0.5 text-[9px] font-bold text-white ${
                          media.type === "video"
                            ? "bg-red-500/80"
                            : "bg-blue-500/80"
                        }`}
                      >
                        {media.type === "video"
                          ? "VÍDEO"
                          : "IMG"}
                      </span>

                      {media.isMain && (
                        <span className="absolute top-1 right-1 rounded bg-orange-500 px-1.5 py-0.5 text-[9px] font-bold text-white">
                          PRINCIPAL
                        </span>
                      )}

                      <div className="absolute inset-0 flex items-center justify-center gap-1 bg-black/70 opacity-0 transition-opacity group-hover:opacity-100 group-focus-within:opacity-100">
                        {media.type === "image" &&
                          !media.isMain && (
                            <button
                              type="button"
                              onClick={() =>
                                setMainImage(index)
                              }
                              className="rounded bg-orange-500 px-2 py-1 text-[10px] text-white"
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
                  ))}
                </div>
              )}
            </div>

            <Feedback {...feedback} />

            <button
              type="submit"
              disabled={submitting || uploadingMedia}
              className="rounded-xl bg-orange-500 px-5 py-2.5 text-sm font-medium text-white transition-all hover:bg-orange-600 disabled:opacity-50"
            >
              {submitting
                ? "A guardar..."
                : "Criar Imóvel"}
            </button>
          </form>
        </Section>
      )}

      {/* =====================================
          LISTAGEM DE IMÓVEIS
         ===================================== */}

      <Section
        title={`Lista de Imóveis (${properties.length})`}
      >
        {loading ? (
          <div className="space-y-2">
            {[1, 2, 3].map((item) => (
              <div
                key={item}
                className="h-16 animate-pulse rounded-xl bg-white/5"
              />
            ))}
          </div>
        ) : properties.length === 0 ? (
          <p className="text-sm text-slate-500">
            Nenhum imóvel registado.
          </p>
        ) : (
          <div className="space-y-2">
            {properties.map((property) => (
              <div
                key={property.realEstateId}
                className="flex items-center justify-between gap-3 rounded-xl border border-white/5 bg-white/5 px-4 py-3"
              >
                {/* IMÓVEL */}
                <div className="flex min-w-0 items-center gap-3">
                  {property.thumbnailUrl ? (
                    <img
                      src={property.thumbnailUrl}
                      alt={property.title}
                      className="h-12 w-12 shrink-0 rounded-lg object-cover"
                    />
                  ) : (
                    <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-slate-800">
                      <span className="text-xs text-slate-600">
                        🏠
                      </span>
                    </div>
                  )}

                  <div className="min-w-0">
                    <p className="truncate text-sm font-medium text-white">
                      {property.title}
                    </p>

                    <p className="text-xs text-slate-500">
                      {property.price?.amount?.toLocaleString(
                        "pt-PT"
                      ) ?? "—"}{" "}
                      {property.price?.currency ?? ""}
                      {" · "}
                      {property.status ?? "—"}
                    </p>
                  </div>
                </div>

                {/* ESTADO ATIVO */}
                <button
                  type="button"
                  onClick={() =>
                    void handleStatusChange(
                      property.realEstateId,
                      property.isActive === false
                    )
                  }
                  className={`shrink-0 rounded-lg border px-3 py-1.5 text-xs transition-all ${
                    property.isActive !== false
                      ? "border-emerald-500/20 bg-emerald-500/10 text-emerald-400"
                      : "border-red-500/20 bg-red-500/10 text-red-400"
                  }`}
                >
                  {property.isActive !== false
                    ? "Ativo"
                    : "Inativo"}
                </button>
              </div>
            ))}
          </div>
        )}
      </Section>
    </div>
  );
}