import { useState } from "react";
import type { FormEvent } from "react";
import { useNavigate } from "react-router-dom";

import type { AuthUser } from "../types/auth";

import { useAuth } from "../hooks/useAuth";
import { API_BASE_URL } from "../../../config/api";

import { ROLE_IDS } from "../../../config/roles";

// ==========================================
// TIPOS
// ==========================================

type AuthMode = "login" | "register";

interface RegisterForm {
  name: string;
  email: string;
  phoneNumber: string;
  password: string;
}

// ==========================================
// CONSTANTES
// ==========================================

const INITIAL_REGISTER_FORM: RegisterForm = {
  name: "",
  email: "",
  phoneNumber: "",
  password: "",
};

const INPUT_CLASS =
  "w-full rounded-lg border border-primary/15 " +
  "bg-surface/20 px-3.5 py-2.5 text-sm text-primary " +
  "placeholder:text-primary/40 outline-none " +
  "transition-colors focus:border-accent " +
  "focus:ring-2 focus:ring-accent/15";

const LABEL_CLASS =
  "mb-1.5 block text-xs font-semibold text-primary/75";

const BUTTON_CLASS =
  "w-full rounded-lg bg-accent px-5 py-3 " +
  "text-sm font-semibold text-white " +
  "transition-colors duration-200 hover:bg-primary " +
  "focus-visible:outline-2 focus-visible:outline-offset-2 " +
  "focus-visible:outline-accent " +
  "disabled:cursor-not-allowed disabled:opacity-50";

// ==========================================
// FUNÇÕES AUXILIARES
// ==========================================

function getErrorMessage(
  error: unknown,
  fallback: string
): string {
  return error instanceof Error
    ? error.message || fallback
    : fallback;
}

/**
 * Identifica o administrador utilizando
 * o mesmo critério do AdminRoute.
 */
function getDashboardPath(user: AuthUser): string {
  switch (user.usersRoleId) {
    case ROLE_IDS.ADMIN:
      return "/admin";

    case ROLE_IDS.CONSULTANT:
      return "/consultant";

    default:
      return "/dashboard/favoritos";
  }
}

// ==========================================
// COMPONENTE PRINCIPAL
// ==========================================

