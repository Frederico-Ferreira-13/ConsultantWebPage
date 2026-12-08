import { useState } from "react";

import type {
  ChangeEvent,
  ChangeEventHandler,
  FormEvent,
  ReactNode,
} from "react";

import { useAuth } from "../../features/auth/hooks/useAuth";
import { API_BASE_URL as API_BASE } from "../../config/api";

// ==========================================
// TIPOS E INTERFACES
// ==========================================

interface SectionProps {
  title: string;
  description?: string;
  children: ReactNode;
}

interface FieldProps {
  id: string;
  label: string;
  type?: string;
  value: string;
  onChange: ChangeEventHandler<HTMLInputElement>;
  placeholder?: string;
  hint?: string;
  required?: boolean;
  autoComplete?: string;
}

type FeedbackType = "success" | "error" | "";

interface FeedbackState {
  message: string;
  type: FeedbackType;
}

interface ProfileForm {
  email: string;
  userName: string;
}

interface PasswordForm {
  oldPassword: string;
  newPassword: string;
  confirmPassword: string;
}

// ==========================================
// CONSTANTES
// ==========================================

const MAX_PHOTO_SIZE = 2 * 1024 * 1024;

const EMPTY_FEEDBACK: FeedbackState = {
  message: "",
  type: "",
};

const EMPTY_PASSWORD: PasswordForm = {
  oldPassword: "",
  newPassword: "",
  confirmPassword: "",
};

// ==========================================
// COMPONENTE SECTION
// ==========================================

/**
 * Componente reutilizável para apresentar
 * as diferentes secções das definições.
 *
 * Segue a identidade visual oficial:
 * - Fundo branco.
 * - Bordas azul-escuro suaves.
 * - Títulos em primary.
 * - Descrições em primary com opacidade.
 */
function Section({
  title,
  description,
  children,
}: SectionProps) {
  return (
    <section className="overflow-hidden rounded-2xl border border-primary/10 bg-background shadow-sm transition-shadow duration-300 hover:shadow-md">

      {/* CABEÇALHO DA SECÇÃO */}
      <div className="border-b border-primary/10 bg-surface/20 px-6 py-5">
        <h2 className="text-sm font-bold text-primary">
          {title}
        </h2>

        {description && (
          <p className="mt-1 text-xs leading-relaxed text-primary/60">
            {description}
          </p>
        )}
      </div>

      {/* CONTEÚDO */}
      <div className="p-6">
        {children}
      </div>
    </section>
  );
}

// ==========================================
// COMPONENTE FIELD
// ==========================================

/**
 * Campo reutilizável para os formulários
 * de dados pessoais e alteração de password.
 *
 * Os campos utilizam um fundo neutro
 * e destaque cobre quando recebem foco.
 */
function Field({
  id,
  label,
  type = "text",
  value,
  onChange,
  placeholder,
  hint,
  required = false,
  autoComplete,
}: FieldProps) {
  return (
    <div>
      {/* LABEL */}
      <label
        htmlFor={id}
        className="mb-2 block text-xs font-semibold text-primary/75"
      >
        {label}
      </label>

      {/* INPUT */}
      <input
        id={id}
        type={type}
        value={value}
        onChange={onChange}
        placeholder={placeholder}
        required={required}
        autoComplete={autoComplete}
        className="w-full rounded-xl border border-primary/15 bg-surface/20 px-4 py-3 text-sm text-primary placeholder:text-primary/35 transition-all duration-300 focus:border-accent focus:bg-background focus:ring-2 focus:ring-accent/15 focus:outline-none"
      />

      {/* TEXTO DE AJUDA */}
      {hint && (
        <p className="mt-2 text-xs text-primary/50">
          {hint}
        </p>
      )}
    </div>
  );
}

// ==========================================
// COMPONENTE FEEDBACK
// ==========================================

