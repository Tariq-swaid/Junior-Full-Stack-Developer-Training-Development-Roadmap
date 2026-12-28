import { useEffect, useState } from "react";
import { useTranslation } from "react-i18next";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { adminCatalogService } from "../../services/api";
import { translateApiError } from "../../services/errorTranslator";
import { CardSkeleton } from "../../components/loaders/Skeleton";

const DAYS = [
  { dayOfWeek: 0, ar: "الأحد", en: "Sunday" },
  { dayOfWeek: 1, ar: "الإثنين", en: "Monday" },
  { dayOfWeek: 2, ar: "الثلاثاء", en: "Tuesday" },
  { dayOfWeek: 3, ar: "الأربعاء", en: "Wednesday" },
  { dayOfWeek: 4, ar: "الخميس", en: "Thursday" },
  { dayOfWeek: 5, ar: "الجمعة", en: "Friday" },
  { dayOfWeek: 6, ar: "السبت", en: "Saturday" },
];

function toMinutes(timeStr) {
  if (!timeStr) return -1;
  const [h, m] = timeStr.slice(0, 5).split(":").map(Number);
  if (Number.isNaN(h) || Number.isNaN(m)) return -1;
  return h * 60 + m;
}

function toTimeOnly(value, fallback = null) {
  if (!value) return fallback;
  const trimmed = String(value).slice(0, 8);
  if (/^\d{2}:\d{2}:\d{2}$/.test(trimmed)) return trimmed;
  if (/^\d{2}:\d{2}$/.test(trimmed)) return `${trimmed}:00`;
  return fallback;
}

