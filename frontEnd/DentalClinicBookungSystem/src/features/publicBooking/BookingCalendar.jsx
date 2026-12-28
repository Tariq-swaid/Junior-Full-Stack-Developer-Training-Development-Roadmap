import { ChevronLeft, ChevronRight } from "lucide-react";
import { useLanguage } from "../../context/LanguageContext";
import { DAY_STATUS, normalizeDayStatus } from "../../config/enums";
import { Skeleton } from "../../components/loaders/Skeleton";

const WEEKDAYS_AR = ["أحد", "إثنين", "ثلاثاء", "أربعاء", "خميس", "جمعة", "سبت"];
const WEEKDAYS_EN = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"];

export function BookingCalendar({
  year,
  month,
  days = [],
  selectedDate,
  onSelectDate,
  onPrevMonth,
  onNextMonth,
  isLoading,
}) {
  const { isRtl } = useLanguage();

  const daysMap = new Map(days.map((d) => [d.date, d]));
  const firstDayOfWeek = new Date(year, month - 1, 1).getDay();
  const daysInMonth = new Date(year, month, 0).getDate();

  const monthLabel = new Intl.DateTimeFormat(
    isRtl ? "ar-JO-u-nu-latn" : "en-GB",
    {
      year: "numeric",
      month: "long",
    },
  ).format(new Date(year, month - 1, 1));

  const weekdays = isRtl ? WEEKDAYS_AR : WEEKDAYS_EN;
  const PrevIcon = isRtl ? ChevronRight : ChevronLeft;
  const NextIcon = isRtl ? ChevronLeft : ChevronRight;

  return (
    <div className="rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-[var(--shadow-sm)]">
      <div className="mb-4 flex items-center justify-between gap-2">
        <button
          type="button"
          onClick={onPrevMonth}
          aria-label="Previous month"
          className="inline-flex h-9 w-9 items-center justify-center rounded-[var(--radius-md)] border border-[var(--color-border)] hover:bg-[var(--color-surface-muted)]"
        >
          <PrevIcon className="h-4 w-4" />
        </button>

        <h3 className="text-sm font-bold text-[var(--color-text)]">
          {monthLabel}
        </h3>

        <button
          type="button"
          onClick={onNextMonth}
          aria-label="Next month"
          className="inline-flex h-9 w-9 items-center justify-center rounded-[var(--radius-md)] border border-[var(--color-border)] hover:bg-[var(--color-surface-muted)]"
        >
          <NextIcon className="h-4 w-4" />
        </button>
      </div>

      <div className="grid grid-cols-7 gap-1.5 text-center text-xs font-medium text-[var(--color-text-muted)]">
        {weekdays.map((label) => (
          <div key={label} className="py-1">
            {label}
          </div>
        ))}
      </div>

      {isLoading ? (
        <div className="mt-2 grid grid-cols-7 gap-1.5">
          {Array.from({ length: 28 }).map((_, i) => (
            <Skeleton key={i} className="h-10 w-full" />
          ))}
        </div>
      ) : (
        <div className="mt-2 grid grid-cols-7 gap-1.5">
          {Array.from({ length: firstDayOfWeek }).map((_, idx) => (
            <div key={`empty-${idx}`} className="h-10" />
          ))}

          {Array.from({ length: daysInMonth }).map((_, idx) => {
            const dayNum = idx + 1;
            const isoDate = `${year}-${String(month).padStart(2, "0")}-${String(dayNum).padStart(2, "0")}`;
            const info = daysMap.get(isoDate);
            const bookable = Boolean(info?.isBookable);
            const isSelected = selectedDate === isoDate;
            const dayStatus = normalizeDayStatus(info?.status);
            const isClosedOrOff =
              dayStatus === DAY_STATUS.Closed ||
              dayStatus === DAY_STATUS.TimeOff;

            return (
              <button
                key={isoDate}
                type="button"
                disabled={!bookable}
                onClick={() => onSelectDate(isoDate)}
                className={`latin-nums flex h-10 flex-col items-center justify-center rounded-[var(--radius-md)] border text-xs font-medium transition-colors ${
                  isSelected
                    ? "border-[var(--color-primary)] bg-[var(--color-primary)] text-[var(--color-text-inverse)]"
                    : bookable
                      ? "border-[var(--color-border)] bg-[var(--color-surface)] text-[var(--color-text)] hover:border-[var(--color-primary)] hover:bg-[var(--color-primary-soft)]"
                      : isClosedOrOff
                        ? "cursor-not-allowed border-transparent bg-[var(--color-surface-muted)]/70 text-[var(--color-text-muted)] line-through"
                        : "cursor-not-allowed border-transparent bg-[var(--color-surface-muted)]/40 text-[var(--color-text-muted)]"
                }`}
              >
                {dayNum}
              </button>
            );
          })}
        </div>
      )}
    </div>
  );
}
