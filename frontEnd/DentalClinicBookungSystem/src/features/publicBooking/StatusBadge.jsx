import { useTranslation } from "react-i18next";
import {
  APPOINTMENT_STATUS,
  APPOINTMENT_STATUS_KEY,
  normalizeAppointmentStatus,
} from "../../config/enums";

const STATUS_STYLES = {
  [APPOINTMENT_STATUS.Pending]:
    "bg-[var(--status-pending-bg)] text-[var(--status-pending-fg)]",
  [APPOINTMENT_STATUS.Confirmed]:
    "bg-[var(--status-confirmed-bg)] text-[var(--status-confirmed-fg)]",
  [APPOINTMENT_STATUS.CheckedIn]:
    "bg-[var(--status-checkedin-bg)] text-[var(--status-checkedin-fg)]",
  [APPOINTMENT_STATUS.Completed]:
    "bg-[var(--status-completed-bg)] text-[var(--status-completed-fg)]",
  [APPOINTMENT_STATUS.Cancelled]:
    "bg-[var(--status-cancelled-bg)] text-[var(--status-cancelled-fg)]",
  [APPOINTMENT_STATUS.NoShow]:
    "bg-[var(--status-noshow-bg)] text-[var(--status-noshow-fg)]",
  [APPOINTMENT_STATUS.Expired]:
    "bg-[var(--status-expired-bg)] text-[var(--status-expired-fg)]",
};

export function StatusBadge({ status, needsReschedule = false }) {
  const { t } = useTranslation();
  const normalizedStatus = normalizeAppointmentStatus(status);
  const key = APPOINTMENT_STATUS_KEY[normalizedStatus] ?? "pending";
  const style =
    STATUS_STYLES[normalizedStatus] ??
    STATUS_STYLES[APPOINTMENT_STATUS.Pending];

  return (
    <span className="inline-flex flex-wrap items-center gap-1.5">
      <span
        className={`inline-flex items-center rounded-[var(--radius-full)] px-2.5 py-0.5 text-xs font-medium ${style}`}
      >
        {t(`status.${key}`)}
      </span>
      {needsReschedule && (
        <span className="inline-flex items-center rounded-[var(--radius-full)] bg-[var(--status-reschedule-bg)] px-2.5 py-0.5 text-xs font-medium text-[var(--status-reschedule-fg)]">
          {t("status.needsReschedule")}
        </span>
      )}
    </span>
  );
}
