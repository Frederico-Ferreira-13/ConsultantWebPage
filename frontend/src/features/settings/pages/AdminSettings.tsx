import {
  useCallback,
  useEffect,
  useRef,
  useState,
} from "react";

import type {
  ChangeEvent,
  ChangeEventHandler,
  FormEvent,
  ReactNode,
} from "react";

import { useAuth } from "../../features/auth/hooks/useAuth";
import { API_BASE_URL as API_BASE } from "../../config/api";
import { ROLES } from "../../config/roles";

// ==========================================
// INTERFACES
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

interface ConsultantForm {
  name: string;
  email: string;
  password: string;
}

interface PendingUser {
  userId: number;
  fullName?: string | null;
  name?: string | null;
  email: string;
  usersRoleId?: number | null;
  role?: string | null;
}

interface RoleBadgeProps {
  role?: string | null;
  roleId?: number | null;
}

// ==========================================
// CONSTANTES
// ==========================================

const EMPTY_FEEDBACK: FeedbackState = {
  message: "",
  type: "",
};

const EMPTY_PASSWORD: PasswordForm = {
  oldPassword: "",
  newPassword: "",
  confirmPassword: "",
};

const EMPTY_CONSULTANT: ConsultantForm = {
  name: "",
  email: "",
  password: "",
};

const MAX_PHOTO_SIZE = 2 * 1024 * 1024;

// ==========================================
// COMPONENTE SECTION
// ==========================================