export default function Login() {
  const { login } = useAuth();
  const navigate = useNavigate();

  // ========================================
  // ESTADOS
  // ========================================

  const [mode, setMode] =
    useState<AuthMode>("login");

  const [email, setEmail] =
    useState("");

  const [password, setPassword] =
    useState("");

  const [registerForm, setRegisterForm] =
    useState<RegisterForm>({
      ...INITIAL_REGISTER_FORM,
    });

  const [isLoading, setIsLoading] =
    useState(false);

  const [error, setError] =
    useState("");

  const [success, setSuccess] =
    useState("");

  const isRegister = mode === "register";

  // ========================================
  // ALTERNAR FORMULÁRIO
  // ========================================

  function changeMode(nextMode: AuthMode): void {
    if (isLoading) return;

    setMode(nextMode);
    setError("");
    setSuccess("");
  }

  // ========================================
  // LOGIN
  // ========================================

  async function handleLogin(
    event: FormEvent<HTMLFormElement>
  ): Promise<void> {
    event.preventDefault();

    if (isLoading) return;

    setIsLoading(true);
    setError("");
    setSuccess("");

    try {
      const authenticatedUser = await login(
        email.trim(),
        password
      );

      const dashboardPath = getDashboardPath(authenticatedUser);
      
      void navigate(dashboardPath, {
        replace: true,
      });
    } catch (error: unknown) {
      console.error(
        "Erro no início de sessão:",
        error
      );

      setError(
        getErrorMessage(
          error,
          "Não foi possível iniciar sessão."
        )
      );
    } finally {
      setIsLoading(false);
    }
  }

  // ========================================
  // REGISTO
  // ========================================

  async function handleRegister(
    event: FormEvent<HTMLFormElement>
  ): Promise<void> {
    event.preventDefault();

    if (isLoading) return;

    setError("");
    setSuccess("");

    const name = registerForm.name.trim();
    const registerEmail =
      registerForm.email.trim();

    const phoneNumber =
      registerForm.phoneNumber.trim();

    if (
      !name ||
      !registerEmail ||
      !registerForm.password
    ) {
      setError(
        "Preencha os campos obrigatórios."
      );
      return;
    }

    if (registerForm.password.length < 8) {
      setError(
        "A palavra-passe deve ter pelo menos 8 caracteres."
      );
      return;
    }

    setIsLoading(true);

    try {
      const response = await fetch(
        `${API_BASE_URL}/Users/register`,
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
          },
          body: JSON.stringify({
            userName: registerEmail,
            fullName: name,
            email: registerEmail,

            // Campo opcional.
            phoneNumber: phoneNumber || null,

            password: registerForm.password,
          }),
        }
      );

      if (!response.ok) {
        const errorText =
          await response.text();

        throw new Error(
          errorText ||
            "Não foi possível criar a conta."
        );
      }

      // Limpar dados de registo.
      setRegisterForm({
        ...INITIAL_REGISTER_FORM,
      });

      // Preencher o email do Login.
      setEmail(registerEmail);
      setPassword("");

      // Regressar ao Login.
      setMode("login");

      setSuccess(
        "Registo efetuado com sucesso. " +
        "Inicie sessão quando a sua conta estiver ativa."
      );
    } catch (error: unknown) {
      console.error(
        "Erro no registo:",
        error
      );

      setError(
        getErrorMessage(
          error,
          "Não foi possível criar a conta."
        )
      );
    } finally {
      setIsLoading(false);
    }
  }

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div
      className="
        relative flex min-h-dvh items-center
        justify-center bg-surface/25
        px-4 py-16 text-primary
        sm:px-6
      "
    >
      {/* =====================================
          BOTÃO VOLTAR
         ===================================== */}

      <button
        type="button"
        onClick={() => void navigate(-1)}
        className="
          absolute top-5 left-5 z-30
          inline-flex items-center gap-2
          text-xs font-medium text-primary/55
          transition-colors hover:text-accent
        "
      >
        <span aria-hidden="true">←</span>
        Voltar
      </button>

      {/* =====================================
          CARTÃO PRINCIPAL

          Sem altura fixa.

          A altura é determinada pelo
          conteúdo dos formulários.

          Desktop: duas colunas iguais.
          Mobile: apenas um formulário.
         ===================================== */}

      <div
        className="
          relative w-full max-w-[760px]
          overflow-hidden rounded-2xl
          border border-primary/10 bg-background
          shadow-xl shadow-primary/5
          md:grid md:grid-cols-2
        "
      >
        {/* ===================================
            FEEDBACK
           =================================== */}

        {(error || success) && (
          <div
            role={error ? "alert" : "status"}
            className={`
              absolute top-2 left-1/2 z-40
              w-[calc(100%-1rem)]
              max-w-sm -translate-x-1/2
              rounded-lg border px-4 py-2.5
              text-center text-xs shadow-md
              ${
                error
                  ? "border-red-200 bg-red-50 text-red-700"
                  : "border-emerald-200 bg-emerald-50 text-emerald-700"
              }
            `}
          >
            {error || success}
          </div>
        )}

        {/* ===================================
            COLUNA LOGIN
           =================================== */}

        <section
          className={`
            min-w-0 flex-col justify-center
            px-7 py-9 sm:px-9
            md:flex md:px-8 md:py-10
            ${
              isRegister
                ? "hidden"
                : "flex"
            }
          `}
        >
          {/* IDENTIFICAÇÃO */}
          <p className="mb-2 text-[10px] font-bold tracking-[0.18em] text-accent uppercase">
            Área reservada
          </p>

          {/* TÍTULO */}
          <h1 className="text-2xl font-bold tracking-tight text-primary">
            Bem-vindo de volta
          </h1>

          {/* DESCRIÇÃO */}
          <p className="mt-2 mb-6 text-xs leading-relaxed text-primary/60">
            Inicie sessão para aceder
            à sua área pessoal.
          </p>

          {/* =================================
              FORMULÁRIO LOGIN
             ================================= */}

          <form
            onSubmit={(event) =>
              void handleLogin(event)
            }
            className="space-y-4"
          >
            {/* EMAIL */}
            <div>
              <label
                htmlFor="login-email"
                className={LABEL_CLASS}
              >
                Email
              </label>

              <input
                id="login-email"
                type="email"
                autoComplete="email"
                required
                placeholder="O seu email"
                value={email}
                onChange={(event) =>
                  setEmail(event.target.value)
                }
                className={INPUT_CLASS}
              />
            </div>

            {/* PASSWORD */}
            <div>
              <label
                htmlFor="login-password"
                className={LABEL_CLASS}
              >
                Palavra-passe
              </label>

              <input
                id="login-password"
                type="password"
                autoComplete="current-password"
                required
                placeholder="A sua palavra-passe"
                value={password}
                onChange={(event) =>
                  setPassword(event.target.value)
                }
                className={INPUT_CLASS}
              />
            </div>

            {/* ENTRAR */}
            <button
              type="submit"
              disabled={isLoading}
              className={BUTTON_CLASS}
            >
              {isLoading
                ? "A entrar..."
                : "Entrar →"}
            </button>
          </form>

          {/* =================================
              NAVEGAÇÃO MOBILE
             ================================= */}

          <p className="mt-5 text-center text-xs text-primary/60 md:hidden">
            Ainda não tem conta?{" "}
            <button
              type="button"
              onClick={() =>
                changeMode("register")
              }
              disabled={isLoading}
              className="font-semibold text-accent hover:text-primary"
            >
              Criar conta
            </button>
          </p>

          {/* RODAPÉ */}
          <p className="mt-6 border-t border-primary/10 pt-4 text-center text-[10px] text-primary/40">
            Pedro Fernandes Real Estate
          </p>
        </section>

        {/* ===================================
            COLUNA REGISTO
           =================================== */}

        <section
          className={`
            min-w-0 flex-col justify-center
            px-7 py-9 sm:px-9
            md:flex md:px-8 md:py-10
            ${
              isRegister
                ? "flex"
                : "hidden"
            }
          `}
        >
          {/* IDENTIFICAÇÃO */}
          <p className="mb-2 text-[10px] font-bold tracking-[0.18em] text-accent uppercase">
            Novo registo
          </p>

          {/* TÍTULO */}
          <h1 className="text-2xl font-bold tracking-tight text-primary">
            Criar conta
          </h1>

          {/* DESCRIÇÃO */}
          <p className="mt-2 mb-5 text-xs leading-relaxed text-primary/60">
            Registe-se para aceder
            às ferramentas da plataforma.
          </p>

          {/* =================================
              FORMULÁRIO REGISTO
             ================================= */}

          <form
            onSubmit={(event) =>
              void handleRegister(event)
            }
            className="space-y-3"
          >
            {/* NOME */}
            <div>
              <label
                htmlFor="register-name"
                className={LABEL_CLASS}
              >
                Nome completo *
              </label>

              <input
                id="register-name"
                type="text"
                autoComplete="name"
                required
                placeholder="O seu nome"
                value={registerForm.name}
                onChange={(event) =>
                  setRegisterForm((current) => ({
                    ...current,
                    name: event.target.value,
                  }))
                }
                className={INPUT_CLASS}
              />
            </div>

            {/* EMAIL */}
            <div>
              <label
                htmlFor="register-email"
                className={LABEL_CLASS}
              >
                Email *
              </label>

              <input
                id="register-email"
                type="email"
                autoComplete="email"
                required
                placeholder="O seu email"
                value={registerForm.email}
                onChange={(event) =>
                  setRegisterForm((current) => ({
                    ...current,
                    email: event.target.value,
                  }))
                }
                className={INPUT_CLASS}
              />
            </div>

            {/* =================================
                CONTACTO TELEFÓNICO
                NÃO OBRIGATÓRIO
               ================================= */}

            <div>
              <label
                htmlFor="register-phone"
                className={LABEL_CLASS}
              >
                Contacto telefónico{" "}
                <span className="font-normal text-primary/45">
                  (opcional)
                </span>
              </label>

              <input
                id="register-phone"
                type="tel"
                autoComplete="tel"
                placeholder="Ex.: 912 345 678"
                value={registerForm.phoneNumber}
                onChange={(event) =>
                  setRegisterForm((current) => ({
                    ...current,
                    phoneNumber:
                      event.target.value,
                  }))
                }
                className={INPUT_CLASS}
              />
            </div>

            {/* PASSWORD */}
            <div>
              <label
                htmlFor="register-password"
                className={LABEL_CLASS}
              >
                Palavra-passe *
              </label>

              <input
                id="register-password"
                type="password"
                autoComplete="new-password"
                required
                minLength={8}
                placeholder="Mínimo de 8 caracteres"
                value={registerForm.password}
                onChange={(event) =>
                  setRegisterForm((current) => ({
                    ...current,
                    password:
                      event.target.value,
                  }))
                }
                className={INPUT_CLASS}
              />
            </div>

            {/* REGISTAR */}
            <button
              type="submit"
              disabled={isLoading}
              className={BUTTON_CLASS}
            >
              {isLoading
                ? "A registar..."
                : "Criar conta"}
            </button>
          </form>

          {/* NAVEGAÇÃO MOBILE */}
          <p className="mt-5 text-center text-xs text-primary/60 md:hidden">
            Já tem conta?{" "}
            <button
              type="button"
              onClick={() => changeMode("login")}
              disabled={isLoading}
              className="font-semibold text-accent hover:text-primary"
            >
              Iniciar sessão
            </button>
          </p>

          {/* RODAPÉ */}
          <p className="mt-5 border-t border-primary/10 pt-4 text-center text-[10px] text-primary/40">
            Pedro Fernandes Real Estate
          </p>
        </section>

        {/* ===================================
            PAINEL DA MARCA

            Desktop:
            - Login: painel à direita.
            - Registo: painel à esquerda.

            O painel cobre o formulário
            que não está ativo.

            A altura acompanha o cartão.
           =================================== */}

        <div
          className={`
            absolute inset-y-0 left-1/2 z-20
            hidden w-1/2 items-center
            justify-center overflow-hidden
            bg-primary px-7 py-7 text-center
            text-white
            transition-transform
            duration-500 ease-in-out
            md:flex
            ${
              isRegister
                ? "-translate-x-full"
                : "translate-x-0"
            }
          `}
        >
          {/* DECORAÇÃO */}
          <div className="pointer-events-none absolute -top-20 -right-20 h-40 w-40 rounded-full border border-white/10" />

          <div className="pointer-events-none absolute -bottom-20 -left-20 h-40 w-40 rounded-full border border-accent/20" />

          {/* CONTEÚDO */}
          <div className="relative z-10 flex w-full max-w-[260px] flex-col items-center">

            {/* LOGÓTIPO */}
            <div className="mb-4 flex h-16 w-16 items-center justify-center rounded-xl bg-white p-2.5 shadow-md">
              <img
                src="/images/pedro-fernandes-logo.png"
                alt="Pedro Fernandes Real Estate"
                className="h-full w-full object-contain"
              />
            </div>

            {/* MARCA */}
            <p className="text-xs font-bold text-white">
              Pedro Fernandes
            </p>

            <p className="mt-1 text-[10px] font-semibold tracking-[0.2em] text-accent uppercase">
              Real Estate
            </p>

            {/* SEPARADOR */}
            <div className="my-5 h-px w-10 bg-accent/60" />

            {/* =================================
                MODO REGISTO
               ================================= */}

            {isRegister ? (
              <>
                <h2 className="mb-3 text-xl font-bold">
                  Já tem conta?
                </h2>

                <p className="mb-5 text-xs leading-relaxed text-white/65">
                  Inicie sessão para aceder
                  à sua área pessoal e
                  explorar a plataforma.
                </p>

                <button
                  type="button"
                  onClick={() =>
                    changeMode("login")
                  }
                  disabled={isLoading}
                  className="rounded-full border border-accent px-6 py-2 text-xs font-semibold text-white transition-colors hover:bg-accent disabled:opacity-50"
                >
                  Iniciar sessão
                </button>
              </>
            ) : (
              <>
                <h2 className="mb-3 text-xl font-bold">
                  Novo por aqui?
                </h2>

                <p className="mb-5 text-xs leading-relaxed text-white/65">
                  Crie uma conta e descubra
                  os imóveis e ferramentas
                  da plataforma.
                </p>

                <button
                  type="button"
                  onClick={() =>
                    changeMode("register")
                  }
                  disabled={isLoading}
                  className="rounded-full border border-accent px-6 py-2 text-xs font-semibold text-white transition-colors hover:bg-accent disabled:opacity-50"
                >
                  Criar conta
                </button>
              </>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}