/**
 * Apresenta as mensagens de sucesso
 * e erro devolvidas pelas operações.
 *
 * Mantém o verde para sucesso
 * e o vermelho para erro.
 */
function Feedback({
  message,
  type,
}: FeedbackState) {
  if (!message) {
    return null;
  }

  const isError = type === "error";

  return (
    <div
      role={isError ? "alert" : "status"}
      className={`mt-3 flex items-start gap-2 rounded-xl border px-4 py-3 text-xs leading-relaxed ${
        isError
          ? "border-red-200 bg-red-50 text-red-700"
          : "border-emerald-200 bg-emerald-50 text-emerald-700"
      }`}
    >
      {/* ÍCONE */}
      <span
        className="shrink-0 font-bold"
        aria-hidden="true"
      >
        {isError ? "✕" : "✓"}
      </span>

      {/* MENSAGEM */}
      <span>{message}</span>
    </div>
  );
}

// ==========================================
// TRATAMENTO DE ERROS
// ==========================================

/**
 * Extrai a mensagem de uma exceção
 * e apresenta uma mensagem alternativa
 * caso o erro seja desconhecido.
 */
function getErrorMessage(
  error: unknown,
  fallback: string
): string {
  return error instanceof Error
    ? error.message || fallback
    : fallback;
}

// ==========================================
// PÁGINA SETTINGS
// ==========================================

/**
 * Página de definições do utilizador.
 *
 * Funcionalidades:
 * - Selecionar fotografia de perfil.
 * - Atualizar email.
 * - Atualizar nome de utilizador.
 * - Alterar password.
 *
 * A autenticação e as operações à API
 * mantêm a implementação existente.
 */
