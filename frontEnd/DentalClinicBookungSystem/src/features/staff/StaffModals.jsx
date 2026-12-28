import { useEffect, useMemo, useState } from "react";
import { useTranslation } from "react-i18next";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { X } from "lucide-react";
import { publicService, staffAppointmentsService } from "../../services/api";
import {
  APPOINTMENT_STATUS,
  ROLE_TYPE,
  normalizeAppointmentStatus,
} from "../../config/enums";
import {
  formatDisplayDateTime,
  toAmmanLocalIso,
} from "../../services/dateTime";
import { translateApiError } from "../../services/errorTranslator";

const STATUS = {
  Pending: APPOINTMENT_STATUS?.Pending ?? 0,
  Confirmed: APPOINTMENT_STATUS?.Confirmed ?? 1,
  CheckedIn: APPOINTMENT_STATUS?.CheckedIn ?? 2,
  Completed: APPOINTMENT_STATUS?.Completed ?? 3,
  Cancelled: APPOINTMENT_STATUS?.Cancelled ?? 4,
  NoShow: APPOINTMENT_STATUS?.NoShow ?? 5,
  Expired: APPOINTMENT_STATUS?.Expired ?? 6,
};

const TERMINAL_STATUSES = new Set([
  STATUS.Completed,
  STATUS.Cancelled,
  STATUS.NoShow,
  STATUS.Expired,
  "Completed",
  "Cancelled",
  "NoShow",
  "Expired",
]);

function resolveStatus(rawStatus) {
  if (rawStatus === null || rawStatus === undefined || rawStatus === "") {
    return "";
  }

  const normalized = normalizeAppointmentStatus(rawStatus);
  if (
    normalized !== null &&
    normalized !== undefined &&
    normalized !== "" &&
    Object.values(STATUS).includes(normalized)
  ) {
    return normalized;
  }

  const mapByCode = {
    0: STATUS.Pending,
    1: STATUS.Confirmed,
    2: STATUS.CheckedIn,
    3: STATUS.Completed,
    4: STATUS.Cancelled,
    5: STATUS.NoShow,
    6: STATUS.Expired,
  };
  const key = String(rawStatus).trim();
  if (key in mapByCode) return mapByCode[key];

  const lower = key.toLowerCase();
  if (lower === "pending") return STATUS.Pending;
  if (lower === "confirmed") return STATUS.Confirmed;
  if (lower === "checkedin" || lower === "checked_in") return STATUS.CheckedIn;
  if (lower === "completed") return STATUS.Completed;
  if (lower === "cancelled" || lower === "canceled") return STATUS.Cancelled;
  if (lower === "noshow" || lower === "no_show") return STATUS.NoShow;
  if (lower === "expired") return STATUS.Expired;
  return "";
}

function isExplicitDoctor(rawRole) {
  if (rawRole === null || rawRole === undefined) return false;
  if (typeof rawRole === "object") {
    const nested =
      rawRole.role ?? rawRole.roleName ?? rawRole.name ?? rawRole.roleId;
    return isExplicitDoctor(nested);
  }
  const val = String(rawRole).trim().toLowerCase();
  return (
    val === "doctor" ||
    val === "2" ||
    (ROLE_TYPE?.Doctor !== undefined &&
      val === String(ROLE_TYPE.Doctor).toLowerCase())
  );
}

function hasAppointmentPassed(appointment) {
  const rawDate =
    appointment?.startDateTime ||
    appointment?.startTime ||
    appointment?.start ||
    appointment?.appointmentDate ||
    appointment?.date;
  if (!rawDate) return false;
  const parsed = new Date(rawDate);
  if (Number.isNaN(parsed.getTime())) return false;
  return parsed.getTime() <= Date.now();
}

function getAllowedNextStatuses({ status, isDoctor, isPastAppointment }) {
  if (status === null || status === undefined || status === "") return [];
  if (TERMINAL_STATUSES.has(status)) return [];
  if (isDoctor) return [];

  if (status === STATUS.Pending || status === "Pending") {
    return [STATUS.Confirmed, STATUS.Cancelled];
  }

  if (status === STATUS.Confirmed || status === "Confirmed") {
    const list = [STATUS.CheckedIn];
    if (isPastAppointment) list.push(STATUS.NoShow);
    list.push(STATUS.Cancelled);
    return list;
  }

  return [];
}

