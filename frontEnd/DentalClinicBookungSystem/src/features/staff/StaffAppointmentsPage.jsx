import { useMemo, useState } from "react";
import { useTranslation } from "react-i18next";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { PhoneCall } from "lucide-react";
import { publicService, staffAppointmentsService } from "../../services/api";
import { useAuth } from "../../context/AuthContext";
import { ROLE_TYPE } from "../../config/enums";
import { translateApiError } from "../../services/errorTranslator";
import { AppointmentsTable } from "../../features/staff/AppointmentsTable";
import {
  ChangeStatusModal,
  PhoneBookingModal,
} from "../../features/staff/StaffModals";
import { CompleteVisitModal } from "../../features/doctor/CompleteVisitModal";
import { PatientVisitsDrawer } from "../../features/doctor/PatientVisitsDrawer";

export function StaffAppointmentsPage() {
  const { t } = useTranslation();
  const { roleId } = useAuth();
  const queryClient = useQueryClient();

  const todayStr = useMemo(() => new Date().toISOString().slice(0, 10), []);
  const [date, setDate] = useState(todayStr);
  const [doctorId, setDoctorId] = useState("");
  const [statusModalAppt, setStatusModalAppt] = useState(null);
  const [phoneModalOpen, setPhoneModalOpen] = useState(false);
  const [completeAppt, setCompleteAppt] = useState(null);
  const [historyAppt, setHistoryAppt] = useState(null);
  const [statusError, setStatusError] = useState("");

  const canCreatePhone =
    roleId === ROLE_TYPE.Receptionist || roleId === ROLE_TYPE.Admin;
  const canAccessClinical =
    roleId === ROLE_TYPE.Doctor || roleId === ROLE_TYPE.Admin;

  const doctorsQuery = useQuery({
    queryKey: ["public", "doctors", "all"],
    queryFn: () => publicService.getDoctors(),
    enabled: roleId !== ROLE_TYPE.Doctor,
  });

  const appointmentsQuery = useQuery({
    queryKey: ["staff", "appointments", date, doctorId],
    queryFn: () =>
      staffAppointmentsService.getAppointments({
        date,
        doctorId: doctorId || undefined,
      }),
  });

  const statusMutation = useMutation({
    mutationFn: ({ id, status, note }) =>
      staffAppointmentsService.changeStatus(id, { status, note }),
    onSuccess: () => {
      setStatusError("");
      setStatusModalAppt(null);
      queryClient.invalidateQueries({ queryKey: ["staff", "appointments"] });
    },
    onError: (err) => setStatusError(translateApiError(err)),
  });

  const handleStatusSubmit = (payload) => {
    setStatusError("");
    statusMutation.mutate(payload);
  };

  return (
    <div className="space-y-5">
      <div className="flex flex-wrap items-center justify-between gap-3 rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-[var(--shadow-sm)]">
        <div>
          <h1 className="text-lg font-bold text-[var(--color-text)]">
            {roleId === ROLE_TYPE.Doctor
              ? t("nav.myAppointments")
              : t("nav.appointments")}
          </h1>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          <input
            type="date"
            dir="ltr"
            value={date}
            onChange={(e) => setDate(e.target.value)}
            className="latin-nums rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-1.5 text-xs"
          />

          {roleId !== ROLE_TYPE.Doctor && (
            <select
              value={doctorId}
              onChange={(e) => setDoctorId(e.target.value)}
              className="rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-1.5 text-xs"
            >
              <option value="">{t("staff.allDoctors")}</option>
              {(doctorsQuery.data ?? []).map((d) => (
                <option key={d.id} value={d.id}>
                  {d.name}
                </option>
              ))}
            </select>
          )}

          {canCreatePhone && (
            <button
              type="button"
              onClick={() => setPhoneModalOpen(true)}
              className="inline-flex items-center gap-1.5 rounded-[var(--radius-md)] bg-[var(--color-primary)] px-3 py-1.5 text-xs font-semibold text-[var(--color-text-inverse)] hover:bg-[var(--color-primary-hover)]"
            >
              <PhoneCall className="h-3.5 w-3.5" />
              {t("staff.phoneBooking")}
            </button>
          )}
        </div>
      </div>

      {appointmentsQuery.isError && (
        <div className="rounded-[var(--radius-md)] bg-[var(--status-cancelled-bg)] p-3 text-xs text-[var(--status-cancelled-fg)]">
          {translateApiError(appointmentsQuery.error)}
        </div>
      )}

      <AppointmentsTable
        items={appointmentsQuery.data ?? []}
        isLoading={appointmentsQuery.isLoading}
        emptyText={t("staff.noResults")}
        onSelectStatus={(appt) => {
          setStatusError("");
          setStatusModalAppt(appt);
        }}
        onCompleteVisit={canAccessClinical ? setCompleteAppt : undefined}
        onViewHistory={canAccessClinical ? setHistoryAppt : undefined}
      />

      {statusModalAppt && (
        <ChangeStatusModal
          appointment={statusModalAppt}
          userRole={roleId}
          onClose={() => {
            setStatusError("");
            setStatusModalAppt(null);
          }}
          onSubmit={handleStatusSubmit}
          isSubmitting={statusMutation.isPending}
          errorMsg={statusError}
        />
      )}

      {phoneModalOpen && (
        <PhoneBookingModal
          defaultDate={date}
          onClose={() => setPhoneModalOpen(false)}
        />
      )}

      {completeAppt && (
        <CompleteVisitModal
          appointment={completeAppt}
          onClose={() => setCompleteAppt(null)}
        />
      )}

      {historyAppt && (
        <PatientVisitsDrawer
          patientId={historyAppt.patientId}
          patientName={historyAppt.patientName}
          onClose={() => setHistoryAppt(null)}
        />
      )}
    </div>
  );
}
