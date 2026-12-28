// src/features/staff/StaffSearchPage.jsx
import { useState } from "react";
import { useTranslation } from "react-i18next";
import { useQuery } from "@tanstack/react-query";
import { Search } from "lucide-react";
import { staffAppointmentsService } from "../../services/api";
import { AppointmentsTable } from "./AppointmentsTable";
import { ChangeStatusModal } from "./StaffModals";

export function StaffSearchPage() {
  const { t } = useTranslation();
  const [q, setQ] = useState("");
  const [statusModalAppt, setStatusModalAppt] = useState(null);

  const trimmed = q.trim();
  const searchQuery = useQuery({
    queryKey: ["staff", "search", trimmed],
    queryFn: () => staffAppointmentsService.searchAppointments(trimmed),
    enabled: trimmed.length >= 2,
  });

  return (
    <div className="space-y-5">
      <div className="rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-[var(--shadow-sm)]">
        <h1 className="mb-3 text-lg font-bold text-[var(--color-text)]">
          {t("nav.search")}
        </h1>
        <div className="relative max-w-lg">
          <Search className="pointer-events-none absolute top-1/2 start-3 h-4 w-4 -translate-y-1/2 text-[var(--color-text-muted)]" />
          <input
            type="search"
            value={q}
            onChange={(e) => setQ(e.target.value)}
            placeholder={t("staff.searchPlaceholder")}
            className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] py-2 ps-9 pe-3 text-sm"
          />
        </div>
      </div>

      {trimmed.length < 2 ? (
        <div className="rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-6 text-center text-sm text-[var(--color-text-muted)]">
          {t("staff.searchHint")}
        </div>
      ) : (
        <AppointmentsTable
          items={searchQuery.data ?? []}
          isLoading={searchQuery.isLoading}
          emptyText={t("staff.noResults")}
          onSelectStatus={setStatusModalAppt}
        />
      )}

      {statusModalAppt && (
        <ChangeStatusModal
          appointment={statusModalAppt}
          onClose={() => setStatusModalAppt(null)}
        />
      )}
    </div>
  );
}