export function ChangeStatusModal({
  appointment,
  userRole,
  onClose,
  onSubmit,
  isSubmitting = false,
  errorMsg = "",
}) {
  const { t, i18n } = useTranslation();
  const isAr = i18n.language?.startsWith("ar");

  const currentStatus = resolveStatus(appointment?.status);
  const isDoctor = isExplicitDoctor(userRole);
  const isPastAppointment = hasAppointmentPassed(appointment);

  const allowedStatuses = useMemo(
    () =>
      getAllowedNextStatuses({
        status: currentStatus,
        isDoctor,
        isPastAppointment,
      }),
    [currentStatus, isDoctor, isPastAppointment],
  );

  const [nextStatus, setNextStatus] = useState(allowedStatuses[0] ?? "");
  const [note, setNote] = useState("");

  useEffect(() => {
    setNextStatus(allowedStatuses[0] ?? "");
    setNote("");
  }, [appointment?.id, allowedStatuses]);

  if (!appointment) return null;

  const statusLabels = {
    [STATUS.Pending]: t("status.Pending", "قيد الانتظار"),
    [STATUS.Confirmed]: t("status.Confirmed", "مؤكد"),
    [STATUS.CheckedIn]: t("status.CheckedIn", "تم تسجيل الوصول"),
    [STATUS.NoShow]: t("status.NoShow", "لم يحضر"),
    [STATUS.Cancelled]: t("status.Cancelled", "ملغى"),
    Pending: t("status.Pending", "قيد الانتظار"),
    Confirmed: t("status.Confirmed", "مؤكد"),
    CheckedIn: t("status.CheckedIn", "تم تسجيل الوصول"),
    NoShow: t("status.NoShow", "لم يحضر"),
    Cancelled: t("status.Cancelled", "ملغى"),
  };

  const currentStatusLabel =
    statusLabels[currentStatus] ??
    (currentStatus !== ""
      ? String(currentStatus)
      : String(appointment.status ?? ""));

  const showNoShowLockedHint =
    !isDoctor &&
    (currentStatus === STATUS.Confirmed || currentStatus === "Confirmed") &&
    !isPastAppointment;

  const handleSubmit = (e) => {
    e.preventDefault();
    const chosenStatus =
      nextStatus !== "" && nextStatus !== undefined
        ? nextStatus
        : allowedStatuses[0];
    if (
      chosenStatus === "" ||
      chosenStatus === undefined ||
      typeof onSubmit !== "function"
    ) {
      return;
    }
    onSubmit({
      id: appointment.id,
      status: chosenStatus,
      note: note.trim() ? note.trim() : null,
    });
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/45 p-4">
      <div className="w-full max-w-md rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-5 shadow-[var(--shadow-lg)]">
        <div className="mb-3 flex items-center justify-between">
          <h3 className="text-base font-bold text-[var(--color-text)]">
            {t("staff.changeStatus", "تغيير حالة الموعد")}
          </h3>
          <button
            type="button"
            onClick={onClose}
            className="rounded-[var(--radius-md)] px-2 py-1 text-xs text-[var(--color-text-muted)] hover:bg-[var(--color-bg)]"
          >
            {t("doctor.close", "إغلاق")}
          </button>
        </div>

        <div className="mb-4 space-y-1 rounded-[var(--radius-md)] bg-[var(--color-bg)] p-3 text-xs">
          <div className="font-semibold text-[var(--color-text)]">
            {appointment.patientName} — {appointment.serviceName}
          </div>
          <div className="text-[var(--color-text-muted)]">
            {t("staff.currentStatus", "الحالة الحالية")}:{" "}
            <span className="font-semibold text-[var(--color-text)]">
              {currentStatusLabel}
            </span>
          </div>
          {(appointment.startDateTime ||
            appointment.startTime ||
            appointment.start) && (
            <div className="latin-nums text-[var(--color-text-muted)]">
              {formatDisplayDateTime(
                appointment.startDateTime ||
                  appointment.startTime ||
                  appointment.start,
                isAr ? "ar-JO" : "en-US",
              )}
            </div>
          )}
        </div>

        {allowedStatuses.length === 0 ? (
          <div className="space-y-4">
            <div className="rounded-[var(--radius-md)] bg-[var(--color-bg)] p-3 text-xs text-[var(--color-text-muted)]">
              {currentStatus === STATUS.CheckedIn ||
              currentStatus === "CheckedIn"
                ? t(
                    "staff.checkedInUseComplete",
                    "الموعد مسجل وصوله؛ إتمام الزيارة يتم من نافذة إتمام الزيارة.",
                  )
                : t(
                    "staff.noAllowedTransitions",
                    "لا توجد انتقالات حالة متاحة لهذا الموعد وفق صلاحياتك الحالية.",
                  )}
            </div>
            <div className="flex justify-end">
              <button
                type="button"
                onClick={onClose}
                className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-4 py-2 text-xs font-medium"
              >
                {t("doctor.close", "إغلاق")}
              </button>
            </div>
          </div>
        ) : (
          <form onSubmit={handleSubmit} className="space-y-3">
            <div>
              <label className="mb-1 block text-xs font-medium">
                {t("staff.newStatus", "الحالة الجديدة")}
              </label>
              <select
                value={nextStatus}
                onChange={(e) => {
                  const rawVal = e.target.value;
                  const parsedNum = Number(rawVal);
                  setNextStatus(
                    rawVal !== "" && !Number.isNaN(parsedNum)
                      ? parsedNum
                      : rawVal,
                  );
                }}
                className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
              >
                {allowedStatuses.map((st) => (
                  <option key={st} value={st}>
                    {statusLabels[st] ?? st}
                  </option>
                ))}
              </select>
            </div>

            {showNoShowLockedHint && (
              <div className="rounded-[var(--radius-md)] bg-[var(--color-bg)] p-2.5 text-xs text-[var(--color-text-muted)]">
                {t(
                  "staff.noShowAfterTimeOnly",
                  'خيار "لم يحضر" يظهر فقط بعد بدء/مرور وقت الموعد.',
                )}
              </div>
            )}

            <div>
              <label className="mb-1 block text-xs font-medium">
                {t("staff.statusNote", "ملاحظة (اختياري)")}
              </label>
              <textarea
                rows={2}
                value={note}
                onChange={(e) => setNote(e.target.value)}
                className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
              />
            </div>

            {errorMsg && (
              <div className="rounded-[var(--radius-md)] bg-[var(--status-cancelled-bg)] p-2.5 text-xs text-[var(--status-cancelled-fg)]">
                {errorMsg}
              </div>
            )}

            <div className="flex justify-end gap-2 pt-1">
              <button
                type="button"
                onClick={onClose}
                className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-4 py-2 text-xs"
              >
                {t("doctor.close", "إغلاق")}
              </button>
              <button
                type="submit"
                disabled={
                  isSubmitting ||
                  (nextStatus === "" && allowedStatuses[0] === undefined)
                }
                className="rounded-[var(--radius-md)] bg-[var(--color-primary)] px-4 py-2 text-xs font-semibold text-[var(--color-text-inverse)] disabled:opacity-60"
              >
                {isSubmitting ? t("loading.page") : t("admin.save", "حفظ")}
              </button>
            </div>
          </form>
        )}
      </div>
    </div>
  );
}

