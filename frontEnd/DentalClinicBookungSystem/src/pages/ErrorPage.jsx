import { Link } from "react-router-dom";
import { useTranslation } from "react-i18next";
import { AlertTriangle, RotateCcw, Home } from "lucide-react";

export function ErrorPage({ status = 404, message, onRetry }) {
  const { t } = useTranslation();

  const resolvedMessage =
    message ||
    (status === 403
      ? t("errors.forbidden")
      : status === 404
        ? t("errors.notFound")
        : t("errors.generic"));

  return (
    <div className="flex min-h-[70vh] flex-col items-center justify-center px-4 text-center">
      <div className="w-full max-w-md rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-6 shadow-[var(--shadow-md)]">
        <div className="mx-auto mb-3 flex h-12 w-12 items-center justify-center rounded-[var(--radius-full)] bg-[var(--color-primary-soft)] text-[var(--color-primary)]">
          <AlertTriangle className="h-6 w-6" />
        </div>
        <p className="latin-nums text-2xl font-bold text-[var(--color-text)]">
          {status}
        </p>
        <p className="mt-2 text-sm text-[var(--color-text-muted)]">
          {resolvedMessage}
        </p>

        <div className="mt-5 flex flex-wrap items-center justify-center gap-3">
          {onRetry && (
            <button
              type="button"
              onClick={onRetry}
              className="inline-flex items-center gap-2 rounded-[var(--radius-md)] bg-[var(--color-primary)] px-4 py-2 text-sm font-medium text-[var(--color-text-inverse)] hover:bg-[var(--color-primary-hover)]"
            >
              <RotateCcw className="h-4 w-4" />
              {t("actions.retry")}
            </button>
          )}
          <Link
            to="/"
            className="inline-flex items-center gap-2 rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-4 py-2 text-sm font-medium text-[var(--color-text)] hover:bg-[var(--color-surface-muted)]"
          >
            <Home className="h-4 w-4" />
            {t("actions.goHome")}
          </Link>
        </div>
      </div>
    </div>
  );
}
