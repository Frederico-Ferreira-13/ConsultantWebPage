
import { useState } from "react";
import type { FormEvent } from "react";

import type { AuthUser } from "../types/auth";

import { useNavigate } from "react-router-dom";

import { useAuth } from "../context/useAuth";
import { API_BASE_URL } from "../config/api";
import { ROLES } from "../config/roles";

interface RegisterForm {
  name: string;
  email: string;
  password: string;
}

type AuthMode = "login" | "register";

const INITIAL_REGISTER_FORM: RegisterForm = {
  name: "",
  email: "",
  password: "",
};

function getErrorMessage(
  error: unknown,
  fallback: string
): string {
  return error instanceof Error
    ? error.message || fallback
    : fallback;
}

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
 * Identifica o papel de administrador
 * utilizando o resultado do login.
 *
 * A comparação exige que o identificador
 * ou nome devolvido pelo Backend corresponda
 * à constante definida em ROLES.ADMIN.
 */
function hasAdminRole(
  authenticatedUser: AuthUser
): boolean {
  return authenticatedUser.usersRoleId === 1;
}

export default function Login() {
  const { login } = useAuth();
  const navigate = useNavigate();

  const [mode, setMode] =
    useState<AuthMode>("login");

  const [email, setEmail] =
    useState<string>("");

  const [password, setPassword] =
    useState<string>("");

  const [regData, setRegData] =
    useState<RegisterForm>({
      ...INITIAL_REGISTER_FORM,
    });

  const [isLoading, setIsLoading] =
    useState<boolean>(false);

  const [error, setError] =
    useState<string>("");

  const [success, setSuccess] =
    useState<string>("");

  const showRegister = mode === "register";

  const changeMode = (
    nextMode: AuthMode
  ): void => {
    if (isLoading) {
      return;
    }

    setMode(nextMode);
    setError("");
    setSuccess("");
  };

  const handleLogin = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (isLoading) {
      return;
    }

    setError("");
    setSuccess("");
    setIsLoading(true);

    try {
      const normalizedEmail =
        email.trim();

      const authenticatedUser = await login(
        normalizedEmail,
        password
      );
        
      console.log("Login realizado:", {
        userId: authenticatedUser.userId,
        usersRoleId: authenticatedUser.usersRoleId,
        role: authenticatedUser.role,
      });      

      if (
        hasAdminRole(authenticatedUser)
      ) {
        void navigate("/admin", {
          replace: true,
        });
      } else {
        void navigate(
          "/dashboard/favoritos",
          {
            replace: true,
          }
        );
      }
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
  };

  const handleRegister = async (
    event: FormEvent<HTMLFormElement>
  ): Promise<void> => {
    event.preventDefault();

    if (isLoading) {
      return;
    }

    setError("");
    setSuccess("");

    const name = regData.name.trim();
    const registerEmail =
      regData.email.trim();

    if (
      !name ||
      !registerEmail ||
      !regData.password
    ) {
      setError(
        "Preencha todos os campos."
      );

      return;
    }

    if (
      regData.password.length < 8
    ) {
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
            "Content-Type":
              "application/json",
          },
          body: JSON.stringify({
            fullName: name,
            email: registerEmail,
            password:
              regData.password,
            userName:
              registerEmail,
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

      setRegData({
        ...INITIAL_REGISTER_FORM,
      });

      setEmail(registerEmail);
      setPassword("");

      setMode("login");

      setSuccess(
        "Conta criada com sucesso! Já pode iniciar sessão."
      );
    } catch (error: unknown) {
      console.error(
        "Erro no registo:",
        error
      );

      setError(
        getErrorMessage(
          error,
          "Não foi possível criar a conta. Verifique a ligação ao servidor."
        )
      );
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="relative flex min-h-screen items-center justify-center overflow-hidden bg-slate-950 p-6">

      {/* =====================================
          VOLTAR
         ===================================== */}

      <button
        type="button"
        onClick={() =>
          void navigate(-1)
        }
        className="absolute top-8 left-8 z-50 text-slate-400 transition-colors hover:text-white"
      >
        ← Voltar
      </button>

      {/* =====================================
          CONTENTOR PRINCIPAL
         ===================================== */}

      <div className="relative flex w-full max-w-4xl overflow-hidden rounded-3xl border border-white/10 bg-slate-900 shadow-2xl md:min-h-137.5">

        {/* =================================
            FEEDBACK GLOBAL
           ================================= */}

        {(error || success) && (
          <div
            role={error ? "alert" : "status"}
            className={`absolute top-4 left-1/2 z-30 w-[calc(100%-2rem)] max-w-lg -translate-x-1/2 rounded-xl px-4 py-3 text-center text-sm text-white shadow-lg ${
              error
                ? "bg-red-600"
                : "bg-emerald-600"
            }`}
          >
            {error || success}
          </div>
        )}

        {/* =================================
            FORMULÁRIO DE LOGIN
           ================================= */}

        <div
          className={`w-full flex-col justify-center p-8 pt-20 text-white sm:p-12 sm:pt-20 md:flex md:w-1/2 md:pt-12 ${
            showRegister
              ? "hidden"
              : "flex"
          }`}
        >
          <h1 className="mb-2 text-3xl font-black">
            Entrar
          </h1>

          <p className="mb-6 text-sm text-slate-400">
            Bem-vindo de volta! Inicie
            sessão na sua conta.
          </p>

          <form
            onSubmit={(event) =>
              void handleLogin(event)
            }
            className="space-y-4"
          >
            {/* EMAIL */}
            <input
              type="email"
              name="email"
              autoComplete="email"
              aria-label="Email"
              placeholder="Email"
              value={email}
              onChange={(event) =>
                setEmail(
                  event.target.value
                )
              }
              required
              className="w-full rounded-xl border border-white/10 bg-white/5 p-4 text-sm text-white transition-colors outline-none focus:border-orange-500"
            />

            {/* PASSWORD */}
            <input
              type="password"
              name="password"
              autoComplete="current-password"
              aria-label="Palavra-passe"
              placeholder="Palavra-passe"
              value={password}
              onChange={(event) =>
                setPassword(
                  event.target.value
                )
              }
              required
              className="w-full rounded-xl border border-white/10 bg-white/5 p-4 text-sm text-white transition-colors outline-none focus:border-orange-500"
            />

            {/* SUBMETER */}
            <button
              type="submit"
              disabled={isLoading}
              className="w-full rounded-xl bg-orange-500 py-4 font-bold text-white transition-all hover:bg-orange-600 disabled:cursor-not-allowed disabled:opacity-50"
            >
              {isLoading
                ? "A processar..."
                : "Entrar"}
            </button>
          </form>

          {/* MOBILE */}
          <p className="mt-6 text-center text-sm text-slate-400 md:hidden">
            Ainda não tem conta?{" "}
            <button
              type="button"
              onClick={() =>
                changeMode("register")
              }
              className="font-semibold text-orange-400 hover:text-orange-300"
            >
              Criar conta
            </button>
          </p>
        </div>

        {/* =================================
            FORMULÁRIO DE REGISTO
           ================================= */}

        <div
          className={`w-full flex-col justify-center p-8 pt-20 text-white sm:p-12 sm:pt-20 md:ml-auto md:flex md:w-1/2 md:pt-12 ${
            showRegister
              ? "flex"
              : "hidden"
          }`}
        >
          <h1 className="mb-2 text-3xl font-black">
            Criar Conta
          </h1>

          <p className="mb-6 text-sm text-slate-400">
            Junte-se à nossa rede de
            consultores imobiliários.
          </p>

          <form
            onSubmit={(event) =>
              void handleRegister(event)
            }
            className="space-y-4"
          >
            {/* NOME */}
            <input
              type="text"
              name="fullName"
              autoComplete="name"
              aria-label="Nome completo"
              placeholder="Nome Completo"
              value={regData.name}
              onChange={(event) =>
                setRegData(
                  (current) => ({
                    ...current,
                    name:
                      event.target.value,
                  })
                )
              }
              required
              className="w-full rounded-xl border border-white/10 bg-white/5 p-4 text-sm text-white transition-colors outline-none focus:border-orange-500"
            />

            {/* EMAIL */}
            <input
              type="email"
              name="registerEmail"
              autoComplete="email"
              aria-label="Email para registo"
              placeholder="Email"
              value={regData.email}
              onChange={(event) =>
                setRegData(
                  (current) => ({
                    ...current,
                    email:
                      event.target.value,
                  })
                )
              }
              required
              className="w-full rounded-xl border border-white/10 bg-white/5 p-4 text-sm text-white transition-colors outline-none focus:border-orange-500"
            />

            {/* PASSWORD */}
            <input
              type="password"
              name="registerPassword"
              autoComplete="new-password"
              aria-label="Palavra-passe para registo"
              placeholder="Palavra-passe (mín. 8 caracteres)"
              value={regData.password}
              onChange={(event) =>
                setRegData(
                  (current) => ({
                    ...current,
                    password:
                      event.target.value,
                  })
                )
              }
              required
              minLength={8}
              className="w-full rounded-xl border border-white/10 bg-white/5 p-4 text-sm text-white transition-colors outline-none focus:border-orange-500"
            />

            {/* SUBMETER */}
            <button
              type="submit"
              disabled={isLoading}
              className="w-full rounded-xl bg-orange-500 py-4 font-bold text-white transition-all hover:bg-orange-600 disabled:cursor-not-allowed disabled:opacity-50"
            >
              {isLoading
                ? "A processar..."
                : "Registar-me"}
            </button>
          </form>

          {/* MOBILE */}
          <p className="mt-6 text-center text-sm text-slate-400 md:hidden">
            Já tem conta?{" "}
            <button
              type="button"
              onClick={() =>
                changeMode("login")
              }
              className="font-semibold text-orange-400 hover:text-orange-300"
            >
              Iniciar sessão
            </button>
          </p>
        </div>

        {/* =================================
            OVERLAY DESKTOP
           ================================= */}

        <div
          className={`absolute top-0 left-0 z-20 hidden h-full w-1/2 flex-col items-center justify-center bg-orange-600 p-12 text-center text-white transition-transform duration-700 ease-in-out md:flex ${
            showRegister
              ? "translate-x-0"
              : "translate-x-full"
          }`}
        >
          <div className="mb-6 flex h-16 w-16 items-center justify-center rounded-2xl bg-white/20">
            <span className="text-2xl font-black text-white">
              F
            </span>
          </div>

          {showRegister ? (
            <>
              <h2 className="mb-4 text-3xl font-black">
                Já tem conta?
              </h2>

              <p className="mb-8 text-sm leading-relaxed text-white/80">
                Entre e explore os imóveis
                exclusivos e as ferramentas
                disponíveis.
              </p>

              <button
                type="button"
                onClick={() =>
                  changeMode("login")
                }
                disabled={isLoading}
                className="rounded-full border-2 border-white px-8 py-3 font-bold transition-all hover:bg-white hover:text-orange-600 disabled:opacity-50"
              >
                Ir para Login
              </button>
            </>
          ) : (
            <>
              <h2 className="mb-4 text-3xl font-black">
                Novo por aqui?
              </h2>

              <p className="mb-8 text-sm leading-relaxed text-white/80">
                Crie a sua conta e tenha
                acesso a ferramentas
                exclusivas — estudo de
                mercado, perfil DISC e
                muito mais.
              </p>

              <button
                type="button"
                onClick={() =>
                  changeMode("register")
                }
                disabled={isLoading}
                className="rounded-full border-2 border-white px-8 py-3 font-bold transition-all hover:bg-white hover:text-orange-600 disabled:opacity-50"
              >
                Criar Conta
              </button>
            </>
          )}
        </div>
      </div>
    </div>
  );
}