export function PhoneBookingModal({ defaultDate, onClose }) {
  const { t } = useTranslation();
  const queryClient = useQueryClient();

  const [serviceId, setServiceId] = useState("");
  const [doctorId, setDoctorId] = useState("");
  const [startLocal, setStartLocal] = useState(
    `${defaultDate || "2027-01-03"}T10:00`,
  );
  const [patientName, setPatientName] = useState("");
  const [phone, setPhone] = useState("");
  const [note, setNote] = useState("");
  const [errorMsg, setErrorMsg] = useState("");

  const servicesQuery = useQuery({
    queryKey: ["public", "services"],
    queryFn: publicService.getServices,
  });

  const doctorsQuery = useQuery({
    queryKey: ["public", "doctors", serviceId],
    queryFn: () => publicService.getDoctors(serviceId || undefined),
  });

  const createMutation = useMutation({
    mutationFn: staffAppointmentsService.createPhoneAppointment,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["staff"] });
      onClose();
    },
    onError: (err) => setErrorMsg(translateApiError(err)),
  });

  const handleSubmit = (e) => {
    e.preventDefault();
    setErrorMsg("");

    createMutation.mutate({
      doctorId,
      serviceId,
      startDateTime: toAmmanLocalIso(`${startLocal}:00`.slice(0, 19)),
      patientName: patientName.trim(),
      phone: phone.trim(),
      note: note.trim() ? note.trim() : null,
    });
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/40 p-4">
      <form
        onSubmit={handleSubmit}
        className="w-full max-w-lg space-y-3 rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-5 shadow-[var(--shadow-md)]"
      >
        <div className="flex items-center justify-between">
          <h2 className="text-base font-bold text-[var(--color-text)]">
            {t("staff.createPhoneTitle")}
          </h2>
          <button
            type="button"
            onClick={onClose}
            className="rounded-[var(--radius-sm)] p-1 text-[var(--color-text-muted)] hover:bg-[var(--color-surface-muted)]"
          >
            <X className="h-4 w-4" />
          </button>
        </div>

        <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
          <div>
            <label className="mb-1 block text-xs font-medium">
              {t("staff.service")}
            </label>
            <select
              required
              value={serviceId}
              onChange={(e) => setServiceId(e.target.value)}
              className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
            >
              <option value="">—</option>
              {(servicesQuery.data ?? []).map((s) => (
                <option key={s.id} value={s.id}>
                  {s.name}
                </option>
              ))}
            </select>
          </div>

          <div>
            <label className="mb-1 block text-xs font-medium">
              {t("staff.doctor")}
            </label>
            <select
              required
              value={doctorId}
              onChange={(e) => setDoctorId(e.target.value)}
              className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
            >
              <option value="">—</option>
              {(doctorsQuery.data ?? []).map((d) => (
                <option key={d.id} value={d.id}>
                  {d.name}
                </option>
              ))}
            </select>
          </div>
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("staff.slotDateTime")}
          </label>
          <input
            type="datetime-local"
            required
            dir="ltr"
            value={startLocal}
            onChange={(e) => setStartLocal(e.target.value)}
            className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          />
        </div>

        <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
          <div>
            <label className="mb-1 block text-xs font-medium">
              {t("booking.fullName")}
            </label>
            <input
              type="text"
              required
              value={patientName}
              onChange={(e) => setPatientName(e.target.value)}
              className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
            />
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium">
              {t("booking.phone")}
            </label>
            <input
              type="tel"
              required
              dir="ltr"
              value={phone}
              onChange={(e) => setPhone(e.target.value)}
              className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
            />
          </div>
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("booking.note")}
          </label>
          <textarea
            rows={2}
            value={note}
            onChange={(e) => setNote(e.target.value)}
            className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          />
        </div>

        {errorMsg && (
          <div className="rounded-[var(--radius-md)] bg-[var(--status-cancelled-bg)] p-2.5 text-xs text-[var(--status-cancelled-fg)]">
            {errorMsg}
          </div>
        )}

        <div className="flex justify-end gap-2 pt-1">
          <button
            type="button"
            onClick={onClose}
            className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-2 text-xs font-medium"
          >
            {t("actions.goHome")}
          </button>
          <button
            type="submit"
            disabled={createMutation.isPending}
            className="rounded-[var(--radius-md)] bg-[var(--color-primary)] px-4 py-2 text-xs font-semibold text-[var(--color-text-inverse)] disabled:opacity-60"
          >
            {createMutation.isPending
              ? t("loading.page")
              : t("staff.saveAppointment")}
          </button>
        </div>
      </form>
    </div>
  );
}