export function ScheduleTab() {
  const { t, i18n } = useTranslation();
  const queryClient = useQueryClient();
  const isAr = i18n.language?.startsWith("ar");

  const [doctorId, setDoctorId] = useState("");
  const [days, setDays] = useState(() =>
    DAYS.map((d) => ({
      dayOfWeek: d.dayOfWeek,
      isWorkingDay: d.dayOfWeek !== 5,
      start: d.dayOfWeek !== 5 ? "09:00" : "",
      end: d.dayOfWeek !== 5 ? "17:00" : "",
      breakStart: "",
      breakEnd: "",
    })),
  );
  const [feedback, setFeedback] = useState("");
  const [errorMsg, setErrorMsg] = useState("");

  const doctorsQuery = useQuery({
    queryKey: ["admin", "doctors"],
    queryFn: adminCatalogService.getDoctors,
  });

  useEffect(() => {
    if (!doctorId && doctorsQuery.data?.length) {
      setDoctorId(doctorsQuery.data[0].id);
    }
  }, [doctorsQuery.data, doctorId]);

  const scheduleQuery = useQuery({
    queryKey: ["admin", "schedule", doctorId],
    queryFn: () => adminCatalogService.getDoctorSchedule(doctorId),
    enabled: Boolean(doctorId),
  });

  useEffect(() => {
    if (Array.isArray(scheduleQuery.data) && scheduleQuery.data.length) {
      const map = new Map(
        scheduleQuery.data.map((item) => [Number(item.dayOfWeek), item]),
      );
      setDays(
        DAYS.map((d) => {
          const found = map.get(d.dayOfWeek);
          const rawStart = found?.start ?? found?.startTime ?? "";
          const rawEnd = found?.end ?? found?.endTime ?? "";
          const hasTimes = Boolean(rawStart && rawEnd);
          return {
            dayOfWeek: d.dayOfWeek,
            isWorkingDay:
              typeof found?.isWorkingDay === "boolean"
                ? found.isWorkingDay
                : hasTimes,
            start: rawStart ? String(rawStart).slice(0, 5) : "",
            end: rawEnd ? String(rawEnd).slice(0, 5) : "",
            breakStart: found?.breakStart
              ? String(found.breakStart).slice(0, 5)
              : "",
            breakEnd: found?.breakEnd ? String(found.breakEnd).slice(0, 5) : "",
          };
        }),
      );
    }
  }, [scheduleQuery.data]);

  const saveMutation = useMutation({
    mutationFn: (payload) =>
      adminCatalogService.saveDoctorSchedule(doctorId, payload),
    onSuccess: () => {
      setErrorMsg("");
      setFeedback(t("admin.savedSuccess"));
      queryClient.invalidateQueries({
        queryKey: ["admin", "schedule", doctorId],
      });
    },
    onError: (err) => {
      setFeedback("");
      setErrorMsg(translateApiError(err));
    },
  });

  const updateDay = (dayOfWeek, patch) => {
    setFeedback("");
    setErrorMsg("");
    setDays((prev) =>
      prev.map((row) => {
        if (row.dayOfWeek !== dayOfWeek) return row;
        const next = { ...row, ...patch };
        if (patch.isWorkingDay === true && (!next.start || !next.end)) {
          next.start = next.start || "09:00";
          next.end = next.end || "17:00";
        }
        if (patch.isWorkingDay === false) {
          next.start = "";
          next.end = "";
          next.breakStart = "";
          next.breakEnd = "";
        }
        return next;
      }),
    );
  };
  function toStrictTimeString(value) {
    if (!value) return null;
    const match = String(value)
      .trim()
      .match(/^(\d{2}:\d{2})(?::(\d{2}))?$/);
    if (!match) return null;
    return match[2] ? `${match[1]}:${match[2]}` : `${match[1]}:00`;
  }

  const handleSave = () => {
    for (const row of days) {
      if (!row.isWorkingDay) continue;

      if (toMinutes(row.end) <= toMinutes(row.start)) {
        const label = DAYS.find((d) => d.dayOfWeek === row.dayOfWeek);
        setFeedback("");
        setErrorMsg(
          `وقت النهاية يجب أن يكون بعد وقت البداية ليوم ${isAr ? label?.ar : label?.en}.`,
        );
        return;
      }

      if (
        (row.breakStart && !row.breakEnd) ||
        (!row.breakStart && row.breakEnd)
      ) {
        setFeedback("");
        setErrorMsg("يجب تحديد بداية ونهاية الاستراحة معاً.");
        return;
      }

      if (
        row.breakStart &&
        row.breakEnd &&
        toMinutes(row.breakEnd) <= toMinutes(row.breakStart)
      ) {
        setFeedback("");
        setErrorMsg("نهاية الاستراحة يجب أن تكون بعد بدايتها.");
        return;
      }
    }

    const payload = days
      .filter((row) => row.isWorkingDay)
      .map((row) => {
        const start = toStrictTimeString(row.start) ?? "09:00:00";
        const end = toStrictTimeString(row.end) ?? "17:00:00";
        const breakStart = toStrictTimeString(row.breakStart);
        const breakEnd = toStrictTimeString(row.breakEnd);

        const item = {
          dayOfWeek: row.dayOfWeek,
          start,
          end,
        };

        if (breakStart && breakEnd) {
          item.breakStart = breakStart;
          item.breakEnd = breakEnd;
        }

        return item;
      });

    saveMutation.mutate(payload);

    saveMutation.mutate(payload);
  };

  return (
    <div className="space-y-4 rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-5 shadow-[var(--shadow-sm)]">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h2 className="text-base font-bold text-[var(--color-text)]">
          {t("admin.doctorSchedule")}
        </h2>
        <select
          value={doctorId}
          onChange={(e) => setDoctorId(e.target.value)}
          className="rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-1.5 text-sm"
        >
          {(doctorsQuery.data ?? []).map((doc) => (
            <option key={doc.id} value={doc.id}>
              {doc.fullName || doc.name}
            </option>
          ))}
        </select>
      </div>

      {scheduleQuery.isLoading ? (
        <CardSkeleton rows={5} />
      ) : (
        <div className="space-y-2">
          {days.map((row) => {
            const labelObj = DAYS.find((d) => d.dayOfWeek === row.dayOfWeek);
            return (
              <div
                key={row.dayOfWeek}
                className="grid grid-cols-1 items-center gap-3 rounded-[var(--radius-md)] border border-[var(--color-border)] p-3 sm:grid-cols-6"
              >
                <label className="flex items-center gap-2 text-sm font-medium">
                  <input
                    type="checkbox"
                    checked={row.isWorkingDay}
                    onChange={(e) =>
                      updateDay(row.dayOfWeek, {
                        isWorkingDay: e.target.checked,
                      })
                    }
                  />
                  <span>{isAr ? labelObj?.ar : labelObj?.en}</span>
                </label>

                <input
                  type="time"
                  dir="ltr"
                  disabled={!row.isWorkingDay}
                  value={row.start}
                  onChange={(e) =>
                    updateDay(row.dayOfWeek, { start: e.target.value })
                  }
                  className="latin-nums rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-1.5 text-xs disabled:opacity-50"
                />

                <input
                  type="time"
                  dir="ltr"
                  disabled={!row.isWorkingDay}
                  value={row.end}
                  onChange={(e) =>
                    updateDay(row.dayOfWeek, { end: e.target.value })
                  }
                  className="latin-nums rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-1.5 text-xs disabled:opacity-50"
                />

                <input
                  type="time"
                  dir="ltr"
                  disabled={!row.isWorkingDay}
                  value={row.breakStart}
                  onChange={(e) =>
                    updateDay(row.dayOfWeek, { breakStart: e.target.value })
                  }
                  placeholder="Break start"
                  className="latin-nums rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-1.5 text-xs disabled:opacity-50"
                />

                <input
                  type="time"
                  dir="ltr"
                  disabled={!row.isWorkingDay}
                  value={row.breakEnd}
                  onChange={(e) =>
                    updateDay(row.dayOfWeek, { breakEnd: e.target.value })
                  }
                  placeholder="Break end"
                  className="latin-nums rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-1.5 text-xs disabled:opacity-50"
                />

                <span className="text-xs text-[var(--color-text-muted)]">
                  {row.isWorkingDay
                    ? t("admin.workingDay")
                    : t("admin.inactive")}
                </span>
              </div>
            );
          })}
        </div>
      )}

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
        type="button"
        disabled={saveMutation.isPending || !doctorId}
        onClick={handleSave}
        className="rounded-[var(--radius-md)] bg-[var(--color-primary)] px-5 py-2 text-xs font-semibold text-[var(--color-text-inverse)] disabled:opacity-60"
      >
        {saveMutation.isPending ? t("loading.page") : t("admin.save")}
      </button>
    </div>
  );
}
