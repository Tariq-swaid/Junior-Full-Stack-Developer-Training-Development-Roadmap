import { useTranslation } from "react-i18next";
import { useQuery } from "@tanstack/react-query";
import { Calendar, FileText, X } from "lucide-react";
import { staffAppointmentsService } from "../../services/api";
import { useLanguage } from "../../context/LanguageContext";
import { formatDisplayDateTime } from "../../services/dateTime";
import { translateApiError } from "../../services/errorTranslator";
import { CardSkeleton } from "../../components/loaders/Skeleton";
import { StatusBadge } from "../publicBooking/StatusBadge";

export function PatientVisitsDrawer({ patientId, patientName, onClose }) {
  const { t } = useTranslation();
  const { lang } = useLanguage();

  const visitsQuery = useQuery({
    queryKey: ["staff", "patient-visits", patientId],
    queryFn: () => staffAppointmentsService.getPatientVisits(patientId),
    enabled: Boolean(patientId),
  });

  const visits = visitsQuery.data ?? [];

  return (
    <div className="fixed inset-0 z-50 flex justify-end bg-slate-900/40">
      <div className="flex h-full w-full max-w-lg flex-col bg-[var(--color-surface)] shadow-[var(--shadow-md)]">
        {/* Header */}
        <div className="flex items-center justify-between border-b border-[var(--color-border)] px-5 py-4">
          <div>
            <h2 className="text-base font-bold text-[var(--color-text)]">
              {t("doctor.patientHistoryTitle", "سجل زيارات المريض")}
            </h2>
            <p className="text-xs text-[var(--color-text-muted)]">
              {patientName}
            </p>
          </div>
          <button
            type="button"
            onClick={onClose}
            aria-label={t("doctor.close", "إغلاق")}
            className="rounded-[var(--radius-sm)] p-1.5 text-[var(--color-text-muted)] hover:bg-[var(--color-surface-muted)]"
          >
            <X className="h-4 w-4" />
          </button>
        </div>

        {/* Body */}
        <div className="flex-1 space-y-3 overflow-y-auto p-5">
          {visitsQuery.isLoading ? (
            <>
              <CardSkeleton rows={3} />
              <CardSkeleton rows={3} />
            </>
          ) : visitsQuery.isError ? (
            <div className="rounded-[var(--radius-md)] bg-[var(--status-cancelled-bg)] p-3 text-xs text-[var(--status-cancelled-fg)]">
              {translateApiError(visitsQuery.error)}
            </div>
          ) : !visits.length ? (
            <div className="rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface-muted)]/40 p-6 text-center text-sm text-[var(--color-text-muted)]">
              {t("doctor.noVisits", "لا توجد زيارات سابقة مسجلة لهذا المريض.")}
            </div>
          ) : (
            visits.map((visit) => (
              <div
                key={visit.id}
                className="space-y-2 rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-[var(--shadow-sm)]"
              >
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <div className="flex items-center gap-1.5 text-xs font-semibold text-[var(--color-text)]">
                    <Calendar className="h-3.5 w-3.5 text-[var(--color-primary)]" />
                    <span className="latin-nums">
                      {formatDisplayDateTime(visit.start, lang)}
                    </span>
                  </div>
                  <StatusBadge status={visit.status} />
                </div>

                <div className="text-xs text-[var(--color-text-muted)]">
                  <strong className="text-[var(--color-text)]">
                    {visit.serviceName}
                  </strong>
                  {visit.doctorName ? ` · ${visit.doctorName}` : ""}
                </div>

                {(visit.clinicalNotes || visit.notes) && (
                  <div className="rounded-[var(--radius-md)] bg-[var(--color-primary-soft)] p-3 text-xs text-[var(--color-text)]">
                    <div className="mb-1 flex items-center gap-1 font-semibold text-[var(--color-primary)]">
                      <FileText className="h-3.5 w-3.5" />
                      <span>
                        {t("doctor.clinicalNotes", "الملاحظات الطبية")}
                      </span>
                    </div>
                    <p className="whitespace-pre-wrap leading-relaxed">
                      {visit.clinicalNotes || visit.notes}
                    </p>
                  </div>
                )}
              </div>
            ))
          )}
        </div>
      </div>
    </div>
  );
}
