import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { BrowserRouter, Route, Routes } from "react-router-dom";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import "./index.css";
import "./i18n";
import { LanguageProvider } from "./context/LanguageContext";
import { AuthProvider } from "./context/AuthContext";
import { ErrorBoundary } from "./components/ErrorBoundary";
import { AppShell } from "./app/AppShell";
import { ProtectedRoute } from "./app/ProtectedRoute";
import { ErrorPage } from "./pages/ErrorPage";
import { ROLE_TYPE } from "./config/enums";
import { Phase1TestPage } from "./pages/Phase1TestPage";
const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: 1,
      refetchOnWindowFocus: false,
    },
    mutations: {
      retry: 0,
    },
  },
});

const Placeholder = ({ title }) => (
  <div className="rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-6">
    <h1 className="text-lg font-bold text-[var(--color-text)]">{title}</h1>
  </div>
);

createRoot(document.getElementById("root")).render(
  <StrictMode>
    <ErrorBoundary>
      <QueryClientProvider client={queryClient}>
        <LanguageProvider>
          <AuthProvider>
            <BrowserRouter>
              <Routes>
                <Route element={<AppShell />}>
                  <Route
                    index
                    element={<Placeholder title="Public Booking (Phase 2)" />}
                  />
                  <Route
                    path="appointments/:token"
                    element={
                      <Placeholder title="Appointment Details (Phase 2)" />
                    }
                  />
                  <Route
                    path="login"
                    element={<Placeholder title="Login (Phase 3)" />}
                  />
                  <Route path="test" element={<Phase1TestPage />} />
                  <Route
                    path="staff/appointments"
                    element={
                      <ProtectedRoute
                        allowedRoles={[
                          ROLE_TYPE.Admin,
                          ROLE_TYPE.Receptionist,
                          ROLE_TYPE.Doctor,
                        ]}
                      >
                        <Placeholder title="Staff Appointments (Phase 3/4)" />
                      </ProtectedRoute>
                    }
                  />
                  <Route
                    path="staff/search"
                    element={
                      <ProtectedRoute
                        allowedRoles={[ROLE_TYPE.Admin, ROLE_TYPE.Receptionist]}
                      >
                        <Placeholder title="Search (Phase 3)" />
                      </ProtectedRoute>
                    }
                  />
                  <Route
                    path="staff/needs-reschedule"
                    element={
                      <ProtectedRoute
                        allowedRoles={[ROLE_TYPE.Admin, ROLE_TYPE.Receptionist]}
                      >
                        <Placeholder title="Needs Reschedule (Phase 3)" />
                      </ProtectedRoute>
                    }
                  />
                  <Route
                    path="admin/*"
                    element={
                      <ProtectedRoute allowedRoles={[ROLE_TYPE.Admin]}>
                        <Placeholder title="Admin Console (Phase 5)" />
                      </ProtectedRoute>
                    }
                  />
                  <Route path="*" element={<ErrorPage status={404} />} />
                </Route>
              </Routes>
            </BrowserRouter>
          </AuthProvider>
        </LanguageProvider>
      </QueryClientProvider>
    </ErrorBoundary>
  </StrictMode>,
);
