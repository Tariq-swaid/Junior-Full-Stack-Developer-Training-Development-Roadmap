import { useTranslation } from "react-i18next";
import { StatusBadge } from "../publicBooking/StatusBadge";
import { useLanguage } from "../../context/LanguageContext";
import { formatDisplayDateTime } from "../../services/dateTime";
import { CardSkeleton } from "../../components/loaders/Skeleton";
import {
  APPOINTMENT_STATUS,
  normalizeAppointmentStatus,
} from "../../config/enums";

const TERMINAL_STATUSES = new Set([
  APPOINTMENT_STATUS.Completed,
  APPOINTMENT_STATUS.Cancelled,
  APPOINTMENT_STATUS.NoShow,
  APPOINTMENT_STATUS.Expired,
]);

export function AppointmentsTable({
  items = [],
  isLoading,
  emptyText,
  onSelectStatus,
  onCompleteVisit,
  onViewHistory,
  canChangeStatus = true,
}) {
  const { t } = useTranslation();
  const { lang } = useLanguage();

  if (isLoading) {
    return (
      <div className="space-y-3">
        <CardSkeleton rows={2} />
        <CardSkeleton rows={2} />
      </div>
    );
  }

  if (!items.length) {
    return (
      <div className="rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-6 text-center text-sm text-[var(--color-text-muted)]">
        {emptyText}
      </div>
    );
  }

  const hasAnyAction = Boolean(
    onViewHistory || (canChangeStatus && (onCompleteVisit || onSelectStatus)),
  );

  return (
    <div className="overflow-x-auto rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] shadow-[var(--shadow-sm)]">
      <table className="w-full border-collapse text-start text-sm">
        <thead>
          <tr className="border-b border-[var(--color-border)] bg-[var(--color-surface-muted)] text-xs font-semibold text-[var(--color-text-muted)]">
            <th className="px-4 py-3 text-start">{t("staff.time")}</th>
            <th className="px-4 py-3 text-start">{t("staff.patient")}</th>
            <th className="px-4 py-3 text-start">{t("staff.service")}</th>
            <th className="px-4 py-3 text-start">{t("staff.doctor")}</th>
            <th className="px-4 py-3 text-start">{t("staff.status")}</th>
            {hasAnyAction && (
              <th className="px-4 py-3 text-end">{t("staff.actions")}</th>
            )}
          </tr>
        </thead>
        <tbody className="divide-y divide-[var(--color-border)]">
          {items.map((appt) => {
            const status = normalizeAppointmentStatus(appt.status);
            const isTerminal = TERMINAL_STATUSES.has(status);
            const canComplete =
              canChangeStatus &&
              Boolean(onCompleteVisit) &&
              status === APPOINTMENT_STATUS.CheckedIn;
            const canEditStatus =
              canChangeStatus &&
              Boolean(onSelectStatus) &&
              !isTerminal &&
              status !== APPOINTMENT_STATUS.CheckedIn;

            return (
              <tr
                key={appt.id}
                className="hover:bg-[var(--color-surface-muted)]/40"
              >
                <td className="latin-nums whitespace-nowrap px-4 py-3 text-xs font-medium">
                  {formatDisplayDateTime(appt.start, lang)}
                </td>
                <td className="px-4 py-3">
                  <div className="font-medium text-[var(--color-text)]">
                    {appt.patientName}
                  </div>
                  <div className="latin-nums text-xs text-[var(--color-text-muted)]">
                    {appt.phone || appt.maskedPhone}
                  </div>
                </td>
                <td className="px-4 py-3 text-xs text-[var(--color-text)]">
                  {appt.serviceName}
                </td>
                <td className="px-4 py-3 text-xs text-[var(--color-text-muted)]">
                  {appt.doctorName}
                </td>
                <td className="px-4 py-3">
                  <StatusBadge
                    status={appt.status}
                    needsReschedule={Boolean(appt.needsReschedule)}
                  />
                </td>
                {hasAnyAction && (
                  <td className="px-4 py-3 text-end">
                    <div className="flex flex-wrap justify-end gap-1.5">
                      {onViewHistory && appt.patientId && (
                        <button
                          type="button"
                          onClick={() => onViewHistory(appt)}
                          className="rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-2.5 py-1.5 text-xs font-medium text-[var(--color-text)] hover:bg-[var(--color-surface-muted)]"
                        >
                          {t("doctor.visitHistory", "سجل الزيارات")}
                        </button>
                      )}

                      {canComplete && (
                        <button
                          type="button"
                          onClick={() => onCompleteVisit(appt)}
                          className="rounded-[var(--radius-md)] bg-[var(--color-primary)] px-2.5 py-1.5 text-xs font-medium text-[var(--color-text-inverse)] hover:bg-[var(--color-primary-hover)]"
                        >
                          {t("doctor.completeVisit", "إتمام الزيارة")}
                        </button>
                      )}

                      {canEditStatus && (
                        <button
                          type="button"
                          onClick={() => onSelectStatus(appt)}
                          className="rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-2.5 py-1.5 text-xs font-medium text-[var(--color-text)] hover:bg-[var(--color-primary-soft)] hover:text-[var(--color-primary)]"
                        >
                          {t("staff.changeStatus")}
                        </button>
                      )}
                    </div>
                  </td>
                )}
              </tr>
            );
          })}
        </tbody>
      </table>
    </div>
  );
}
