// src/features/staff/NeedsReschedulePage.jsx
import { useState } from "react";
import { useTranslation } from "react-i18next";
import { useQuery } from "@tanstack/react-query";
import { staffAppointmentsService } from "../../services/api";
import { AppointmentsTable } from "./AppointmentsTable";
import { ChangeStatusModal } from "./StaffModals";

export function NeedsReschedulePage() {
  const { t } = useTranslation();
  const [statusModalAppt, setStatusModalAppt] = useState(null);

  const query = useQuery({
    queryKey: ["staff", "needs-reschedule"],
    queryFn: staffAppointmentsService.getNeedsReschedule,
  });

  return (
    <div className="space-y-5">
      <div className="rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-[var(--shadow-sm)]">
        <h1 className="text-lg font-bold text-[var(--color-text)]">
          {t("nav.needsReschedule")}
        </h1>
      </div>

      <AppointmentsTable
        items={query.data ?? []}
        isLoading={query.isLoading}
        emptyText={t("staff.needsRescheduleEmpty")}
        onSelectStatus={setStatusModalAppt}
      />

      {statusModalAppt && (
        <ChangeStatusModal
          appointment={statusModalAppt}
          onClose={() => setStatusModalAppt(null)}
        />
      )}
    </div>
  );
}