export default function Settings() {
  const { user, token } = useAuth();

  const userId = user?.userId;

  // ========================================
  // DADOS DO PERFIL
  // ========================================

  const [profileData, setProfileData] =
    useState<ProfileForm>({
      email: user?.email ?? "",
      userName: user?.userName ?? "",
    });

  const [profileFeedback, setProfileFeedback] =
    useState<FeedbackState>({
      ...EMPTY_FEEDBACK,
    });

  const [profileLoading, setProfileLoading] =
    useState<boolean>(false);

  // ========================================
  // DADOS DA PASSWORD
  // ========================================

  const [passwordData, setPasswordData] =
    useState<PasswordForm>({
      ...EMPTY_PASSWORD,
    });

  const [passwordFeedback, setPasswordFeedback] =
    useState<FeedbackState>({
      ...EMPTY_FEEDBACK,
    });

  const [passwordLoading, setPasswordLoading] =
    useState<boolean>(false);

  // ========================================
  // FOTOGRAFIA DE PERFIL
  // ========================================

  const [photoPreview, setPhotoPreview] =
    useState<string | null>(null);

  const [photoFeedback, setPhotoFeedback] =
    useState<FeedbackState>({
      ...EMPTY_FEEDBACK,
    });

  // ========================================
  // IDENTIFICAÇÃO DO UTILIZADOR
  // ========================================

  const displayName =
    user?.userName || "Utilizador";

  const userInitial =
    displayName.charAt(0).toUpperCase();

  // ========================================
  // SELECIONAR FOTOGRAFIA
  // ========================================

  /**
   * Valida a imagem selecionada.
   *
   * Regras:
   * - O ficheiro deve ser uma imagem.
   * - O tamanho máximo é 2 MB.
   * - A imagem é convertida para Data URL.
   *
   * A imagem apenas é enviada ao servidor
   * quando o perfil é guardado.
   */
  const handlePhotoChange = (
    event: ChangeEvent<HTMLInputElement>
  ): void => {
    const file = event.target.files?.[0];

    if (!file) {
      return;
    }

    setPhotoFeedback({
      ...EMPTY_FEEDBACK,
    });

    // ======================================
    // VALIDAR FORMATO
    // ======================================

    if (!file.type.startsWith("image/")) {
      setPhotoFeedback({
        message:
          "Selecione um ficheiro de imagem válido.",
        type: "error",
      });

      event.target.value = "";
      return;
    }

    // ======================================
    // VALIDAR TAMANHO
    // ======================================

    if (file.size > MAX_PHOTO_SIZE) {
      setPhotoFeedback({
        message:
          "A imagem não pode exceder 2 MB.",
        type: "error",
      });

      event.target.value = "";
      return;
    }

    // ======================================
    // LER FICHEIRO
    // ======================================

    const reader = new FileReader();

    reader.onload = () => {
      if (
        typeof reader.result !== "string"
      ) {
        setPhotoFeedback({
          message:
            "Não foi possível ler a imagem.",
          type: "error",
        });

        return;
      }

      setPhotoPreview(reader.result);

      setPhotoFeedback({
        message:
          "Imagem selecionada. Guarde as alterações para aplicar.",
        type: "success",
      });
    };

    reader.onerror = () => {
      setPhotoFeedback({
        message:
          "Ocorreu um erro ao ler a imagem.",
        type: "error",
      });
    };

    reader.readAsDataURL(file);
  };

  // ========================================
  // GUARDAR DADOS PESSOAIS
  // ========================================

  /**
   * Atualiza os dados do utilizador.
   *
   * Endpoint:
   * PUT /users/{userId}
   *
   * Mantemos o contrato de dados
   * utilizado pelo componente original.
   */
  const handleProfileSave = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    // ======================================
    // VALIDAR AUTENTICAÇÃO
    // ======================================

    if (userId == null || !token) {
      setProfileFeedback({
        message:
          "Não foi possível identificar o utilizador autenticado.",
        type: "error",
      });

      return;
    }

    if (profileLoading) {
      return;
    }

    // ======================================
    // NORMALIZAR DADOS
    // ======================================

    const email =
      profileData.email.trim();

    const userName =
      profileData.userName.trim();

    // ======================================
    // VALIDAR CAMPOS
    // ======================================

    if (!email || !userName) {
      setProfileFeedback({
        message:
          "Preencha o email e o nome de utilizador.",
        type: "error",
      });

      return;
    }

    setProfileLoading(true);

    setProfileFeedback({
      ...EMPTY_FEEDBACK,
    });

    try {
      // ====================================
      // ATUALIZAR PERFIL NA API
      // ====================================

      const response = await fetch(
        `${API_BASE}/users/${userId}`,
        {
          method: "PUT",

          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`,
          },

          body: JSON.stringify({
            userName,
            email,
            phone: null,
            profilePicture:
              photoPreview ?? null,
            facebookUrl: null,
            instagramUrl: null,
            xUrl: null,
          }),
        }
      );

      // ====================================
      // VERIFICAR RESPOSTA
      // ====================================

      if (!response.ok) {
        const errorText =
          await response.text();

        throw new Error(
          errorText ||
            "Não foi possível atualizar o perfil."
        );
      }

      // ====================================
      // ATUALIZAR ESTADO LOCAL
      // ====================================

      setProfileData({
        userName,
        email,
      });

      setProfileFeedback({
        message:
          "Perfil atualizado com sucesso.",
        type: "success",
      });

      setPhotoFeedback({
        ...EMPTY_FEEDBACK,
      });
    } catch (error: unknown) {
      console.error(
        "Erro ao atualizar o perfil:",
        error
      );

      setProfileFeedback({
        message: getErrorMessage(
          error,
          "Erro ao atualizar o perfil."
        ),
        type: "error",
      });
    } finally {
      setProfileLoading(false);
    }
  };

  // ========================================
  // ALTERAR PASSWORD
  // ========================================

  /**
   * Atualiza a password do utilizador.
   *
   * Endpoint:
   * PATCH /users/{userId}/password
   *
   * Valida:
   * - Password atual.
   * - Confirmação da nova password.
   * - Comprimento mínimo de 8 caracteres.
   */
  const handlePasswordSave = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    // ======================================
    // VALIDAR AUTENTICAÇÃO
    // ======================================

    if (userId == null || !token) {
      setPasswordFeedback({
        message:
          "Não foi possível identificar o utilizador autenticado.",
        type: "error",
      });

      return;
    }

    if (passwordLoading) {
      return;
    }

    setPasswordFeedback({
      ...EMPTY_FEEDBACK,
    });

    // ======================================
    // VALIDAR PASSWORD ATUAL
    // ======================================

    if (!passwordData.oldPassword) {
      setPasswordFeedback({
        message:
          "Introduza a password atual.",
        type: "error",
      });

      return;
    }

    // ======================================
    // VALIDAR CONFIRMAÇÃO
    // ======================================

    if (
      passwordData.newPassword !==
      passwordData.confirmPassword
    ) {
      setPasswordFeedback({
        message:
          "As passwords não coincidem.",
        type: "error",
      });

      return;
    }

    // ======================================
    // VALIDAR COMPRIMENTO
    // ======================================

    if (
      passwordData.newPassword.length < 8
    ) {
      setPasswordFeedback({
        message:
          "A nova password deve ter pelo menos 8 caracteres.",
        type: "error",
      });

      return;
    }

    setPasswordLoading(true);

    try {
      // ====================================
      // ENVIAR PEDIDO À API
      // ====================================

      const response = await fetch(
        `${API_BASE}/users/${userId}/password`,
        {
          method: "PATCH",

          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`,
          },

          body: JSON.stringify({
            oldPassword:
              passwordData.oldPassword,
            newPassword:
              passwordData.newPassword,
          }),
        }
      );

      // ====================================
      // VERIFICAR RESPOSTA
      // ====================================

      if (!response.ok) {
        const errorText =
          await response.text();

        throw new Error(
          errorText ||
            "Não foi possível alterar a password."
        );
      }

      // ====================================
      // CONFIRMAR SUCESSO
      // ====================================

      setPasswordFeedback({
        message:
          "Password alterada com sucesso.",
        type: "success",
      });

      setPasswordData({
        ...EMPTY_PASSWORD,
      });
    } catch (error: unknown) {
      console.error(
        "Erro ao alterar a password:",
        error
      );

      setPasswordFeedback({
        message: getErrorMessage(
          error,
          "Erro ao alterar a password."
        ),
        type: "error",
      });
    } finally {
      setPasswordLoading(false);
    }
  };

  // ========================================
  // SESSÃO INDISPONÍVEL
  // ========================================

  if (userId == null || !token) {
    return (
      <div
        role="alert"
        className="max-w-2xl rounded-2xl border border-primary/10 bg-background p-6 text-sm text-primary/70 shadow-sm"
      >
        É necessário iniciar sessão para
        gerir as definições da sua conta.
      </div>
    );
  }

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="max-w-2xl space-y-6">

      {/* =====================================
          CABEÇALHO DA PÁGINA
         ===================================== */}

      <header className="mb-8">

        {/* IDENTIFICAÇÃO */}
        <span className="mb-3 inline-block text-xs font-bold tracking-widest text-accent uppercase">
          A minha conta
        </span>

        {/* TÍTULO */}
        <h1 className="text-3xl font-black tracking-tight text-primary">
          Definições
        </h1>

        {/* DESCRIÇÃO */}
        <p className="mt-2 text-sm leading-relaxed text-primary/60">
          Gira os seus dados pessoais,
          a fotografia de perfil e as
          credenciais de acesso.
        </p>
      </header>

      {/* =====================================
          FOTOGRAFIA DE PERFIL
         ===================================== */}

      <Section
        title="Foto de perfil"
        description="Personalize a imagem associada à sua conta. Tamanho máximo de 2 MB."
      >
        <div className="flex flex-col gap-5 sm:flex-row sm:items-center">

          {/* =================================
              PRÉ-VISUALIZAÇÃO
             ================================= */}

          <div className="flex h-24 w-24 shrink-0 items-center justify-center overflow-hidden rounded-2xl border border-accent/25 bg-accent/10 shadow-sm">

            {photoPreview ? (
              <img
                src={photoPreview}
                alt="Pré-visualização da foto de perfil"
                className="h-full w-full object-cover"
              />
            ) : (
              <span className="text-3xl font-black text-accent">
                {userInitial}
              </span>
            )}
          </div>

          {/* =================================
              SELECIONAR IMAGEM
             ================================= */}

          <div className="space-y-2">

            {/* BOTÃO DE SELEÇÃO */}
            <label
              htmlFor="profile-photo"
              className="inline-flex cursor-pointer items-center gap-2 rounded-xl border border-accent/30 bg-accent/10 px-5 py-2.5 text-xs font-semibold text-accent transition-all duration-300 hover:border-accent hover:bg-accent hover:text-white"
            >
              {/* ÍCONE */}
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
                  strokeWidth="1.5"
                  d="M3 7h4l2-3h6l2 3h4v12H3V7z"
                />

                <circle
                  cx="12"
                  cy="13"
                  r="3"
                  strokeWidth="1.5"
                />
              </svg>

              Escolher imagem
            </label>

            {/* INPUT DE FICHEIRO */}
            <input
              id="profile-photo"
              type="file"
              accept="image/*"
              className="sr-only"
              onChange={handlePhotoChange}
            />

            {/* INFORMAÇÃO */}
            <p className="text-xs text-primary/50">
              Formato de imagem, até 2 MB.
            </p>

            {/* FEEDBACK */}
            <Feedback
              {...photoFeedback}
            />
          </div>
        </div>
      </Section>

      {/* =====================================
          DADOS PESSOAIS
         ===================================== */}

      <Section
        title="Dados pessoais"
        description="Atualize o email e o nome de utilizador associados à sua conta."
      >
        <form
          onSubmit={(event) =>
            void handleProfileSave(event)
          }
          className="space-y-5"
        >
          {/* =================================
              EMAIL
             ================================= */}

          <Field
            id="settings-email"
            label="Email"
            type="email"
            autoComplete="email"
            required
            value={profileData.email}
            onChange={(event) =>
              setProfileData(
                (current) => ({
                  ...current,
                  email: event.target.value,
                })
              )
            }
            placeholder="o-seu@email.pt"
          />

          {/* =================================
              NOME DE UTILIZADOR
             ================================= */}

          <Field
            id="settings-username"
            label="Nome de utilizador"
            required
            autoComplete="username"
            value={profileData.userName}
            onChange={(event) =>
              setProfileData(
                (current) => ({
                  ...current,
                  userName: event.target.value,
                })
              )
            }
            placeholder="Nome de utilizador"
          />

          {/* FEEDBACK */}
          <Feedback
            {...profileFeedback}
          />

          {/* =================================
              GUARDAR ALTERAÇÕES
             ================================= */}

          <div className="flex justify-end border-t border-primary/10 pt-5">

            <button
              type="submit"
              disabled={profileLoading}
              className="inline-flex items-center justify-center gap-2 rounded-xl bg-accent px-6 py-3 text-sm font-semibold text-white shadow-sm transition-all duration-300 hover:bg-primary hover:shadow-md disabled:cursor-not-allowed disabled:opacity-50"
            >
              {/* ÍCONE */}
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
                  strokeWidth="1.5"
                  d="M5 4h12l3 3v13H4V4h1zm3 0v6h8V4M8 20v-7h8v7"
                />
              </svg>

              {profileLoading
                ? "A guardar..."
                : "Guardar alterações"}
            </button>
          </div>
        </form>
      </Section>

      {/* =====================================
          ALTERAR PASSWORD
         ===================================== */}

      <Section
        title="Alterar password"
        description="Proteja a sua conta com uma password segura de pelo menos 8 caracteres."
      >
        <form
          onSubmit={(event) =>
            void handlePasswordSave(event)
          }
          className="space-y-5"
        >
          {/* =================================
              PASSWORD ATUAL
             ================================= */}

          <Field
            id="settings-old-password"
            label="Password atual"
            type="password"
            autoComplete="current-password"
            required
            value={
              passwordData.oldPassword
            }
            onChange={(event) =>
              setPasswordData(
                (current) => ({
                  ...current,
                  oldPassword: event.target.value,
                })
              )
            }
            placeholder="••••••••"
          />

          {/* =================================
              NOVA PASSWORD
             ================================= */}

          <Field
            id="settings-new-password"
            label="Nova password"
            type="password"
            autoComplete="new-password"
            required
            value={
              passwordData.newPassword
            }
            onChange={(event) =>
              setPasswordData(
                (current) => ({
                  ...current,
                  newPassword: event.target.value,
                })
              )
            }
            placeholder="••••••••"
            hint="A nova password deve ter pelo menos 8 caracteres."
          />

          {/* =================================
              CONFIRMAÇÃO DA PASSWORD
             ================================= */}

          <Field
            id="settings-confirm-password"
            label="Confirmar nova password"
            type="password"
            autoComplete="new-password"
            required
            value={
              passwordData.confirmPassword
            }
            onChange={(event) =>
              setPasswordData(
                (current) => ({
                  ...current,
                  confirmPassword: event.target.value,
                })
              )
            }
            placeholder="••••••••"
          />

          {/* FEEDBACK */}
          <Feedback
            {...passwordFeedback}
          />

          {/* =================================
              ALTERAR PASSWORD
             ================================= */}

          <div className="flex justify-end border-t border-primary/10 pt-5">

            <button
              type="submit"
              disabled={passwordLoading}
              className="inline-flex items-center justify-center gap-2 rounded-xl bg-accent px-6 py-3 text-sm font-semibold text-white shadow-sm transition-all duration-300 hover:bg-primary hover:shadow-md disabled:cursor-not-allowed disabled:opacity-50"
            >
              {/* ÍCONE */}
              <svg
                className="h-4 w-4"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
                aria-hidden="true"
              >
                <rect
                  x="5"
                  y="10"
                  width="14"
                  height="11"
                  rx="2"
                  strokeWidth="1.5"
                />

                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth="1.5"
                  d="M8 10V7a4 4 0 118 0v3"
                />
              </svg>

              {passwordLoading
                ? "A alterar..."
                : "Alterar password"}
            </button>
          </div>
        </form>
      </Section>

      {/* =====================================
          NOTA DE SEGURANÇA
         ===================================== */}

      <div className="flex items-start gap-3 rounded-2xl border border-accent/20 bg-accent/5 p-5">

        {/* ÍCONE */}
        <svg
          className="mt-0.5 h-5 w-5 shrink-0 text-accent"
          fill="none"
          stroke="currentColor"
          viewBox="0 0 24 24"
          aria-hidden="true"
        >
          <path
            strokeLinecap="round"
            strokeLinejoin="round"
            strokeWidth="1.5"
            d="M12 3l8 4v5c0 5-3.5 8-8 9-4.5-1-8-4-8-9V7l8-4z"
          />

          <path
            strokeLinecap="round"
            strokeLinejoin="round"
            strokeWidth="1.5"
            d="M9 12l2 2 4-4"
          />
        </svg>

        {/* TEXTO */}
        <div>
          <p className="text-xs font-semibold text-primary">
            Segurança da sua conta
          </p>

          <p className="mt-1 text-xs leading-relaxed text-primary/60">
            Recomendamos que utilize uma password
            única e que não partilhe as suas
            credenciais de acesso com terceiros.
          </p>
        </div>
      </div>
    </div>
  );
}