
import {
  BrowserRouter,
  Routes,
  Route,
  Outlet,
  Navigate,
} from "react-router-dom";

import { AuthProvider } from "../features/auth/context/AuthContext";
import { ProtectedRoute } from "../features/auth/routes/ProtectedRoute";
import { AdminRoute } from "../features/auth/routes/AdminRoute";
import { ClientRoute } from "../features/auth/routes/ClientRoute";

import { ConsultantRoute } from
  "../features/auth/routes/ConsultantRoute";

import ConsultantLayout from
  "../layouts/ConsultantLayout";

import ConsultantOverview from
  "../pages/consultant/ConsultantOverview";

import Navbar from "../shared/components/Navbar";

// ==========================================
// PÁGINAS PÚBLICAS
// ==========================================

import Home from "../pages/public/Home";

import AboutMe from "../features/profile/pages/AboutMe";

import Properties from "../features/properties/pages/Properties";
import PropertyDetail from "../features/properties/pages/PropertyDetail";

import Posts from "../features/posts/pages/Posts";
import PostDetail from "../features/posts/pages/PostDetail";

import Login from "../features/auth/pages/Login";

// ==========================================
// DASHBOARD DO CLIENTE
// ==========================================

import ClientLayout from "../layouts/ClientLayout";

import Favorites from "../features/favorites/pages/Favorites";

import Settings from "../features/settings/pages/Settings";

import MarketStudy from "../features/evaluations/pages/MarketStudy";

import MarketDashboard from "../features/market/pages/MarketDashboard";

import DiscQuiz from "../features/disc/pages/Discquiz";

// ==========================================
// ADMIN DASHBOARD
// ==========================================

import AdminLayout from "../layouts/AdminLayout";

import Overview from "../pages/admin/Overview";

import AdminProperties from "../features/properties/pages/AdminProperties";

import AdminPosts from "../features/posts/pages/AdminPosts";

import AdminAboutMe from "../features/profile/pages/AdminAboutMe";

import AdminTestimonials from "../features/testimonials/pages/AdminTestimonials";

import AdminDisc from "../features/disc/pages/AdminDisc";

import Leads from "../features/leads/pages/Leads";

import AdminEvaluations from "../features/evaluations/pages/AdminEvaluation";

import Clients from "../features/users/pages/Clients";

import AdminSettings from "../features/settings/pages/AdminSettings";

import AdminPropertyVisits from "../features/visits/pages/AdminPropertyVisits";

// ==========================================
// LAYOUT PÚBLICO
// ==========================================

/**
 * Apresenta a Navbar principal apenas
 * nas páginas públicas da plataforma.
 *
 * A Área Pessoal e o AdminDashboard
 * utilizam os seus próprios layouts.
 */
function LayoutComNavbar() {
  return (
    <>
      <Navbar />

      <main className="pt-24">
        <Outlet />
      </main>
    </>
  );
}

// ==========================================
// COMPONENTE PRINCIPAL
// ==========================================

export default function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>

          {/* =================================
              ROTAS PÚBLICAS
             ================================= */}

          <Route element={<LayoutComNavbar />}>

            <Route
              path="/"
              element={<Home />}
            />

            <Route
              path="/sobre"
              element={<AboutMe />}
            />

            <Route
              path="/imoveis"
              element={<Properties />}
            />

            <Route
              path="/imoveis/:id"
              element={<PropertyDetail />}
            />

            <Route
              path="/mercado"
              element={<Posts />}
            />

            <Route
              path="/mercado/:slug"
              element={<PostDetail />}
            />

          </Route>

          {/* =================================
              AUTENTICAÇÃO
             ================================= */}

          <Route
            path="/login"
            element={<Login />}
          />

          {/* =================================
              FUNCIONALIDADES PROTEGIDAS
              COM NAVBAR PÚBLICA
             ================================= */}

          <Route element={<ProtectedRoute />}>

            <Route element={<LayoutComNavbar />}>

              <Route
                path="/avaliacao"
                element={<MarketStudy />}
              />

              <Route
                path="/observatorio"
                element={<MarketDashboard />}
              />

              <Route
                path="/discquiz"
                element={<DiscQuiz />}
              />

            </Route>

            {/* ===============================
                DASHBOARD DO CLIENTE

                Sem Navbar pública.
                O DashboardLayout apresenta
                a navegação própria.
               =============================== */}

            <Route element={<ClientRoute />}>
              <Route
                path="/dashboard"
                element={<ClientLayout  />}
              >
                <Route
                  index
                  element={<Navigate to="favoritos" replace />}
                />

                <Route
                  path="favoritos"
                  element={<Favorites />}
                />

                <Route
                  path="definicoes"
                  element={<Settings />}
                />
              </Route>
            </Route>

          </Route>

          {/* =================================
                ROTAS ADMINISTRATIVAS
              ================================= */}

            <Route element={<AdminRoute />}>
              <Route
                path="/admin"
                element={<AdminLayout />}
              >
                <Route
                  index
                  element={<Overview />}
                />

                <Route
                  path="gestaoimoveis"
                  element={<AdminProperties />}
                />

                <Route
                  path="testemunhos"
                  element={<AdminTestimonials />}
                />

                <Route
                  path="posts"
                  element={<AdminPosts />}
                />

                <Route
                  path="sobre-mim"
                  element={<AdminAboutMe />}
                />

                <Route
                  path="disc"
                  element={<AdminDisc />}
                />

                <Route
                  path="leads"
                  element={<Leads />}
                />

                <Route
                  path="avaliacoes"
                  element={<AdminEvaluations />}
                />

                <Route
                  path="clientes"
                  element={<Clients />}
                />

                <Route
                  path="definicoes"
                  element={<AdminSettings />}
                />

                <Route
                  path="visitas"
                  element={<AdminPropertyVisits />}
                />
              </Route>
            </Route>

            {/* =================================
                DASHBOARD DO CONSULTOR
              ================================= */}

            <Route element={<ConsultantRoute />}>
              <Route
                path="/consultant"
                element={<ConsultantLayout />}
              >
                <Route
                  index
                  element={<ConsultantOverview />}
                />
              </Route>
            </Route>

            {/* =================================
                ROTA NÃO ENCONTRADA
              ================================= */}

            <Route
              path="*"
              element={<Navigate to="/" replace />}
            />

        </Routes>
      </BrowserRouter>
    </AuthProvider>
  );
}
