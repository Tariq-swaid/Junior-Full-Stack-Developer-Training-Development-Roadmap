import { useState } from "react";
import { useLocation, useNavigate } from "react-router-dom";
import { useTranslation } from "react-i18next";
import { useMutation } from "@tanstack/react-query";
import { Lock, Mail } from "lucide-react";
import { useAuth } from "../../context/AuthContext";
import { ROLE_TYPE } from "../../config/enums";
import { translateApiError } from "../../services/errorTranslator";

export function LoginPage() {
  const { t } = useTranslation();
  const { login, sessionNotice } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [errorMsg, setErrorMsg] = useState("");

  const loginMutation = useMutation({
    mutationFn: (payload) => login(payload),
    onSuccess: (session) => {
      setErrorMsg("");
      const from = location.state?.from;
      if (from && from !== "/login") {
        navigate(from, { replace: true });
        return;
      }
      if (session?.user?.roleId === ROLE_TYPE.Admin) {
        navigate("/admin/services", { replace: true });
      } else {
        navigate("/staff/appointments", { replace: true });
      }
    },
    onError: (err) => {
      setErrorMsg(translateApiError(err));
    },
  });

  const handleSubmit = (e) => {
    e.preventDefault();
    setErrorMsg("");
    loginMutation.mutate({ email: email.trim(), password });
  };

  return (
    <div className="mx-auto flex min-h-[70vh] max-w-md items-center justify-center px-2">
      <form
        onSubmit={handleSubmit}
        className="w-full space-y-4 rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-6 shadow-[var(--shadow-md)]"
      >
        <div>
          <h1 className="text-xl font-bold text-[var(--color-text)]">
            {t("auth.title", "تسجيل الدخول للطاقم")}
          </h1>
          <p className="mt-1 text-xs text-[var(--color-text-muted)]">
            {t(
              "auth.subtitle",
              "أدخل البريد الإلكتروني وكلمة المرور للوصول إلى لوحة العيادة.",
            )}
          </p>
        </div>

        {sessionNotice === "sessionExpired" && !errorMsg && (
          <div
            role="status"
            className="rounded-[var(--radius-md)] bg-[var(--status-pending-bg)] p-3 text-xs font-medium text-[var(--status-pending-fg)]"
          >
            {t("errors.sessionExpired")}
          </div>
        )}

        <div>
          <label className="mb-1 block text-xs font-medium text-[var(--color-text)]">
            {t("auth.email", "البريد الإلكتروني")}
          </label>
          <div className="relative">
            <Mail className="pointer-events-none absolute top-1/2 start-3 h-4 w-4 -translate-y-1/2 text-[var(--color-text-muted)]" />
            <input
              type="email"
              required
              dir="ltr"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="reception@clinic.local"
              className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] py-2 ps-9 pe-3 text-start text-sm text-[var(--color-text)] outline-none focus:border-[var(--color-primary)]"
            />
          </div>
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium text-[var(--color-text)]">
            {t("auth.password", "كلمة المرور")}
          </label>
          <div className="relative">
            <Lock className="pointer-events-none absolute top-1/2 start-3 h-4 w-4 -translate-y-1/2 text-[var(--color-text-muted)]" />
            <input
              type="password"
              required
              dir="ltr"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] py-2 ps-9 pe-3 text-start text-sm text-[var(--color-text)] outline-none focus:border-[var(--color-primary)]"
            />
          </div>
        </div>

        {errorMsg && (
          <div
            role="alert"
            className="rounded-[var(--radius-md)] bg-[var(--status-cancelled-bg)] p-3 text-xs font-medium text-[var(--status-cancelled-fg)]"
          >
            {errorMsg}
          </div>
        )}

        <button
          type="submit"
          disabled={loginMutation.isPending}
          className="w-full rounded-[var(--radius-md)] bg-[var(--color-primary)] px-4 py-2.5 text-sm font-semibold text-[var(--color-text-inverse)] hover:bg-[var(--color-primary-hover)] disabled:opacity-60"
        >
          {loginMutation.isPending
            ? t("loading.page")
            : t("auth.submit", "دخول")}
        </button>
      </form>
    </div>
  );
}
