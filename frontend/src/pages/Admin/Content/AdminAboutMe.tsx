
import { useEffect, useState } from "react";

import type {
  ChangeEventHandler,
  FormEvent,
  ReactNode,
} from "react";

import { useAuth } from "../../../context/useAuth";
import { API_BASE_URL as API_BASE } from "../../../config/api";

interface SectionProps {
  title: string;
  description?: string;
  children: ReactNode;
}

interface FieldProps {
  id: string;
  label: string;
  value: string;
  onChange: ChangeEventHandler<HTMLInputElement>;
  placeholder?: string;
  type?: "text" | "number" | "url";
  hint?: string;
  min?: number;
}

type FeedbackType = "success" | "error" | "";

interface FeedbackState {
  message: string;
  type: FeedbackType;
}

interface AboutMeForm {
  bio: string;
  profileImageUrl: string;
  yearsOfExperience: string;
  linkedIn: string;
  instagram: string;
  x: string;
  facebook: string;
}

/**
 * Estrutura esperada na resposta GET /AboutMe.
 *
 * Os nomes devem ser confirmados no DTO
 * devolvido pelo Backend.
 */
interface AboutMeResponse {
  bio?: string | null;
  profileImageUrl?: string | null;
  yearsOfExperience?: number | null;
  socialUrl_Linkedin?: string | null;
  socialUrl_Instagram?: string | null;
  socialUrl_X?: string | null;
  socialUrl_Facebook?: string | null;
}

const EMPTY_FORM: AboutMeForm = {
  bio: "",
  profileImageUrl: "",
  yearsOfExperience: "",
  linkedIn: "",
  instagram: "",
  x: "",
  facebook: "",
};

const EMPTY_FEEDBACK: FeedbackState = {
  message: "",
  type: "",
};

/**
 * Apresenta uma secção do formulário
 * com título, descrição e conteúdo.
 */
function Section({
  title,
  description,
  children,
}: SectionProps) {
  return (
    <section className="overflow-hidden rounded-2xl border border-white/10 bg-slate-900">
      <div className="border-b border-white/5 px-6 py-4">
        <h2 className="text-sm font-semibold text-white">
          {title}
        </h2>

        {description && (
          <p className="mt-0.5 text-xs text-slate-500">
            {description}
          </p>
        )}
      </div>

      <div className="p-6">
        {children}
      </div>
    </section>
  );
}

/**
 * Campo reutilizável para os dados
 * do perfil do consultor.
 */
