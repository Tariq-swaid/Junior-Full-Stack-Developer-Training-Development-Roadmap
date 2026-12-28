import { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useTranslation } from "react-i18next";
import { useMutation, useQuery } from "@tanstack/react-query";
import { Calendar, Clock, Stethoscope, UserCheck } from "lucide-react";
import { publicService } from "../../services/api";
import { useLanguage } from "../../context/LanguageContext";
import {
  formatDisplayDateTime,
  toAmmanLocalIso,
} from "../../services/dateTime";
import { translateApiError } from "../../services/errorTranslator";
import { CardSkeleton, Skeleton } from "../../components/loaders/Skeleton";
import { BookingCalendar } from "./BookingCalendar";

export function BookingPage() {
  const { t } = useTranslation();
  const { lang } = useLanguage();
  const navigate = useNavigate();

  const now = useMemo(() => new Date(), []);
  const [selectedServiceId, setSelectedServiceId] = useState(null);
  const [selectedDoctorId, setSelectedDoctorId] = useState(null);
  const [calendarYear, setCalendarYear] = useState(now.getFullYear());
  const [calendarMonth, setCalendarMonth] = useState(now.getMonth() + 1);
  const [selectedDate, setSelectedDate] = useState("");
  const [selectedSlotStart, setSelectedSlotStart] = useState("");

  const [patientName, setPatientName] = useState("");
  const [phone, setPhone] = useState("");
  const [note, setNote] = useState("");
  const [formError, setFormError] = useState("");

  const servicesQuery = useQuery({
    queryKey: ["public", "services"],
    queryFn: publicService.getServices,
  });

  useEffect(() => {
    if (!selectedServiceId && servicesQuery.data?.length) {
      setSelectedServiceId(servicesQuery.data[0].id);
    }
  }, [servicesQuery.data, selectedServiceId]);

  const doctorsQuery = useQuery({
    queryKey: ["public", "doctors", selectedServiceId],
    queryFn: () => publicService.getDoctors(selectedServiceId),
    enabled: Boolean(selectedServiceId),
  });

  useEffect(() => {
    if (!doctorsQuery.data?.length) {
      setSelectedDoctorId(null);
      return;
    }
    const stillValid = doctorsQuery.data.some((d) => d.id === selectedDoctorId);
    if (!stillValid) {
      setSelectedDoctorId(doctorsQuery.data[0].id);
    }
  }, [doctorsQuery.data, selectedDoctorId]);

  const calendarQuery = useQuery({
    queryKey: [
      "public",
      "calendar",
      selectedDoctorId,
      selectedServiceId,
      calendarYear,
      calendarMonth,
    ],
    queryFn: () =>
      publicService.getCalendar({
        doctorId: selectedDoctorId,
        serviceId: selectedServiceId,
        year: calendarYear,
        month: calendarMonth,
      }),
    enabled: Boolean(selectedDoctorId && selectedServiceId),
  });

  const slotsQuery = useQuery({
    queryKey: [
      "public",
      "slots",
      selectedDoctorId,
      selectedServiceId,
      selectedDate,
    ],
    queryFn: () =>
      publicService.getSlots({
        doctorId: selectedDoctorId,
        serviceId: selectedServiceId,
        date: selectedDate,
      }),
    enabled: Boolean(selectedDoctorId && selectedServiceId && selectedDate),
    staleTime: 0,
  });

  const bookingMutation = useMutation({
    mutationFn: publicService.createAppointment,
    onSuccess: (created) => {
      navigate(`/appointments/${created.token}`, {
        state: { appointment: created },
      });
    },
    onError: (err) => {
      setFormError(translateApiError(err));
      if (err?.code === "Appointment.SlotTaken") {
        setSelectedSlotStart("");
        slotsQuery.refetch();
      }
    },
  });

  const selectedService = useMemo(
    () => servicesQuery.data?.find((s) => s.id === selectedServiceId) ?? null,
    [servicesQuery.data, selectedServiceId],
  );

  const handlePrevMonth = () => {
    setSelectedDate("");
    setSelectedSlotStart("");
    if (calendarMonth === 1) {
      setCalendarYear((y) => y - 1);
      setCalendarMonth(12);
    } else {
      setCalendarMonth((m) => m - 1);
    }
  };

  const handleNextMonth = () => {
    setSelectedDate("");
    setSelectedSlotStart("");
    if (calendarMonth === 12) {
      setCalendarYear((y) => y + 1);
      setCalendarMonth(1);
    } else {
      setCalendarMonth((m) => m + 1);
    }
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    setFormError("");

    if (!selectedServiceId || !selectedDoctorId || !selectedSlotStart) {
      setFormError(
        t(
          "booking.selectSlotRequired",
          "يرجى اختيار الخدمة والطبيب والموعد أولاً.",
        ),
      );
      return;
    }
    if (!patientName.trim() || !phone.trim()) {
      setFormError(
        t("booking.patientRequired", "يرجى إدخال الاسم ورقم الهاتف."),
      );
      return;
    }

    bookingMutation.mutate({
      doctorId: selectedDoctorId,
      serviceId: selectedServiceId,
      startDateTime: toAmmanLocalIso(selectedSlotStart),
      patientName: patientName.trim(),
      phone: phone.trim(),
      note: note.trim() ? note.trim() : null,
    });
  };

  return (
    <div className="mx-auto max-w-6xl space-y-6">
      <div className="rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-5 shadow-[var(--shadow-sm)]">
        <h1 className="text-xl font-bold text-[var(--color-text)]">
          {t("booking.title", "حجز موعد في العيادة")}
        </h1>
        <p className="mt-1 text-sm text-[var(--color-text-muted)]">
          {t(
            "booking.subtitle",
            "اختر الخدمة والطبيب والوقت المناسب. يتم تأكيد الحجز المبدئي عبر رسالة واتساب للعيادة.",
          )}
        </p>
      </div>

      {/* Step 1: Services */}
      <section className="space-y-3">
        <div className="flex items-center gap-2 text-sm font-bold text-[var(--color-text)]">
          <Stethoscope className="h-4 w-4 text-[var(--color-primary)]" />
          <span>1. {t("booking.chooseService", "اختر الخدمة")}</span>
        </div>

        {servicesQuery.isLoading ? (
          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-3">
            <CardSkeleton rows={2} />
            <CardSkeleton rows={2} />
            <CardSkeleton rows={2} />
          </div>
        ) : servicesQuery.isError ? (
          <div className="rounded-[var(--radius-lg)] border border-[var(--status-cancelled-bg)] bg-[var(--status-cancelled-bg)]/40 p-4 text-sm text-[var(--status-cancelled-fg)]">
            {translateApiError(servicesQuery.error)}
          </div>
        ) : (
          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-3">
            {servicesQuery.data?.map((service) => {
              const active = service.id === selectedServiceId;
              return (
                <button
                  key={service.id}
                  type="button"
                  onClick={() => {
                    setSelectedServiceId(service.id);
                    setSelectedDate("");
                    setSelectedSlotStart("");
                  }}
                  className={`rounded-[var(--radius-lg)] border p-4 text-start transition-all ${
                    active
                      ? "border-[var(--color-primary)] bg-[var(--color-primary-soft)] shadow-[var(--shadow-sm)]"
                      : "border-[var(--color-border)] bg-[var(--color-surface)] hover:border-[var(--color-primary)]/60"
                  }`}
                >
                  <div className="font-bold text-[var(--color-text)]">
                    {service.name}
                  </div>
                  <div className="latin-nums mt-2 flex items-center justify-between text-xs text-[var(--color-text-muted)]">
                    <span>{service.durationMinutes} min</span>
                    <span className="font-semibold text-[var(--color-primary)]">
                      {service.price}
                    </span>
                  </div>
                </button>
              );
            })}
          </div>
        )}
      </section>

      {/* Step 2: Doctors */}
      <section className="space-y-3">
        <div className="flex items-center gap-2 text-sm font-bold text-[var(--color-text)]">
          <UserCheck className="h-4 w-4 text-[var(--color-primary)]" />
          <span>2. {t("booking.chooseDoctor", "اختر الطبيب")}</span>
        </div>

        {doctorsQuery.isLoading ? (
          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-3">
            <CardSkeleton rows={2} />
            <CardSkeleton rows={2} />
          </div>
        ) : (
          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-3">
            {doctorsQuery.data?.map((doc) => {
              const active = doc.id === selectedDoctorId;
              return (
                <button
                  key={doc.id}
                  type="button"
                  onClick={() => {
                    setSelectedDoctorId(doc.id);
                    setSelectedDate("");
                    setSelectedSlotStart("");
                  }}
                  className={`rounded-[var(--radius-lg)] border p-4 text-start transition-all ${
                    active
                      ? "border-[var(--color-primary)] bg-[var(--color-primary-soft)] shadow-[var(--shadow-sm)]"
                      : "border-[var(--color-border)] bg-[var(--color-surface)] hover:border-[var(--color-primary)]/60"
                  }`}
                >
                  <div className="font-bold text-[var(--color-text)]">
                    {doc.name}
                  </div>
                  <div className="mt-1 text-xs text-[var(--color-primary)]">
                    {doc.specialty}
                  </div>
                  {doc.bio && (
                    <p className="mt-2 line-clamp-2 text-xs text-[var(--color-text-muted)]">
                      {doc.bio}
                    </p>
                  )}
                </button>
              );
            })}
          </div>
        )}
      </section>

      {/* Step 3 & 4: Calendar + Slots + Patient Form */}
      <div className="grid grid-cols-1 gap-6 lg:grid-cols-12">
        <div className="space-y-4 lg:col-span-7">
          <div className="flex items-center gap-2 text-sm font-bold text-[var(--color-text)]">
            <Calendar className="h-4 w-4 text-[var(--color-primary)]" />
            <span>
              3. {t("booking.chooseDateAndTime", "اختر اليوم والوقت")}
            </span>
          </div>

          <BookingCalendar
            year={calendarYear}
            month={calendarMonth}
            days={calendarQuery.data ?? []}
            selectedDate={selectedDate}
            onSelectDate={(d) => {
              setSelectedDate(d);
              setSelectedSlotStart("");
            }}
            onPrevMonth={handlePrevMonth}
            onNextMonth={handleNextMonth}
            isLoading={calendarQuery.isLoading}
          />

          {selectedDate && (
            <div className="rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-[var(--shadow-sm)]">
              <div className="mb-3 flex items-center gap-2 text-sm font-bold text-[var(--color-text)]">
                <Clock className="h-4 w-4 text-[var(--color-primary)]" />
                <span className="latin-nums">{selectedDate}</span>
              </div>

              {slotsQuery.isLoading ? (
                <div className="grid grid-cols-2 gap-2 sm:grid-cols-4">
                  {Array.from({ length: 8 }).map((_, i) => (
                    <Skeleton key={i} className="h-10 w-full" />
                  ))}
                </div>
              ) : !slotsQuery.data?.length ? (
                <p className="text-sm text-[var(--color-text-muted)]">
                  {t("booking.noSlots", "لا توجد مواعيد متاحة في هذا اليوم.")}
                </p>
              ) : (
                <div className="grid grid-cols-2 gap-2 sm:grid-cols-4">
                  {slotsQuery.data.map((slot) => {
                    const isSelected = selectedSlotStart === slot.start;
                    return (
                      <button
                        key={slot.start}
                        type="button"
                        onClick={() => setSelectedSlotStart(slot.start)}
                        className={`latin-nums rounded-[var(--radius-md)] border px-3 py-2 text-xs font-medium transition-colors ${
                          isSelected
                            ? "border-[var(--color-primary)] bg-[var(--color-primary)] text-[var(--color-text-inverse)]"
                            : "border-[var(--color-border)] bg-[var(--color-surface)] text-[var(--color-text)] hover:border-[var(--color-primary)]"
                        }`}
                      >
                        {formatDisplayDateTime(slot.start, lang)
                          .split(",")
                          .pop()
                          ?.trim() || slot.start}
                      </button>
                    );
                  })}
                </div>
              )}
            </div>
          )}
        </div>

        <form
          onSubmit={handleSubmit}
          className="h-fit space-y-4 rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-5 shadow-[var(--shadow-sm)] lg:col-span-5"
        >
          <h2 className="text-base font-bold text-[var(--color-text)]">
            4. {t("booking.patientDetails", "بيانات المريض")}
          </h2>

          {selectedService && (
            <div className="rounded-[var(--radius-md)] bg-[var(--color-surface-muted)] p-3 text-xs">
              <div className="font-semibold text-[var(--color-text)]">
                {selectedService.name}
              </div>
              <div className="latin-nums mt-1 text-[var(--color-text-muted)]">
                {selectedService.durationMinutes} min · {selectedService.price}
              </div>
              {selectedSlotStart && (
                <div className="latin-nums mt-1 font-medium text-[var(--color-primary)]">
                  {formatDisplayDateTime(selectedSlotStart, lang)}
                </div>
              )}
            </div>
          )}

          <div>
            <label className="mb-1 block text-xs font-medium text-[var(--color-text)]">
              {t("booking.fullName", "الاسم الكامل")}
            </label>
            <input
              type="text"
              required
              value={patientName}
              onChange={(e) => setPatientName(e.target.value)}
              className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm text-[var(--color-text)] outline-none focus:border-[var(--color-primary)]"
            />
          </div>

          <div>
            <label className="mb-1 block text-xs font-medium text-[var(--color-text)]">
              {t("booking.phone", "رقم الهاتف")}
            </label>
            <input
              type="tel"
              required
              dir="ltr"
              value={phone}
              onChange={(e) => setPhone(e.target.value)}
              placeholder="0790000000"
              className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-start text-sm text-[var(--color-text)] outline-none focus:border-[var(--color-primary)]"
            />
          </div>

          <div>
            <label className="mb-1 block text-xs font-medium text-[var(--color-text)]">
              {t("booking.note", "ملاحظات (اختياري)")}
            </label>
            <textarea
              rows={3}
              value={note}
              onChange={(e) => setNote(e.target.value)}
              className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm text-[var(--color-text)] outline-none focus:border-[var(--color-primary)]"
            />
          </div>

          {formError && (
            <div
              role="alert"
              className="rounded-[var(--radius-md)] bg-[var(--status-cancelled-bg)] p-3 text-xs font-medium text-[var(--status-cancelled-fg)]"
            >
              {formError}
            </div>
          )}

          <button
            type="submit"
            disabled={bookingMutation.isPending}
            className="w-full rounded-[var(--radius-md)] bg-[var(--color-primary)] px-4 py-2.5 text-sm font-semibold text-[var(--color-text-inverse)] hover:bg-[var(--color-primary-hover)] disabled:opacity-60"
          >
            {bookingMutation.isPending
              ? t("loading.page")
              : t("booking.confirmBooking", "تأكيد الحجز")}
          </button>
        </form>
      </div>
    </div>
  );
}
