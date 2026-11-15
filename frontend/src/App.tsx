import {
  BrowserRouter,
  Routes,
  Route,
  Outlet,
  Navigate,
} from "react-router-dom";

import { AuthProvider } from "./context/AuthContext";
import { ProtectedRoute } from "./context/ProtectedRoute";
import { AdminRoute } from "./context/AdminRoute";
 
import Navbar from "./components/Navbar";
 
import Home from "./pages/Home";
import AboutMe from "./pages/AboutMe";
import Properties from "./pages/Properties";
import PropertyDetail from "./pages/PropertyDetail";
import Posts from "./pages/Posts";
import PostDetail from "./pages/PostDetail";
import Login from "./pages/Login";
 
import DashboardLayout from "./pages/Dashboard/DashboardLayout";
import Favorites from "./pages/Dashboard/Favorites";
import Settings from "./pages/Dashboard/Settings";
import MarketStudy from "./pages/Dashboard/MarketStudy";
import MarketDashboard from "./pages/Dashboard/MarketDashboard";
import DiscQuiz from "./pages/Dashboard/Discquiz";
 
import AdminLayout from "./pages/Admin/AdminLayout";
import Overview from "./pages/Admin/Overview";

import AdminProperties from "./pages/Admin/Content/AdminProperties";
import AdminPosts from "./pages/Admin/Content/AdminPosts";
import AdminAboutMe from "./pages/Admin/Content/AdminAboutMe";
import AdminTestimonials from "./pages/Admin/Content/AdminTestimonials";
import AdminDisc from "./pages/Admin/Content/AdminDisc";
import Leads from "./pages/Admin/CRM/Leads";
import AdminEvaluations from "./pages/Admin/CRM/AdminEvaluation";
import Clients from "./pages/Admin/Users/Clients";

import AdminSettings from "./pages/Admin/AdminSettings";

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
              LOGIN
             ================================= */}

          <Route
            path="/login"
            element={<Login />}
          />

          {/* =================================
              ROTAS AUTENTICADAS
             ================================= */}

          <Route element={<LayoutComNavbar />}>
            <Route element={<ProtectedRoute />}>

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

              {/* Dashboard do utilizador */}
              <Route
                path="/dashboard"
                element={<DashboardLayout />}
              >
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

              {/* DEFINIÇÕES DO ADMINISTRADOR */}
              <Route
                path="definicoes"
                element={<AdminSettings />}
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