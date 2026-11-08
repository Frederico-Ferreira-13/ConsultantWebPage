import { useState } from "react";

import type {
  ChangeEvent,
  ChangeEventHandler,
  FormEvent,
  ReactNode,
} from "react";

import { useAuth } from "../../context/useAuth";
import { API_BASE_URL as API_BASE } from "../../config/api";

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

function Section({
  title,
  description,
  children,
}: SectionProps) {
  return (
    <section className="overflow-hidden rounded-2xl border border-slate-200 bg-white">
      <div className="border-b border-slate-100 px-6 py-4">
        <h2 className="text-sm font-semibold text-slate-900">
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
      <label
        htmlFor={id}
        className="mb-1.5 block text-xs font-medium text-slate-700"
      >
        {label}
      </label>

      <input
        id={id}
        type={type}
        value={value}
        onChange={onChange}
        placeholder={placeholder}
        required={required}
        autoComplete={autoComplete}
        className="w-full rounded-xl border border-slate-200 px-4 py-2.5 text-sm text-slate-900 transition-colors focus:border-orange-400 focus:outline-none"
      />

      {hint && (
        <p className="mt-1 text-xs text-slate-400">
          {hint}
        </p>
      )}
    </div>
  );
}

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
          ? "text-red-500"
          : "text-emerald-600"
      }`}
    >
      {type === "success" ? "✓ " : "✕ "}
      {message}
    </p>
  );
}

function getErrorMessage(
  error: unknown,
  fallback: string
): string {
  return error instanceof Error
    ? error.message || fallback
    : fallback;
}

export default function Settings() {
  const { user, token } = useAuth();

  const userId = user?.userId;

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

  const [photoPreview, setPhotoPreview] =
    useState<string | null>(null);

  const [photoFeedback, setPhotoFeedback] =
    useState<FeedbackState>({
      ...EMPTY_FEEDBACK,
    });

  const displayName =
    user?.userName || "Utilizador";

  const userInitial =
    displayName.charAt(0).toUpperCase();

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

    if (!file.type.startsWith("image/")) {
      setPhotoFeedback({
        message:
          "Selecione um ficheiro de imagem válido.",
        type: "error",
      });

      event.target.value = "";
      return;
    }

    if (file.size > MAX_PHOTO_SIZE) {
      setPhotoFeedback({
        message:
          "A imagem não pode exceder 2 MB.",
        type: "error",
      });

      event.target.value = "";
      return;
    }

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

  const handleProfileSave = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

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

    const email = profileData.email.trim();
    const userName =
      profileData.userName.trim();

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
      const response = await fetch(
        `${API_BASE}/users/${userId}`,
        {
          method: "PUT",
          headers: {
            "Content-Type":
              "application/json",
            Authorization:
              `Bearer ${token}`,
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

      if (!response.ok) {
        const errorText =
          await response.text();

        throw new Error(
          errorText ||
            "Não foi possível atualizar o perfil."
        );
      }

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

  const handlePasswordSave = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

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

    if (!passwordData.oldPassword) {
      setPasswordFeedback({
        message:
          "Introduza a password atual.",
        type: "error",
      });

      return;
    }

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
      const response = await fetch(
        `${API_BASE}/users/${userId}/password`,
        {
          method: "PATCH",
          headers: {
            "Content-Type":
              "application/json",
            Authorization:
              `Bearer ${token}`,
          },
          body: JSON.stringify({
            oldPassword:
              passwordData.oldPassword,
            newPassword:
              passwordData.newPassword,
          }),
        }
      );

      if (!response.ok) {
        const errorText =
          await response.text();

        throw new Error(
          errorText ||
            "Não foi possível alterar a password."
        );
      }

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

  if (userId == null || !token) {
    return (
      <div
        role="alert"
        className="max-w-2xl rounded-2xl border border-slate-200 bg-white p-6 text-sm text-slate-600"
      >
        É necessário iniciar sessão para
        gerir as definições da sua conta.
      </div>
    );
  }

  return (
    <div className="max-w-2xl space-y-6">

      {/* CABEÇALHO */}
      <div className="mb-8">
        <h1 className="text-2xl font-bold text-slate-900">
          Definições
        </h1>

        <p className="mt-1 text-sm text-slate-500">
          Gira os seus dados pessoais
          e credenciais de acesso.
        </p>
      </div>

      {/* =====================================
          FOTO DE PERFIL
         ===================================== */}

      <Section
        title="Foto de perfil"
        description="Imagem visível no seu perfil. Máximo 2 MB."
      >
        <div className="flex items-center gap-6">

          {/* PRÉ-VISUALIZAÇÃO */}
          <div className="flex h-20 w-20 shrink-0 items-center justify-center overflow-hidden rounded-2xl border border-slate-200 bg-slate-100">
            {photoPreview ? (
              <img
                src={photoPreview}
                alt="Pré-visualização da foto de perfil"
                className="h-full w-full object-cover"
              />
            ) : (
              <span className="text-2xl font-black text-slate-400">
                {userInitial}
              </span>
            )}
          </div>

          {/* SELECIONAR IMAGEM */}
          <div>
            <label
              htmlFor="profile-photo"
              className="inline-block cursor-pointer rounded-lg border border-slate-200 bg-slate-100 px-4 py-2 text-xs font-medium text-slate-700 transition-colors hover:bg-slate-200"
            >
              Escolher imagem
            </label>

            <input
              id="profile-photo"
              type="file"
              accept="image/*"
              className="sr-only"
              onChange={
                handlePhotoChange
              }
            />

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
        description="Atualize o seu email e nome de utilizador."
      >
        <form
          onSubmit={(event) =>
            void handleProfileSave(event)
          }
          className="space-y-4"
        >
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
                  email:
                    event.target.value,
                })
              )
            }
            placeholder="o-seu@email.pt"
          />

          <Field
            id="settings-username"
            label="Nome de utilizador"
            required
            autoComplete="username"
            value={
              profileData.userName
            }
            onChange={(event) =>
              setProfileData(
                (current) => ({
                  ...current,
                  userName:
                    event.target.value,
                })
              )
            }
            placeholder="username"
          />

          <Feedback
            {...profileFeedback}
          />

          <button
            type="submit"
            disabled={profileLoading}
            className="rounded-xl bg-orange-500 px-5 py-2.5 text-sm font-medium text-white transition-all hover:bg-orange-600 disabled:opacity-50"
          >
            {profileLoading
              ? "A guardar..."
              : "Guardar alterações"}
          </button>
        </form>
      </Section>

      {/* =====================================
          ALTERAR PASSWORD
         ===================================== */}

      <Section
        title="Alterar password"
        description="Escolha uma password segura com pelo menos 8 caracteres."
      >
        <form
          onSubmit={(event) =>
            void handlePasswordSave(
              event
            )
          }
          className="space-y-4"
        >
          {/* PASSWORD ATUAL */}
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
                  oldPassword:
                    event.target.value,
                })
              )
            }
            placeholder="••••••••"
          />

          {/* NOVA PASSWORD */}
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
                  newPassword:
                    event.target.value,
                })
              )
            }
            placeholder="••••••••"
            hint="Mínimo de 8 caracteres."
          />

          {/* CONFIRMAÇÃO */}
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
                  confirmPassword:
                    event.target.value,
                })
              )
            }
            placeholder="••••••••"
          />

          <Feedback
            {...passwordFeedback}
          />

          <button
            type="submit"
            disabled={passwordLoading}
            className="rounded-xl bg-orange-500 px-5 py-2.5 text-sm font-medium text-white transition-all hover:bg-orange-600 disabled:opacity-50"
          >
            {passwordLoading
              ? "A alterar..."
              : "Alterar password"}
          </button>
        </form>
      </Section>
    </div>
  );
}