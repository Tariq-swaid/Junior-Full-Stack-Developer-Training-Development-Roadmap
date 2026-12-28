import { useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { adminSettingsService } from "../../services/api";
import { translateApiError } from "../../services/errorTranslator";
import { CardSkeleton } from "../../components/loaders/Skeleton";

const DEFAULT_FORM = {
  confirmationTimeoutMinutes: 120,
  cancellationCutoffHours: 2,
  minBookingLeadMinutes: 60,
  maxActiveAppointmentsPerPhone: 2,
  slotStepMinutes: 15,
  bookingHorizonDays: 60,
  clinicWhatsappNumber: "",
  currency: "JOD",
};

export function SettingsTab() {
  const { t } = useTranslation();
  const queryClient = useQueryClient();

  const [form, setForm] = useState(DEFAULT_FORM);
  const [feedback, setFeedback] = useState("");
  const [errorMsg, setErrorMsg] = useState("");

  const settingsQuery = useQuery({
    queryKey: ["admin", "settings"],
    queryFn: adminSettingsService.getSettings,
  });

  useEffect(() => {
    if (settingsQuery.data) {
      setForm({
        confirmationTimeoutMinutes:
          settingsQuery.data.confirmationTimeoutMinutes ?? 120,
        cancellationCutoffHours:
          settingsQuery.data.cancellationCutoffHours ?? 2,
        minBookingLeadMinutes: settingsQuery.data.minBookingLeadMinutes ?? 60,
        maxActiveAppointmentsPerPhone:
          settingsQuery.data.maxActiveAppointmentsPerPhone ?? 2,
        slotStepMinutes:
          settingsQuery.data.slotStepMinutes ??
          settingsQuery.data.slotIntervalMinutes ??
          15,
        bookingHorizonDays: settingsQuery.data.bookingHorizonDays ?? 60,
        clinicWhatsappNumber: settingsQuery.data.clinicWhatsappNumber ?? "",
        currency: settingsQuery.data.currency ?? "JOD",
      });
    }
  }, [settingsQuery.data]);

  const saveMutation = useMutation({
    mutationFn: () =>
      adminSettingsService.updateSettings({
        confirmationTimeoutMinutes: Number(form.confirmationTimeoutMinutes),
        cancellationCutoffHours: Number(form.cancellationCutoffHours),
        minBookingLeadMinutes: Number(form.minBookingLeadMinutes),
        maxActiveAppointmentsPerPhone: Number(
          form.maxActiveAppointmentsPerPhone,
        ),
        slotStepMinutes: Number(form.slotStepMinutes),
        bookingHorizonDays: Number(form.bookingHorizonDays),
        clinicWhatsappNumber: form.clinicWhatsappNumber.trim(),
        currency: form.currency.trim().toUpperCase(),
      }),
    onSuccess: () => {
      setErrorMsg("");
      setFeedback(t("admin.savedSuccess"));
      queryClient.invalidateQueries({ queryKey: ["admin", "settings"] });
    },
    onError: (err) => {
      setFeedback("");
      setErrorMsg(translateApiError(err));
    },
  });

  if (settingsQuery.isLoading) {
    return <CardSkeleton rows={5} />;
  }

  const updateField = (key, value) => {
    setFeedback("");
    setForm((prev) => ({ ...prev, [key]: value }));
  };

  return (
    <form
      onSubmit={(e) => {
        e.preventDefault();
        saveMutation.mutate();
      }}
      className="max-w-3xl space-y-4 rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-5 shadow-[var(--shadow-sm)]"
    >
      <h2 className="text-base font-bold text-[var(--color-text)]">
        {t("admin.tabs.settings")}
      </h2>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("admin.whatsappNumber")}
          </label>
          <input
            type="text"
            required
            dir="ltr"
            value={form.clinicWhatsappNumber}
            onChange={(e) =>
              updateField("clinicWhatsappNumber", e.target.value)
            }
            placeholder="962790000000"
            className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">Currency</label>
          <input
            type="text"
            required
            dir="ltr"
            maxLength={5}
            value={form.currency}
            onChange={(e) => updateField("currency", e.target.value)}
            placeholder="JOD"
            className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm uppercase"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("admin.pendingExpiryMinutes")}
          </label>
          <input
            type="number"
            min={1}
            required
            dir="ltr"
            value={form.confirmationTimeoutMinutes}
            onChange={(e) =>
              updateField("confirmationTimeoutMinutes", e.target.value)
            }
            className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            Cancellation Cutoff (Hours)
          </label>
          <input
            type="number"
            min={0}
            required
            dir="ltr"
            value={form.cancellationCutoffHours}
            onChange={(e) =>
              updateField("cancellationCutoffHours", e.target.value)
            }
            className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            Min Booking Lead (Minutes)
          </label>
          <input
            type="number"
            min={0}
            required
            dir="ltr"
            value={form.minBookingLeadMinutes}
            onChange={(e) =>
              updateField("minBookingLeadMinutes", e.target.value)
            }
            className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            Max Active Appointments / Phone
          </label>
          <input
            type="number"
            min={1}
            required
            dir="ltr"
            value={form.maxActiveAppointmentsPerPhone}
            onChange={(e) =>
              updateField("maxActiveAppointmentsPerPhone", e.target.value)
            }
            className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("admin.slotInterval")}
          </label>
          <input
            type="number"
            min={5}
            required
            dir="ltr"
            value={form.slotStepMinutes}
            onChange={(e) => updateField("slotStepMinutes", e.target.value)}
            className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            Booking Horizon (Days)
          </label>
          <input
            type="number"
            min={1}
            required
            dir="ltr"
            value={form.bookingHorizonDays}
            onChange={(e) => updateField("bookingHorizonDays", e.target.value)}
            className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          />
        </div>
      </div>

      {feedback && (
        <div className="rounded-[var(--radius-md)] bg-[var(--status-confirmed-bg)] p-2.5 text-xs text-[var(--status-confirmed-fg)]">
          {feedback}
        </div>
      )}
      {errorMsg && (
        <div className="rounded-[var(--radius-md)] bg-[var(--status-cancelled-bg)] p-2.5 text-xs text-[var(--status-cancelled-fg)]">
          {errorMsg}
        </div>
      )}

      <button
        type="submit"
        disabled={saveMutation.isPending}
        className="rounded-[var(--radius-md)] bg-[var(--color-primary)] px-5 py-2 text-xs font-semibold text-[var(--color-text-inverse)] disabled:opacity-60"
      >
        {saveMutation.isPending ? t("loading.page") : t("admin.save")}
      </button>
    </form>
  );
}
