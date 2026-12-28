import { useState } from "react";
import { useTranslation } from "react-i18next";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { CheckCircle2, X } from "lucide-react";
import { staffAppointmentsService } from "../../services/api";
import { APPOINTMENT_STATUS } from "../../config/enums";
import { translateApiError } from "../../services/errorTranslator";

export function CompleteVisitModal({ appointment, onClose }) {
  const { t } = useTranslation();
  const queryClient = useQueryClient();

  const [clinicalNotes, setClinicalNotes] = useState(
    appointment.clinicalNotes || "",
  );
  const [errorMsg, setErrorMsg] = useState("");

  const completeMutation = useMutation({
    mutationFn: () =>
      staffAppointmentsService.changeStatus(appointment.id, {
        status: APPOINTMENT_STATUS.Completed,
        clinicalNotes: clinicalNotes.trim() ? clinicalNotes.trim() : null,
      }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["staff"] });
      onClose();
    },
    onError: (err) => setErrorMsg(translateApiError(err)),
  });

  const handleSubmit = (e) => {
    e.preventDefault();
    setErrorMsg("");
    completeMutation.mutate();
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/40 p-4">
      <form
        onSubmit={handleSubmit}
        className="w-full max-w-lg space-y-4 rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-5 shadow-[var(--shadow-md)]"
      >
        <div className="flex items-center justify-between">
          <div className="flex items-center gap-2">
            <CheckCircle2 className="h-5 w-5 text-[var(--color-primary)]" />
            <h2 className="text-base font-bold text-[var(--color-text)]">
              {t("doctor.completeVisit", "إتمام الزيارة")} —{" "}
              {appointment.patientName}
            </h2>
          </div>
          <button
            type="button"
            onClick={onClose}
            className="rounded-[var(--radius-sm)] p-1 text-[var(--color-text-muted)] hover:bg-[var(--color-surface-muted)]"
          >
            <X className="h-4 w-4" />
          </button>
        </div>

        <div className="rounded-[var(--radius-md)] bg-[var(--color-surface-muted)] p-3 text-xs text-[var(--color-text-muted)]">
          <strong className="text-[var(--color-text)]">
            {appointment.serviceName}
          </strong>
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium text-[var(--color-text)]">
            {t("doctor.clinicalNotes", "الملاحظات الطبية")}
          </label>
          <textarea
            rows={5}
            value={clinicalNotes}
            onChange={(e) => setClinicalNotes(e.target.value)}
            placeholder={t(
              "doctor.clinicalNotesPlaceholder",
              "اكتب التشخيص، الإجراء، أو توصيات المتابعة...",
            )}
            className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm text-[var(--color-text)] outline-none focus:border-[var(--color-primary)]"
          />
        </div>

        {errorMsg && (
          <div className="rounded-[var(--radius-md)] bg-[var(--status-cancelled-bg)] p-2.5 text-xs text-[var(--status-cancelled-fg)]">
            {errorMsg}
          </div>
        )}

        <div className="flex justify-end gap-2">
          <button
            type="button"
            onClick={onClose}
            className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-2 text-xs font-medium"
          >
            {t("doctor.close", "إغلاق")}
          </button>
          <button
            type="submit"
            disabled={completeMutation.isPending}
            className="rounded-[var(--radius-md)] bg-[var(--color-primary)] px-4 py-2 text-xs font-semibold text-[var(--color-text-inverse)] hover:bg-[var(--color-primary-hover)] disabled:opacity-60"
          >
            {completeMutation.isPending
              ? t("loading.page")
              : t("doctor.saveAndComplete", "حفظ وإتمام الزيارة")}
          </button>
        </div>
      </form>
    </div>
  );
}