function Section({
  title,
  description,
  children,
}: SectionProps) {
  return (
    <section className="overflow-hidden rounded-2xl border border-white/10 bg-primary">
      <div className="border-b border-white/10 px-6 py-4">
        <h2 className="text-sm font-semibold text-white">
          {title}
        </h2>

        {description && (
          <p className="mt-0.5 text-xs text-surface/60">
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

// ==========================================
// COMPONENTE FIELD
// ==========================================

function Field({
  id,
  label,
  type = "text",
  value,
  onChange,
  placeholder,
  hint,
  required = false,
}: FieldProps) {
  return (
    <div>
      <label
        htmlFor={id}
        className="mb-1.5 block text-xs font-medium text-surface/75"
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
        className="w-full rounded-xl border border-white/10 bg-white/5 px-4 py-2.5 text-sm text-white placeholder:text-surface/35 transition-colors focus:border-accent focus:ring-1 focus:ring-accent/20 focus:outline-none"
      />

      {hint && (
        <p className="mt-1 text-xs text-surface/45">
          {hint}
        </p>
      )}
    </div>
  );
}

// ==========================================
// COMPONENTE FEEDBACK
// ==========================================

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

// ==========================================
// COMPONENTE ROLE BADGE
// ==========================================

/**
 * Mostra a role textual quando existe.
 *
 * Não assume que os IDs numéricos
 * correspondem a ADMIN, CONSULTANT
 * ou CLIENT sem confirmação do Backend.
 */
function RoleBadge({
  role,
  roleId,
}: RoleBadgeProps) {
  let label = "Desconhecido";

  let color =
    "bg-white/5 text-surface/75 border-white/10";

  if (role === ROLES.ADMIN) {
    label = "Admin";
    color =
      "bg-accent/10 text-accent border-accent/25";
  } else if (role === ROLES.CONSULTANT) {
    label = "Consultor";
    color =
      "bg-blue-500/10 text-blue-400 border-blue-500/20";
  } else if (role === ROLES.CLIENT) {
    label = "Cliente";
  } else if (role) {
    label = role;
  } else if (roleId != null) {
    label = `Role ID ${roleId}`;
  }

  return (
    <span
      className={`rounded-full border px-2 py-0.5 text-[10px] font-semibold ${color}`}
    >
      {label}
    </span>
  );
}

// ==========================================
// VALIDAÇÃO DE UTILIZADORES
// ==========================================

function isPendingUser(
  value: unknown
): value is PendingUser {
  if (
    typeof value !== "object" ||
    value === null ||
    Array.isArray(value)
  ) {
    return false;
  }

  const item = value as Record<string, unknown>;

  return (
    typeof item.userId === "number" &&
    typeof item.email === "string" &&
    (
      item.fullName == null ||
      typeof item.fullName === "string"
    ) &&
    (
      item.name == null ||
      typeof item.name === "string"
    ) &&
    (
      item.role == null ||
      typeof item.role === "string"
    ) &&
    (
      item.usersRoleId == null ||
      typeof item.usersRoleId === "number"
    )
  );
}

// ==========================================
// FUNÇÃO AUXILIAR
// ==========================================

function getErrorMessage(
  error: unknown,
  fallback: string
): string {
  return error instanceof Error
    ? error.message
    : fallback;
}

// ==========================================
// ADMIN SETTINGS
// ==========================================

export default function AdminSettings() {
  const { user, token } = useAuth();

  const userId = user?.userId;
  const isAdmin = user?.usersRoleId === 1;

  // ========================================
  // ESTADOS - PERFIL
  // ========================================

  const [profileData, setProfileData] =
    useState<ProfileForm>({
      email: user?.email ?? "",
      userName: user?.userName ?? "",
    });

  const [profileFeedback, setProfileFeedback] =
    useState<FeedbackState>(EMPTY_FEEDBACK);

  const [profileLoading, setProfileLoading] =
    useState<boolean>(false);

  // ========================================
  // ESTADOS - PASSWORD
  // ========================================

  const [passwordData, setPasswordData] =
    useState<PasswordForm>({
      ...EMPTY_PASSWORD,
    });

  const [passwordFeedback, setPasswordFeedback] =
    useState<FeedbackState>(EMPTY_FEEDBACK);

  const [passwordLoading, setPasswordLoading] =
    useState<boolean>(false);

  // ========================================
  // ESTADOS - FOTOGRAFIA
  // ========================================

  const [photoPreview, setPhotoPreview] =
    useState<string | null>(null);

  const [photoFeedback, setPhotoFeedback] =
    useState<FeedbackState>(EMPTY_FEEDBACK);

  const photoInputRef =
    useRef<HTMLInputElement | null>(null);

  // ========================================
  // ESTADOS - UTILIZADORES PENDENTES
  // ========================================

  const [pendingUsers, setPendingUsers] =
    useState<PendingUser[]>([]);

  const [usersLoading, setUsersLoading] =
    useState<boolean>(true);

  const [usersError, setUsersError] =
    useState<string>("");

  const [actioningId, setActioningId] =
    useState<number | null>(null);

  // ========================================
  // ESTADOS - NOVO CONSULTOR
  // ========================================

  const [newConsultant, setNewConsultant] =
    useState<ConsultantForm>({
      ...EMPTY_CONSULTANT,
    });

  const [
    newConsultantFeedback,
    setNewConsultantFeedback,
  ] = useState<FeedbackState>(
    EMPTY_FEEDBACK
  );

  const [
    newConsultantLoading,
    setNewConsultantLoading,
  ] = useState<boolean>(false);

  // ========================================
  // SINCRONIZAR PERFIL
  // ========================================

  /**
   * Sincroniza os campos locais quando
   * o utilizador autenticado muda.
   */
  useEffect(() => {
    setProfileData({
      email: user?.email ?? "",
      userName: user?.userName ?? "",
    });
  }, [user?.email, user?.userName]);

  // ========================================
  // CARREGAR UTILIZADORES PENDENTES
  // ========================================

  const fetchUsers = useCallback(
    async (
      signal?: AbortSignal
    ): Promise<void> => {
      if (!token || !isAdmin) {
        setUsersLoading(false);
        return;
      }

      setUsersLoading(true);
      setUsersError("");

      try {
        const response = await fetch(
          `${API_BASE}/users/pending`,
          {
            headers: {
              Authorization: `Bearer ${token}`,
            },
            signal,
          }
        );

        if (!response.ok) {
          throw new Error(
            "Não foi possível carregar os utilizadores pendentes."
          );
        }

        const data: unknown =
          await response.json();

        if (signal?.aborted) return;

        if (!Array.isArray(data)) {
          throw new Error(
            "A API devolveu uma resposta inválida."
          );
        }

        if (!data.every(isPendingUser)) {
          throw new Error(
            "A API devolveu utilizadores com dados inválidos."
          );
        }

        // Não inclui administradores quando
        // a role textual permite identificá-los.
        setPendingUsers(
          data.filter(
            (item: PendingUser) =>
              item.role !== ROLES.ADMIN
          )
        );
      } catch (error: unknown) {
        if (signal?.aborted) return;

        console.error(
          "Erro ao carregar utilizadores:",
          error
        );

        setUsersError(
          getErrorMessage(
            error,
            "Não foi possível carregar os utilizadores."
          )
        );
      } finally {
        if (!signal?.aborted) {
          setUsersLoading(false);
        }
      }
    },
    [token, isAdmin]
  );

  // ========================================
  // CARREGAMENTO INICIAL
  // ========================================

  useEffect(() => {
    const controller =
      new AbortController();

    void fetchUsers(controller.signal);

    return () => {
      controller.abort();
    };
  }, [fetchUsers]);

  // ========================================
  // ALTERAR FOTOGRAFIA
  // ========================================

  const handlePhotoChange = (
    event: ChangeEvent<HTMLInputElement>
  ): void => {
    const file = event.target.files?.[0];

    if (!file) return;

    setPhotoFeedback(EMPTY_FEEDBACK);

    if (!file.type.startsWith("image/")) {
      setPhotoFeedback({
        message:
          "Selecione um ficheiro de imagem.",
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
      if (typeof reader.result !== "string") {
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
          "Imagem selecionada. Guarde o perfil para enviar as alterações.",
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
  // GUARDAR PERFIL
  // ========================================

  const handleProfileSave = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (userId == null || !token) {
      setProfileFeedback({
        message: "Sessão inválida.",
        type: "error",
      });

      return;
    }

    if (profileLoading) return;

    setProfileLoading(true);
    setProfileFeedback(EMPTY_FEEDBACK);

    try {
      const response = await fetch(
        `${API_BASE}/users/${userId}`,
        {
          method: "PUT",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`,
          },
          body: JSON.stringify({
            userName: profileData.userName.trim(),
            email: profileData.email.trim(),
            phone: null,
            profilePicture: photoPreview ?? null,
            facebookUrl: null,
            instagramUrl: null,
            xUrl: null,
          }),
        }
      );

      if (!response.ok) {
        throw new Error(
          (await response.text()) ||
            "Não foi possível atualizar o perfil."
        );
      }

      setProfileFeedback({
        message:
          "Perfil atualizado com sucesso.",
        type: "success",
      });

      setPhotoFeedback(EMPTY_FEEDBACK);
    } catch (error: unknown) {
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

  const handlePasswordSave = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (userId == null || !token) {
      setPasswordFeedback({
        message: "Sessão inválida.",
        type: "error",
      });

      return;
    }

    if (passwordLoading) return;

    setPasswordFeedback(EMPTY_FEEDBACK);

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

    if (passwordData.newPassword.length < 8) {
      setPasswordFeedback({
        message:
          "Mínimo de 8 caracteres.",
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

      if (!response.ok) {
        throw new Error(
          (await response.text()) ||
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
  // APROVAR UTILIZADOR
  // ========================================

  const handleApproveUser = async (
    targetUserId: number
  ): Promise<void> => {
    if (
      !token ||
      !isAdmin ||
      actioningId !== null
    ) {
      return;
    }

    setActioningId(targetUserId);
    setUsersError("");

    try {
      const response = await fetch(
        `${API_BASE}/users/${targetUserId}/approve`,
        {
          method: "PATCH",
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      if (!response.ok) {
        throw new Error(
          (await response.text()) ||
            "Não foi possível aprovar o utilizador."
        );
      }

      setPendingUsers((current) =>
        current.filter(
          (item) =>
            item.userId !== targetUserId
        )
      );
    } catch (error: unknown) {
      setUsersError(
        getErrorMessage(
          error,
          "Erro ao aprovar o utilizador."
        )
      );
    } finally {
      setActioningId(null);
    }
  };

  // ========================================
  // DESATIVAR UTILIZADOR
  // ========================================

  const handleDeactivateUser = async (
    targetUserId: number
  ): Promise<void> => {
    if (
      !token ||
      !isAdmin ||
      actioningId !== null
    ) {
      return;
    }

    const confirmed = window.confirm(
      "Desativar esta conta pendente?"
    );

    if (!confirmed) return;

    setActioningId(targetUserId);
    setUsersError("");

    try {
      const response = await fetch(
        `${API_BASE}/users/${targetUserId}/deactivate`,
        {
          method: "PATCH",
          headers: {
            Authorization: `Bearer ${token}`,
          },
        }
      );

      if (!response.ok) {
        throw new Error(
          (await response.text()) ||
            "Não foi possível desativar o utilizador."
        );
      }

      setPendingUsers((current) =>
        current.filter(
          (item) =>
            item.userId !== targetUserId
        )
      );
    } catch (error: unknown) {
      setUsersError(
        getErrorMessage(
          error,
          "Erro ao desativar o utilizador."
        )
      );
    } finally {
      setActioningId(null);
    }
  };

  // ========================================
  // ADICIONAR CONSULTOR
  // ========================================

  const handleAddConsultant = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (!token || !isAdmin) {
      setNewConsultantFeedback({
        message:
          "Não tem permissões para registar utilizadores.",
        type: "error",
      });

      return;
    }

    if (newConsultantLoading) return;

    setNewConsultantFeedback(EMPTY_FEEDBACK);

    const name = newConsultant.name.trim();
    const email = newConsultant.email.trim();

    if (
      !name ||
      !email ||
      newConsultant.password.length < 8
    ) {
      setNewConsultantFeedback({
        message:
          "Preencha os dados e utilize uma password com pelo menos 8 caracteres.",
        type: "error",
      });

      return;
    }

    setNewConsultantLoading(true);

    try {
      const response = await fetch(
        `${API_BASE}/users/register`,
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`,
          },
          body: JSON.stringify({
            fullName: name,
            userName: email.split("@")[0],
            email,
            password:
              newConsultant.password,
          }),
        }
      );

      if (!response.ok) {
        throw new Error(
          (await response.text()) ||
            "Não foi possível adicionar o utilizador."
        );
      }

      setNewConsultantFeedback({
        message:
          "Registo efetuado. Confirme a role atribuída e o estado de aprovação.",
        type: "success",
      });

      setNewConsultant({
        ...EMPTY_CONSULTANT,
      });

      await fetchUsers();
    } catch (error: unknown) {
      setNewConsultantFeedback({
        message: getErrorMessage(
          error,
          "Erro ao adicionar consultor."
        ),
        type: "error",
      });
    } finally {
      setNewConsultantLoading(false);
    }
  };

  // ========================================
  // SESSÃO INVÁLIDA
  // ========================================

  if (userId == null || !token) {
    return (
      <div
        role="alert"
        className="max-w-2xl rounded-2xl border border-white/10 bg-primary p-6 text-sm text-surface/80"
      >
        Não foi possível identificar a sessão
        do utilizador.
      </div>
    );
  }

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div className="max-w-2xl space-y-6">

      {/* =====================================
          CABEÇALHO
         ===================================== */}

      <div className="mb-8">
        <h1 className="text-2xl font-bold text-white">
          Definições
        </h1>

        <p className="mt-1 text-sm text-surface/60">
          Gira o seu perfil, credenciais e
          utilizadores da plataforma.
        </p>
      </div>

      {/* =====================================
          FOTOGRAFIA DE PERFIL
         ===================================== */}

      <Section
        title="Foto de perfil"
        description="Imagem visível no painel. Máximo 2 MB."
      >
        <div className="flex items-center gap-6">

          {/* IMAGEM */}
          <div className="flex h-20 w-20 shrink-0 items-center justify-center overflow-hidden rounded-2xl border border-white/10 bg-white/10">
            {photoPreview ? (
              <img
                src={photoPreview}
                alt="Pré-visualização da foto de perfil"
                className="h-full w-full object-cover"
              />
            ) : (
              <span className="text-2xl font-black text-surface/60">
                {user?.userName
                  ?.charAt(0)
                  .toUpperCase() ?? "A"}
              </span>
            )}
          </div>

          {/* SELECIONAR FOTOGRAFIA */}
          <div>
            <label className="cursor-pointer rounded-lg border border-white/10 bg-white/5 px-4 py-2 text-xs font-medium text-surface/80 transition-colors hover:border-accent/40 hover:bg-accent/10">
              Escolher imagem

              <input
                ref={photoInputRef}
                type="file"
                accept="image/*"
                className="hidden"
                onChange={handlePhotoChange}
              />
            </label>

            <Feedback {...photoFeedback} />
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
            id="profile-email"
            label="Email"
            type="email"
            value={profileData.email}
            onChange={(event) =>
              setProfileData((current) => ({
                ...current,
                email: event.target.value,
              }))
            }
            placeholder="admin@consultant.pt"
            required
          />

          <Field
            id="profile-username"
            label="Nome de utilizador"
            value={profileData.userName}
            onChange={(event) =>
              setProfileData((current) => ({
                ...current,
                userName: event.target.value,
              }))
            }
            placeholder="username"
            required
          />

          <Feedback {...profileFeedback} />

          <button
            type="submit"
            disabled={profileLoading}
            className="rounded-xl bg-accent px-5 py-2.5 text-sm font-medium text-white transition-all hover:bg-white hover:text-primary disabled:cursor-not-allowed disabled:opacity-50"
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
        description="A nova password deve ter pelo menos 8 caracteres."
      >
        <form
          onSubmit={(event) =>
            void handlePasswordSave(event)
          }
          className="space-y-4"
        >
          <Field
            id="current-password"
            label="Password atual"
            type="password"
            value={passwordData.oldPassword}
            onChange={(event) =>
              setPasswordData((current) => ({
                ...current,
                oldPassword: event.target.value,
              }))
            }
            placeholder="••••••••"
            required
          />

          <Field
            id="new-password"
            label="Nova password"
            type="password"
            value={passwordData.newPassword}
            onChange={(event) =>
              setPasswordData((current) => ({
                ...current,
                newPassword: event.target.value,
              }))
            }
            placeholder="••••••••"
            required
          />

          <Field
            id="confirm-password"
            label="Confirmar nova password"
            type="password"
            value={passwordData.confirmPassword}
            onChange={(event) =>
              setPasswordData((current) => ({
                ...current,
                confirmPassword: event.target.value,
              }))
            }
            placeholder="••••••••"
            required
          />

          <Feedback {...passwordFeedback} />

          <button
            type="submit"
            disabled={passwordLoading}
            className="rounded-xl bg-accent px-5 py-2.5 text-sm font-medium text-white transition-all hover:bg-white hover:text-primary disabled:cursor-not-allowed disabled:opacity-50"
          >
            {passwordLoading
              ? "A alterar..."
              : "Alterar password"}
          </button>
        </form>
      </Section>

      {/* =====================================
          GESTÃO DE CONSULTORES
         ===================================== */}

      {isAdmin && (
        <Section
          title="Gestão de consultores"
          description="Adicione utilizadores e gira o acesso à plataforma."
        >
          {/* =================================
              REGISTAR CONSULTOR
             ================================= */}

          <form
            onSubmit={(event) =>
              void handleAddConsultant(event)
            }
            className="mb-6 space-y-3 border-b border-white/10 pb-6"
          >
            <p className="text-xs font-semibold tracking-wider text-surface/75 uppercase">
              Adicionar consultor
            </p>

            <Field
              id="consultant-name"
              label="Nome completo"
              value={newConsultant.name}
              onChange={(event) =>
                setNewConsultant((current) => ({
                  ...current,
                  name: event.target.value,
                }))
              }
              placeholder="Nome do consultor"
              required
            />

            <Field
              id="consultant-email"
              label="Email"
              type="email"
              value={newConsultant.email}
              onChange={(event) =>
                setNewConsultant((current) => ({
                  ...current,
                  email: event.target.value,
                }))
              }
              placeholder="consultor@email.pt"
              required
            />

            <Field
              id="consultant-password"
              label="Password temporária"
              type="password"
              value={newConsultant.password}
              onChange={(event) =>
                setNewConsultant((current) => ({
                  ...current,
                  password: event.target.value,
                }))
              }
              placeholder="••••••••"
              hint="O consultor deverá alterar a password no primeiro acesso."
              required
            />

            <Feedback
              {...newConsultantFeedback}
            />

            {/* BOTÃO ADICIONAR */}
            <button
              type="submit"
              disabled={newConsultantLoading}
              className="rounded-xl border border-accent/40 bg-accent/10 px-5 py-2.5 text-sm font-medium text-accent transition-all hover:bg-accent hover:text-white disabled:cursor-not-allowed disabled:opacity-50"
            >
              {newConsultantLoading
                ? "A adicionar..."
                : "+ Adicionar consultor"}
            </button>
          </form>

          {/* =================================
              UTILIZADORES PENDENTES
             ================================= */}

          <div>
            <p className="mb-3 text-xs font-semibold tracking-wider text-surface/75 uppercase">
              Utilizadores pendentes de aprovação
            </p>

            {/* ERROS */}
            {usersError && (
              <p
                role="alert"
                className="mb-3 text-xs text-red-400"
              >
                {usersError}
              </p>
            )}

            {/* CARREGAMENTO */}
            {usersLoading ? (
              <div className="space-y-2">
                {[1, 2].map((item) => (
                  <div
                    key={item}
                    className="h-12 animate-pulse rounded-xl bg-white/5"
                  />
                ))}
              </div>
            ) : pendingUsers.length === 0 ? (
              <p className="text-sm text-surface/60">
                Nenhum utilizador pendente.
              </p>
            ) : (
              <div className="space-y-2">

                {pendingUsers.map(
                  (pendingUser) => (
                    <div
                      key={pendingUser.userId}
                      className="flex flex-wrap items-center justify-between gap-3 rounded-xl border border-white/10 bg-white/5 px-4 py-3"
                    >
                      {/* DADOS DO UTILIZADOR */}
                      <div className="min-w-0">
                        <div className="flex flex-wrap items-center gap-2">

                          <span className="text-sm font-medium text-white">
                            {pendingUser.fullName ??
                              pendingUser.name ??
                              "Sem nome"}
                          </span>

                          <RoleBadge
                            role={pendingUser.role}
                            roleId={
                              pendingUser.usersRoleId
                            }
                          />
                        </div>

                        <p className="truncate text-xs text-surface/60">
                          {pendingUser.email}
                        </p>
                      </div>

                      {/* AÇÕES */}
                      <div className="flex items-center gap-2">

                        {/* APROVAR */}
                        <button
                          type="button"
                          onClick={() =>
                            void handleApproveUser(
                              pendingUser.userId
                            )
                          }
                          disabled={actioningId !== null}
                          className="rounded-lg border border-emerald-500/20 bg-emerald-500/10 px-3 py-1.5 text-xs text-emerald-400 transition-all hover:bg-emerald-500/20 disabled:opacity-50"
                        >
                          {actioningId ===
                          pendingUser.userId
                            ? "A processar..."
                            : "Aprovar"}
                        </button>

                        {/* REJEITAR */}
                        <button
                          type="button"
                          onClick={() =>
                            void handleDeactivateUser(
                              pendingUser.userId
                            )
                          }
                          disabled={actioningId !== null}
                          className="rounded-lg border border-red-500/20 bg-red-500/10 px-3 py-1.5 text-xs text-red-400 transition-all hover:bg-red-500/20 disabled:opacity-50"
                        >
                          Rejeitar
                        </button>
                      </div>
                    </div>
                  )
                )}
              </div>
            )}
          </div>
        </Section>
      )}
    </div>
  );
}