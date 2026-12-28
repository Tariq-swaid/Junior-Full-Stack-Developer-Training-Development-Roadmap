import { useState } from "react";
import { useTranslation } from "react-i18next";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { adminCatalogService } from "../../services/api";
import { translateApiError } from "../../services/errorTranslator";
import { CardSkeleton } from "../../components/loaders/Skeleton";

export function DoctorsTab() {
  const { t } = useTranslation();
  const queryClient = useQueryClient();

  const [editingId, setEditingId] = useState(null);
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [specialty, setSpecialty] = useState("");
  const [bio, setBio] = useState("");
  const [selectedServiceIds, setSelectedServiceIds] = useState([]);
  const [errorMsg, setErrorMsg] = useState("");

  const doctorsQuery = useQuery({
    queryKey: ["admin", "doctors"],
    queryFn: adminCatalogService.getDoctors,
  });

  const servicesQuery = useQuery({
    queryKey: ["admin", "services"],
    queryFn: adminCatalogService.getServices,
  });

  const resetForm = () => {
    setEditingId(null);
    setName("");
    setEmail("");
    setPassword("");
    setSpecialty("");
    setBio("");
    setSelectedServiceIds([]);
  };

  const saveMutation = useMutation({
    mutationFn: async (payload) => {
      const doctor = editingId
        ? await adminCatalogService.updateDoctor(editingId, payload)
        : await adminCatalogService.createDoctor(payload);

      const doctorId = doctor?.id ?? editingId;
      if (editingId && doctorId && adminCatalogService.setDoctorServices) {
        try {
          await adminCatalogService.setDoctorServices(
            doctorId,
            payload.serviceIds,
          );
        } catch {
          // إذا كان updateDoctor يحدّث الخدمات مباشرة ولا يحتاج نداء منفصل
        }
      }
      return doctor;
    },
    onSuccess: () => {
      setErrorMsg("");
      resetForm();
      queryClient.invalidateQueries({ queryKey: ["admin", "doctors"] });
      queryClient.invalidateQueries({ queryKey: ["public", "doctors"] });
    },
    onError: (err) => setErrorMsg(translateApiError(err)),
  });

  const toggleActiveMutation = useMutation({
    mutationFn: ({ id, isActive }) =>
      adminCatalogService.setDoctorActive(id, isActive),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["admin", "doctors"] });
      queryClient.invalidateQueries({ queryKey: ["public", "doctors"] });
    },
    onError: (err) => setErrorMsg(translateApiError(err)),
  });

  const handleEdit = (doc) => {
    setEditingId(doc.id);
    setName(doc.name || doc.fullName || "");
    setEmail(doc.email || "");
    setPassword("");
    setSpecialty(doc.specialty || "");
    setBio(doc.bio || "");
    setSelectedServiceIds(
      (doc.serviceIds ?? doc.services?.map((s) => s.id) ?? []).map(String),
    );
  };

  const toggleServiceId = (id) => {
    const strId = String(id);
    setSelectedServiceIds((prev) =>
      prev.includes(strId)
        ? prev.filter((item) => item !== strId)
        : [...prev, strId],
    );
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    setErrorMsg("");

    const trimmedName = name.trim();
    const payload = {
      name: trimmedName,
      fullName: trimmedName,
      email: email.trim(),
      specialty: specialty.trim(),
      bio: bio.trim() ? bio.trim() : null,
      serviceIds: selectedServiceIds,
      ...(!editingId && password ? { password } : {}),
    };

    saveMutation.mutate(payload);
  };

  return (
    <div className="grid grid-cols-1 gap-5 lg:grid-cols-12">
      <form
        onSubmit={handleSubmit}
        className="h-fit space-y-3 rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-[var(--shadow-sm)] lg:col-span-5"
      >
        <h2 className="text-sm font-bold text-[var(--color-text)]">
          {editingId ? t("admin.save") : t("admin.create")} —{" "}
          {t("admin.tabs.doctors")}
        </h2>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("admin.name")}
          </label>
          <input
            type="text"
            required
            value={name}
            onChange={(e) => setName(e.target.value)}
            className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("admin.email")}
          </label>
          <input
            type="email"
            required
            dir="ltr"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            placeholder="doctor@clinic.local"
            className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("admin.password")}
          </label>
          <input
            type="password"
            required={!editingId}
            dir="ltr"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            placeholder={editingId ? "••••••••" : ""}
            className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("admin.specialty")}
          </label>
          <input
            type="text"
            required
            value={specialty}
            onChange={(e) => setSpecialty(e.target.value)}
            className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("admin.bio")}
          </label>
          <textarea
            rows={2}
            value={bio}
            onChange={(e) => setBio(e.target.value)}
            className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1.5 block text-xs font-medium">
            {t("admin.assignServices")}
          </label>
          <div className="flex flex-wrap gap-2">
            {(servicesQuery.data ?? []).map((svc) => {
              const checked = selectedServiceIds.includes(String(svc.id));
              return (
                <button
                  key={svc.id}
                  type="button"
                  onClick={() => toggleServiceId(svc.id)}
                  className={`rounded-[var(--radius-full)] border px-3 py-1 text-xs ${
                    checked
                      ? "border-[var(--color-primary)] bg-[var(--color-primary-soft)] font-semibold text-[var(--color-primary)]"
                      : "border-[var(--color-border)] text-[var(--color-text-muted)]"
                  }`}
                >
                  {svc.name}
                </button>
              );
            })}
          </div>
        </div>

        {errorMsg && (
          <div className="rounded-[var(--radius-md)] bg-[var(--status-cancelled-bg)] p-2.5 text-xs text-[var(--status-cancelled-fg)]">
            {errorMsg}
          </div>
        )}

        <div className="flex gap-2">
          <button
            type="submit"
            disabled={saveMutation.isPending}
            className="flex-1 rounded-[var(--radius-md)] bg-[var(--color-primary)] px-3 py-2 text-xs font-semibold text-[var(--color-text-inverse)] disabled:opacity-60"
          >
            {saveMutation.isPending ? t("loading.page") : t("admin.save")}
          </button>
          {editingId && (
            <button
              type="button"
              onClick={resetForm}
              className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-2 text-xs"
            >
              {t("doctor.close")}
            </button>
          )}
        </div>
      </form>

      <div className="space-y-3 lg:col-span-7">
        {doctorsQuery.isLoading ? (
          <CardSkeleton rows={4} />
        ) : (
          <div className="space-y-3">
            {(doctorsQuery.data ?? []).map((doc) => (
              <div
                key={doc.id}
                className="flex flex-wrap items-center justify-between gap-3 rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-[var(--shadow-sm)]"
              >
                <div>
                  <div className="font-bold text-[var(--color-text)]">
                    {doc.name}
                  </div>
                  <div className="text-xs text-[var(--color-primary)]">
                    {doc.specialty}
                  </div>
                  {doc.email && (
                    <div className="latin-nums mt-0.5 text-xs text-[var(--color-text-muted)]">
                      {doc.email}
                    </div>
                  )}
                  {doc.bio && (
                    <p className="mt-1 text-xs text-[var(--color-text-muted)]">
                      {doc.bio}
                    </p>
                  )}
                </div>
                <div className="flex items-center gap-2">
                  <span
                    className={`rounded-[var(--radius-full)] px-2.5 py-0.5 text-xs font-medium ${
                      doc.isActive
                        ? "bg-[var(--status-confirmed-bg)] text-[var(--status-confirmed-fg)]"
                        : "bg-[var(--status-expired-bg)] text-[var(--status-expired-fg)]"
                    }`}
                  >
                    {doc.isActive ? t("admin.active") : t("admin.inactive")}
                  </span>
                  <button
                    type="button"
                    onClick={() => handleEdit(doc)}
                    className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-2.5 py-1 text-xs"
                  >
                    {t("admin.save")}
                  </button>
                  <button
                    type="button"
                    onClick={() =>
                      toggleActiveMutation.mutate({
                        id: doc.id,
                        isActive: !doc.isActive,
                      })
                    }
                    className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-2.5 py-1 text-xs"
                  >
                    {doc.isActive ? t("admin.inactive") : t("admin.active")}
                  </button>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
