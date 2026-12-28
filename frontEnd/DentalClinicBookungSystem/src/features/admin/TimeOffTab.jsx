import { useState } from "react";
import { useTranslation } from "react-i18next";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { Trash2 } from "lucide-react";
import { adminCatalogService, adminTimeOffService } from "../../services/api";
import { toAmmanLocalIso } from "../../services/dateTime";
import { translateApiError } from "../../services/errorTranslator";
import { CardSkeleton } from "../../components/loaders/Skeleton";

function toDatetimeLocalValue(date) {
  const pad = (n) => String(n).padStart(2, "0");
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`;
}

function normalizeLocalInput(value) {
  if (!value) return "";
  return value.length === 16 ? `${value}:00` : value.slice(0, 19);
}

export function TimeOffTab() {
  const { t } = useTranslation();
  const queryClient = useQueryClient();

  const defaultStart = new Date(Date.now() + 24 * 60 * 60 * 1000);
  defaultStart.setHours(9, 0, 0, 0);
  const defaultEnd = new Date(defaultStart.getTime() + 8 * 60 * 60 * 1000);

  const [includePast, setIncludePast] = useState(false);
  const [doctorId, setDoctorId] = useState("");
  const [startLocal, setStartLocal] = useState(
    toDatetimeLocalValue(defaultStart),
  );
  const [endLocal, setEndLocal] = useState(toDatetimeLocalValue(defaultEnd));
  const [reason, setReason] = useState("");
  const [errorMsg, setErrorMsg] = useState("");

  const doctorsQuery = useQuery({
    queryKey: ["admin", "doctors"],
    queryFn: adminCatalogService.getDoctors,
  });

  const timeOffQuery = useQuery({
    queryKey: ["admin", "time-off", includePast],
    queryFn: () => adminTimeOffService.getTimeOff(includePast),
  });

  const createMutation = useMutation({
    mutationFn: adminTimeOffService.createTimeOff,
    onSuccess: () => {
      setErrorMsg("");
      setReason("");
      queryClient.invalidateQueries({ queryKey: ["admin", "time-off"] });
    },
    onError: (err) => setErrorMsg(translateApiError(err)),
  });

  const deleteMutation = useMutation({
    mutationFn: adminTimeOffService.deleteTimeOff,
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: ["admin", "time-off"] }),
    onError: (err) => setErrorMsg(translateApiError(err)),
  });

  const handleStartChange = (value) => {
    setStartLocal(value);
    if (value && endLocal && new Date(endLocal) <= new Date(value)) {
      const nextEnd = new Date(new Date(value).getTime() + 8 * 60 * 60 * 1000);
      setEndLocal(toDatetimeLocalValue(nextEnd));
    }
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    setErrorMsg("");

    const startDate = new Date(startLocal);
    const endDate = new Date(endLocal);

    if (
      Number.isNaN(startDate.getTime()) ||
      Number.isNaN(endDate.getTime()) ||
      endDate <= startDate
    ) {
      setErrorMsg(
        t(
          "admin.timeOffInvalidRange",
          "وقت النهاية يجب أن يكون بعد وقت البداية.",
        ),
      );
      return;
    }

    createMutation.mutate({
      doctorId: doctorId || null,
      startDateTime: toAmmanLocalIso(normalizeLocalInput(startLocal)),
      endDateTime: toAmmanLocalIso(normalizeLocalInput(endLocal)),
      reason: reason.trim() ? reason.trim() : null,
    });
  };

  return (
    <div className="grid grid-cols-1 gap-5 lg:grid-cols-12">
      <form
        onSubmit={handleSubmit}
        className="h-fit space-y-3 rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-[var(--shadow-sm)] lg:col-span-4"
      >
        <h2 className="text-sm font-bold text-[var(--color-text)]">
          {t("admin.timeOffTitle")}
        </h2>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("staff.doctor")}
          </label>
          <select
            value={doctorId}
            onChange={(e) => setDoctorId(e.target.value)}
            className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          >
            <option value="">{t("admin.scopeClinic")}</option>
            {(doctorsQuery.data ?? []).map((doc) => (
              <option key={doc.id} value={doc.id}>
                {doc.fullName}
              </option>
            ))}
          </select>
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("admin.startTime")}
          </label>
          <input
            type="datetime-local"
            required
            dir="ltr"
            value={startLocal}
            onChange={(e) => handleStartChange(e.target.value)}
            className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("admin.endTime")}
          </label>
          <input
            type="datetime-local"
            required
            dir="ltr"
            min={startLocal}
            value={endLocal}
            onChange={(e) => setEndLocal(e.target.value)}
            className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("admin.reason")}
          </label>
          <input
            type="text"
            value={reason}
            onChange={(e) => setReason(e.target.value)}
            className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-2 text-sm"
          />
        </div>

        {errorMsg && (
          <div className="rounded-[var(--radius-md)] bg-[var(--status-cancelled-bg)] p-2.5 text-xs text-[var(--status-cancelled-fg)]">
            {errorMsg}
          </div>
        )}

        <button
          type="submit"
          disabled={createMutation.isPending}
          className="w-full rounded-[var(--radius-md)] bg-[var(--color-primary)] px-3 py-2 text-xs font-semibold text-[var(--color-text-inverse)] disabled:opacity-60"
        >
          {createMutation.isPending ? t("loading.page") : t("admin.create")}
        </button>
      </form>

      <div className="space-y-3 lg:col-span-8">
        <div className="flex items-center justify-between rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] px-4 py-3">
          <label className="flex items-center gap-2 text-xs font-medium">
            <input
              type="checkbox"
              checked={includePast}
              onChange={(e) => setIncludePast(e.target.checked)}
            />
            <span>{t("admin.includePast")}</span>
          </label>
        </div>

        {timeOffQuery.isLoading ? (
          <CardSkeleton rows={4} />
        ) : (
          <div className="space-y-2">
            {(timeOffQuery.data ?? []).map((item) => (
              <div
                key={item.id}
                className="flex flex-wrap items-center justify-between gap-3 rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4"
              >
                <div className="text-xs">
                  <div className="font-bold text-[var(--color-text)]">
                    {item.doctorName || t("admin.scopeClinic")}
                  </div>
                  <div className="latin-nums mt-0.5 text-[var(--color-text-muted)]">
                    {item.start} → {item.end}
                  </div>
                  {item.reason && (
                    <div className="mt-1 text-[var(--color-text)]">
                      {item.reason}
                    </div>
                  )}
                </div>
                <button
                  type="button"
                  onClick={() => deleteMutation.mutate(item.id)}
                  className="rounded-[var(--radius-md)] border border-[var(--color-border)] p-2 text-[var(--status-cancelled-fg)] hover:bg-[var(--status-cancelled-bg)]"
                >
                  <Trash2 className="h-4 w-4" />
                </button>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
