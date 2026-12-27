import { useTranslation } from "react-i18next";

export function PageLoader() {
  const { t } = useTranslation();

  return (
    <div
      role="status"
      aria-live="polite"
      className="fixed inset-0 z-50 flex flex-col items-center justify-center gap-3 bg-[var(--color-bg)]/90 backdrop-blur-xs"
    >
      <div className="h-10 w-10 animate-spin rounded-full border-4 border-[var(--color-border)] border-t-[var(--color-primary)]" />
      <p className="text-sm font-medium text-[var(--color-text-muted)]">
        {t("loading.page")}
      </p>
    </div>
  );
}
