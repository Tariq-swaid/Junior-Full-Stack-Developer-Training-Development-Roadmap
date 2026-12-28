import { useState } from "react";
import { useLocation, useParams } from "react-router-dom";
import { useTranslation } from "react-i18next";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { Check, Copy, ExternalLink, XCircle } from "lucide-react";
import { publicService } from "../../services/api";
import { useLanguage } from "../../context/LanguageContext";
import { formatDisplayDateTime } from "../../services/dateTime";
import { translateApiError } from "../../services/errorTranslator";
import { CardSkeleton } from "../../components/loaders/Skeleton";
import { StatusBadge } from "./StatusBadge";

export function AppointmentDetailsPage() {
  const { token } = useParams();
  const location = useLocation();
  const { t } = useTranslation();
  const { lang } = useLanguage();
  const queryClient = useQueryClient();

  const [copied, setCopied] = useState(false);
  const [actionError, setActionError] = useState("");

  const initialData = location.state?.appointment;

  const query = useQuery({
    queryKey: ["public", "appointment", token],
    queryFn: () => publicService.getAppointmentByToken(token),
    initialData,
    enabled: Boolean(token),
  });

  const cancelMutation = useMutation({
    mutationFn: () => publicService.cancelAppointment(token),
    onSuccess: (updated) => {
      setActionError("");
      queryClient.setQueryData(["public", "appointment", token], updated);
    },
    onError: (err) => setActionError(translateApiError(err)),
  });

  const appt = query.data;

  const handleCopyCode = async () => {
    if (!appt?.shortCode) return;
    try {
      await navigator.clipboard.writeText(appt.shortCode);
      setCopied(true);
      setTimeout(() => setCopied(false), 1800);
    } catch {
      setCopied(false);
    }
  };

  if (query.isLoading && !appt) {
    return (
      <div className="mx-auto max-w-2xl">
        <CardSkeleton rows={6} />
      </div>
    );
  }

  if (query.isError || !appt) {
    return (
      <div className="mx-auto max-w-2xl rounded-[var(--radius-lg)] border border-[var(--status-cancelled-bg)] bg-[var(--status-cancelled-bg)]/40 p-6 text-sm text-[var(--status-cancelled-fg)]">
        {translateApiError(query.error)}
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-2xl space-y-5">
      <div className="rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-6 shadow-[var(--shadow-sm)]">
        <div className="flex flex-wrap items-start justify-between gap-3">
          <div>
            <h1 className="text-xl font-bold text-[var(--color-text)]">
              {t("booking.appointmentDetails", "تفاصيل الموعد")}
            </h1>
            <p className="mt-1 text-xs text-[var(--color-text-muted)]">
              {appt.serviceName}
            </p>
          </div>
          <StatusBadge status={appt.status} />
        </div>

        <div className="mt-5 grid grid-cols-1 gap-4 rounded-[var(--radius-md)] bg-[var(--color-surface-muted)] p-4 text-sm sm:grid-cols-2">
          <div>
            <span className="block text-xs text-[var(--color-text-muted)]">
              {t("booking.shortCode", "رمز الحجز")}
            </span>
            <div className="mt-1 flex items-center gap-2">
              <strong className="latin-nums text-base text-[var(--color-text)]">
                {appt.shortCode}
              </strong>
              <button
                type="button"
                onClick={handleCopyCode}
                className="inline-flex items-center gap-1 rounded-[var(--radius-sm)] border border-[var(--color-border)] bg-[var(--color-surface)] px-2 py-1 text-xs"
              >
                {copied ? (
                  <Check className="h-3.5 w-3.5 text-emerald-600" />
                ) : (
                  <Copy className="h-3.5 w-3.5" />
                )}
                {copied ? "Copied" : "Copy"}
              </button>
            </div>
          </div>

          <div>
            <span className="block text-xs text-[var(--color-text-muted)]">
              {t("booking.doctor", "الطبيب")}
            </span>
            <strong className="mt-1 block text-[var(--color-text)]">
              {appt.doctorName}
            </strong>
          </div>

          <div>
            <span className="block text-xs text-[var(--color-text-muted)]">
              {t("booking.dateTime", "الوقت")}
            </span>
            <strong className="latin-nums mt-1 block text-[var(--color-text)]">
              {formatDisplayDateTime(appt.start, lang)}
            </strong>
          </div>

          <div>
            <span className="block text-xs text-[var(--color-text-muted)]">
              {t("booking.patient", "المريض")}
            </span>
            <strong className="mt-1 block text-[var(--color-text)]">
              {appt.patientName}{" "}
              <span className="latin-nums text-xs">({appt.maskedPhone})</span>
            </strong>
          </div>

          <div>
            <span className="block text-xs text-[var(--color-text-muted)]">
              {t("booking.price", "السعر")}
            </span>
            <strong className="latin-nums mt-1 block text-[var(--color-primary)]">
              {appt.price}
            </strong>
          </div>

          {appt.expiresAt && (
            <div>
              <span className="block text-xs text-[var(--color-text-muted)]">
                {t("booking.expiresAt", "ينتهي التأكيد عند")}
              </span>
              <strong className="latin-nums mt-1 block text-[var(--color-text)]">
                {formatDisplayDateTime(appt.expiresAt, lang)}
              </strong>
            </div>
          )}
        </div>

        {appt.patientNote && (
          <div className="mt-4 rounded-[var(--radius-md)] border border-[var(--color-border)] p-3 text-xs text-[var(--color-text-muted)]">
            <strong className="text-[var(--color-text)]">
              {t("booking.note", "ملاحظات")}:{" "}
            </strong>
            {appt.patientNote}
          </div>
        )}

        {actionError && (
          <div
            role="alert"
            className="mt-4 rounded-[var(--radius-md)] bg-[var(--status-cancelled-bg)] p-3 text-xs font-medium text-[var(--status-cancelled-fg)]"
          >
            {actionError}
          </div>
        )}

        <div className="mt-6 flex flex-wrap gap-3">
          {appt.whatsAppConfirmationLink && (
            <a
              href={appt.whatsAppConfirmationLink}
              target="_blank"
              rel="noopener noreferrer"
              className="inline-flex items-center gap-2 rounded-[var(--radius-md)] bg-[var(--color-primary)] px-4 py-2 text-sm font-medium text-[var(--color-text-inverse)] hover:bg-[var(--color-primary-hover)]"
            >
              <ExternalLink className="h-4 w-4" />
              {t("booking.confirmViaWhatsapp", "تأكيد عبر واتساب")}
            </a>
          )}

          {appt.canCancel && (
            <button
              type="button"
              disabled={cancelMutation.isPending}
              onClick={() => cancelMutation.mutate()}
              className="inline-flex items-center gap-2 rounded-[var(--radius-md)] border border-[var(--status-cancelled-fg)]/30 bg-[var(--status-cancelled-bg)] px-4 py-2 text-sm font-medium text-[var(--status-cancelled-fg)] disabled:opacity-60"
            >
              <XCircle className="h-4 w-4" />
              {cancelMutation.isPending
                ? t("loading.page")
                : t("booking.cancelAppointment", "إلغاء الموعد")}
            </button>
          )}
        </div>
      </div>
    </div>
  );
}
