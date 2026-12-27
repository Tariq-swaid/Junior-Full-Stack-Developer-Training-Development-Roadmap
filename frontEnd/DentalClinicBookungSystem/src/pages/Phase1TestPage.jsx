import { useState } from "react";
import { useTranslation } from "react-i18next";
import { httpClient } from "../services/api/httpClient";
import { ENDPOINTS } from "../config/endpoints";
import { useAuth } from "../context/AuthContext";
import { translateApiError } from "../services/errorTranslator";
import { toAmmanLocalIso } from "../services/dateTime";
import { CardSkeleton } from "../components/loaders/Skeleton";
import { PageLoader } from "../components/loaders/PageLoader";

export function Phase1TestPage() {
  const { t } = useTranslation();
  const { isAuthenticated, user, roleId, login, logout } = useAuth();
  const [result, setResult] = useState(null);
  const [showLoader, setShowLoader] = useState(false);
  const [showSkeleton, setShowSkeleton] = useState(false);
  const [crash, setCrash] = useState(false);

  if (crash) throw new Error("Simulated UI Crash for ErrorBoundary test");

  const testPublicApi = async () => {
    try {
      const { data } = await httpClient.get(ENDPOINTS.public.services);
      setResult({ ok: true, title: "GET /api/public/services", data });
    } catch (err) {
      setResult({
        ok: false,
        title: err.code,
        message: translateApiError(err),
      });
    }
  };

  const testDemoLogin = async (email) => {
    try {
      const session = await login({ email, password: "Clinic@123" });
      setResult({
        ok: true,
        title: `Logged in as ${email}`,
        data: session.user,
      });
    } catch (err) {
      setResult({
        ok: false,
        title: err.code,
        message: translateApiError(err),
      });
    }
  };

  const testErrorTranslation = () => {
    const fakeError = { status: 409, code: "Appointment.SlotTaken" };
    setResult({
      ok: false,
      title: fakeError.code,
      message: translateApiError(fakeError),
    });
  };

  return (
    <div className="space-y-4">
      {showLoader && <PageLoader />}

      <div className="rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4">
        <h1 className="text-lg font-bold text-[var(--color-text)]">
          Phase 1 Live Test
        </h1>
        <p className="mt-1 text-xs text-[var(--color-text-muted)] latin-nums">
          Amman Local ISO: {toAmmanLocalIso(new Date())}
        </p>

        <div className="mt-4 flex flex-wrap gap-2">
          <button
            type="button"
            onClick={testPublicApi}
            className="rounded-[var(--radius-md)] bg-[var(--color-primary)] px-3 py-1.5 text-xs font-medium text-white"
          >
            Test Public API
          </button>
          <button
            type="button"
            onClick={() => testDemoLogin("admin@clinic.local")}
            className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-1.5 text-xs font-medium"
          >
            Login Admin
          </button>
          <button
            type="button"
            onClick={() => testDemoLogin("reception@clinic.local")}
            className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-1.5 text-xs font-medium"
          >
            Login Reception
          </button>
          <button
            type="button"
            onClick={() => testDemoLogin("layla@clinic.local")}
            className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-1.5 text-xs font-medium"
          >
            Login Doctor
          </button>
          <button
            type="button"
            onClick={testErrorTranslation}
            className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-1.5 text-xs font-medium"
          >
            Test Error Code
          </button>
          <button
            type="button"
            onClick={() => setShowSkeleton((v) => !v)}
            className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-1.5 text-xs font-medium"
          >
            Toggle Skeleton
          </button>
          <button
            type="button"
            onClick={() => {
              setShowLoader(true);
              setTimeout(() => setShowLoader(false), 1500);
            }}
            className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-1.5 text-xs font-medium"
          >
            Test PageLoader (1.5s)
          </button>
          <button
            type="button"
            onClick={() => setCrash(true)}
            className="rounded-[var(--radius-md)] bg-[var(--status-cancelled-bg)] px-3 py-1.5 text-xs font-medium text-[var(--status-cancelled-fg)]"
          >
            Test ErrorBoundary
          </button>
          {isAuthenticated && (
            <button
              type="button"
              onClick={logout}
              className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-1.5 text-xs font-medium"
            >
              {t("nav.logout")}
            </button>
          )}
        </div>
      </div>

      <div className="rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4 text-xs">
        <strong>Auth State:</strong>{" "}
        {isAuthenticated
          ? `${user?.fullName} (roleId: ${roleId})`
          : "Not authenticated"}
      </div>

      {showSkeleton && <CardSkeleton rows={3} />}

      {result && (
        <pre
          dir="ltr"
          className="overflow-auto rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4 text-xs"
        >
          {JSON.stringify(result, null, 2)}
        </pre>
      )}
    </div>
  );
}
