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
import { BookingPage } from "./features/publicBooking/BookingPage";
import { AppointmentDetailsPage } from "./features/publicBooking/AppointmentDetailsPage";
import { LoginPage } from "./features/auth/LoginPage";
import { StaffAppointmentsPage } from "./features/staff/StaffAppointmentsPage";
import { StaffSearchPage } from "./features/staff/StaffSearchPage";
import { NeedsReschedulePage } from "./features/staff/NeedsReschedulePage";
import { AdminConsolePage } from "./features/admin/AdminConsolePage";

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

createRoot(document.getElementById("root")).render(
  <StrictMode>
    <ErrorBoundary>
      <QueryClientProvider client={queryClient}>
        <LanguageProvider>
          <AuthProvider>
            <BrowserRouter>
              <Routes>
                <Route element={<AppShell />}>
                  <Route index element={<BookingPage />} />
                  <Route
                    path="appointments/:token"
                    element={<AppointmentDetailsPage />}
                  />

                  <Route path="login" element={<LoginPage />} />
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
                        <StaffAppointmentsPage />
                      </ProtectedRoute>
                    }
                  />
                  <Route
                    path="staff/search"
                    element={
                      <ProtectedRoute
                        allowedRoles={[ROLE_TYPE.Admin, ROLE_TYPE.Receptionist]}
                      >
                        <StaffSearchPage />
                      </ProtectedRoute>
                    }
                  />
                  <Route
                    path="staff/needs-reschedule"
                    element={
                      <ProtectedRoute
                        allowedRoles={[ROLE_TYPE.Admin, ROLE_TYPE.Receptionist]}
                      >
                        <NeedsReschedulePage />
                      </ProtectedRoute>
                    }
                  />
                  <Route
                    path="admin/*"
                    element={
                      <ProtectedRoute allowedRoles={[ROLE_TYPE.Admin]}>
                        <AdminConsolePage />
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