function Field({
  id,
  label,
  value,
  onChange,
  placeholder,
  type = "text",
  hint,
  min,
}: FieldProps) {
  return (
    <div>
      <label
        htmlFor={id}
        className="mb-1.5 block text-xs font-medium text-slate-400"
      >
        {label}
      </label>

      <input
        id={id}
        type={type}
        value={value}
        onChange={onChange}
        placeholder={placeholder}
        min={min}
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

/**
 * Apresenta mensagens de sucesso
 * ou de erro ao utilizador.
 */
function Feedback({
  message,
  type,
}: FeedbackState) {
  if (!message) {
    return null;
  }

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

export default function AdminAboutMe() {
  const { user, token } = useAuth();

  const userId = user?.userId;

  const [formData, setFormData] =
    useState<AboutMeForm>({ ...EMPTY_FORM });

  const [isNew, setIsNew] =
    useState<boolean>(true);

  const [loading, setLoading] =
    useState<boolean>(true);

  const [saving, setSaving] =
    useState<boolean>(false);

  const [feedback, setFeedback] =
    useState<FeedbackState>(EMPTY_FEEDBACK);

  useEffect(() => {
    if (userId == null || !token) {
      return;
    }

    const controller = new AbortController();

    const fetchProfile = async (): Promise<void> => {
      setLoading(true);

      try {
        const response = await fetch(
          `${API_BASE}/AboutMe?userId=${userId}`,
          {
            headers: {
              Authorization: `Bearer ${token}`,
            },
            signal: controller.signal,
          }
        );

        // Não existe perfil: criar um novo.
        if (response.status === 404) {
          if (!controller.signal.aborted) {
            setFormData({ ...EMPTY_FORM });
            setIsNew(true);
            setFeedback(EMPTY_FEEDBACK);
          }

          return;
        }

        if (!response.ok) {
          throw new Error(
            "Não foi possível carregar o perfil."
          );
        }

        const data: AboutMeResponse =
          await response.json();

        if (controller.signal.aborted) {
          return;
        }

        // Converte os dados da API
        // para os campos do formulário.
        setFormData({
          bio: data.bio ?? "",
          profileImageUrl:
            data.profileImageUrl ?? "",
          yearsOfExperience:
            data.yearsOfExperience?.toString() ?? "",
          linkedIn: data.socialUrl_Linkedin ?? "",
          instagram: data.socialUrl_Instagram ?? "",
          x: data.socialUrl_X ?? "",
          facebook: data.socialUrl_Facebook ?? "",
        });

        setIsNew(false);
        setFeedback(EMPTY_FEEDBACK);
      } catch (error: unknown) {
        if (controller.signal.aborted) {
          return;
        }

        console.error(
          "Erro ao carregar o perfil:",
          error
        );

        setFeedback({
          message:
            "Não foi possível carregar o perfil.",
          type: "error",
        });
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    };

    void fetchProfile();

    return () => {
      controller.abort();
    };
  }, [userId, token]);

  /**
   * Atualiza um campo do formulário,
   * preservando os restantes valores.
   */
  const updateField = (
    field: keyof AboutMeForm,
    value: string
  ): void => {
    setFormData((current) => ({
      ...current,
      [field]: value,
    }));
  };

  const handleSubmit = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (saving) {
      return;
    }

    if (userId == null || !token) {
      setFeedback({
        message:
          "É necessário iniciar sessão para guardar o perfil.",
        type: "error",
      });

      return;
    }

    const yearsOfExperience = Number(
      formData.yearsOfExperience
    );

    if (
      !Number.isInteger(yearsOfExperience) ||
      yearsOfExperience < 0
    ) {
      setFeedback({
        message:
          "Introduza um número válido de anos de experiência.",
        type: "error",
      });

      return;
    }

    setSaving(true);
    setFeedback(EMPTY_FEEDBACK);

    try {
      const url = isNew
        ? `${API_BASE}/AboutMe`
        : `${API_BASE}/AboutMe/${userId}`;

      const method = isNew ? "POST" : "PUT";

      const response = await fetch(url, {
        method,
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${token}`,
        },
        body: JSON.stringify({
          userId,
          bio: formData.bio.trim(),
          profileImageUrl:
            formData.profileImageUrl.trim() || null,
          yearsOfExperience,
          linkedIn: formData.linkedIn.trim() || null,
          instagram: formData.instagram.trim() || null,
          x: formData.x.trim() || null,
          facebook: formData.facebook.trim() || null,
        }),
      });

      if (!response.ok) {
        const errorMessage =
          await response.text();

        throw new Error(
          errorMessage ||
            "Não foi possível guardar o perfil."
        );
      }

      setIsNew(false);

      setFeedback({
        message:
          'Perfil "Sobre Mim" guardado com sucesso.',
        type: "success",
      });
    } catch (error: unknown) {
      setFeedback({
        message:
          error instanceof Error
            ? error.message
            : "Erro ao guardar o perfil.",
        type: "error",
      });
    } finally {
      setSaving(false);
    }
  };

  if (userId == null || !token) {
    return (
      <div
        role="alert"
        className="max-w-2xl rounded-2xl border border-white/10 bg-slate-900 p-6 text-sm text-slate-300"
      >
        Não foi possível identificar a sessão
        do utilizador.
      </div>
    );
  }

  if (loading) {
    return (
      <div
        role="status"
        aria-label="A carregar o perfil"
        className="max-w-2xl space-y-4"
      >
        {[1, 2, 3].map((item) => (
          <div
            key={item}
            className="h-32 animate-pulse rounded-2xl bg-white/5"
          />
        ))}
      </div>
    );
  }

  return (
    <div className="max-w-2xl space-y-6">

      {/* CABEÇALHO */}
      <div>
        <h1 className="text-2xl font-bold text-white">
          Sobre Mim
        </h1>

        <p className="mt-1 text-sm text-slate-500">
          Este conteúdo aparece na página
          pública "Sobre Mim" do site.
        </p>
      </div>

      <form
        onSubmit={(event) =>
          void handleSubmit(event)
        }
        className="space-y-6"
      >
        <Section
          title="Biografia"
          description="Apresentação que os visitantes veem na página pública."
        >
          <div className="space-y-4">

            <div>
              <label
                htmlFor="about-me-bio"
                className="mb-1.5 block text-xs font-medium text-slate-400"
              >
                Bio
              </label>

              <textarea
                id="about-me-bio"
                value={formData.bio}
                onChange={(event) =>
                  updateField(
                    "bio",
                    event.target.value
                  )
                }
                placeholder="Fale sobre o seu percurso, experiência e abordagem ao mercado imobiliário..."
                rows={6}
                className="w-full resize-none rounded-xl border border-white/10 bg-slate-950 px-4 py-3 text-sm text-white placeholder-slate-600 focus:border-orange-500 focus:outline-none"
              />
            </div>

            <Field
              id="about-me-experience"
              label="Anos de experiência"
              type="number"
              min={0}
              value={formData.yearsOfExperience}
              onChange={(event) =>
                updateField(
                  "yearsOfExperience",
                  event.target.value
                )
              }
              placeholder="10"
            />

            <Field
              id="about-me-image"
              label="URL da foto de perfil"
              type="url"
              value={formData.profileImageUrl}
              onChange={(event) =>
                updateField(
                  "profileImageUrl",
                  event.target.value
                )
              }
              placeholder="https://..."
            />

          </div>
        </Section>

        <Section
          title="Redes sociais"
          description="Links opcionais que aparecem na página pública."
        >
          <div className="space-y-4">

            <Field
              id="about-me-linkedin"
              label="LinkedIn"
              type="url"
              value={formData.linkedIn}
              onChange={(event) =>
                updateField(
                  "linkedIn",
                  event.target.value
                )
              }
              placeholder="https://linkedin.com/in/..."
            />

            <Field
              id="about-me-instagram"
              label="Instagram"
              type="url"
              value={formData.instagram}
              onChange={(event) =>
                updateField(
                  "instagram",
                  event.target.value
                )
              }
              placeholder="https://instagram.com/..."
            />

            <Field
              id="about-me-x"
              label="X (Twitter)"
              type="url"
              value={formData.x}
              onChange={(event) =>
                updateField(
                  "x",
                  event.target.value
                )
              }
              placeholder="https://x.com/..."
            />

            <Field
              id="about-me-facebook"
              label="Facebook"
              type="url"
              value={formData.facebook}
              onChange={(event) =>
                updateField(
                  "facebook",
                  event.target.value
                )
              }
              placeholder="https://facebook.com/..."
            />

          </div>
        </Section>

        <Feedback {...feedback} />

        <button
          type="submit"
          disabled={saving || Boolean(feedback.message && feedback.type === "error" && feedback.message.includes("carregar o perfil"))}
          className="rounded-xl bg-orange-500 px-5 py-2.5 text-sm font-medium text-white transition-all hover:bg-orange-600 disabled:cursor-not-allowed disabled:opacity-50"
        >
          {saving
            ? "A guardar..."
            : isNew
              ? "Criar perfil"
              : "Guardar alterações"}
        </button>
      </form>
    </div>
  );
}
