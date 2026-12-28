import { useState } from "react";
import { useTranslation } from "react-i18next";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { adminCatalogService } from "../../services/api";
import { translateApiError } from "../../services/errorTranslator";
import { CardSkeleton } from "../../components/loaders/Skeleton";

export function ServicesTab() {
  const { t } = useTranslation();
  const queryClient = useQueryClient();

  const [editingId, setEditingId] = useState(null);
  const [name, setName] = useState("");
  const [durationMinutes, setDurationMinutes] = useState(30);
  const [price, setPrice] = useState("");
  const [errorMsg, setErrorMsg] = useState("");

  const servicesQuery = useQuery({
    queryKey: ["admin", "services"],
    queryFn: adminCatalogService.getServices,
  });

  const resetForm = () => {
    setEditingId(null);
    setName("");
    setDurationMinutes(30);
    setPrice("");
  };

  const saveMutation = useMutation({
    mutationFn: (payload) =>
      editingId
        ? adminCatalogService.updateService(editingId, payload)
        : adminCatalogService.createService(payload),
    onSuccess: () => {
      setErrorMsg("");
      resetForm();
      queryClient.invalidateQueries({ queryKey: ["admin", "services"] });
      queryClient.invalidateQueries({ queryKey: ["public", "services"] });
    },
    onError: (err) => setErrorMsg(translateApiError(err)),
  });

  const toggleActiveMutation = useMutation({
    mutationFn: ({ id, isActive }) =>
      adminCatalogService.setServiceActive(id, isActive),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["admin", "services"] });
      queryClient.invalidateQueries({ queryKey: ["public", "services"] });
    },
    onError: (err) => setErrorMsg(translateApiError(err)),
  });

  const handleEdit = (svc) => {
    setEditingId(svc.id);
    setName(svc.name);
    setDurationMinutes(svc.durationMinutes);
    setPrice(svc.price);
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    setErrorMsg("");
    saveMutation.mutate({
      name: name.trim(),
      durationMinutes: Number(durationMinutes),
      price: Number(price),
    });
  };

  return (
    <div className="grid grid-cols-1 gap-5 lg:grid-cols-12">
      <form
        onSubmit={handleSubmit}
        className="h-fit space-y-3 rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-[var(--shadow-sm)] lg:col-span-4"
      >
        <h2 className="text-sm font-bold text-[var(--color-text)]">
          {editingId ? t("admin.save") : t("admin.create")} —{" "}
          {t("admin.tabs.services")}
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

        <div className="grid grid-cols-2 gap-2">
          <div>
            <label className="mb-1 block text-xs font-medium">
              {t("admin.duration")}
            </label>
            <input
              type="number"
              min={5}
              required
              dir="ltr"
              value={durationMinutes}
              onChange={(e) => setDurationMinutes(e.target.value)}
              className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
            />
          </div>
          <div>
            <label className="mb-1 block text-xs font-medium">
              {t("admin.price")}
            </label>
            <input
              type="number"
              step="0.01"
              min={0}
              required
              dir="ltr"
              value={price}
              onChange={(e) => setPrice(e.target.value)}
              className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
            />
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

      <div className="space-y-3 lg:col-span-8">
        {servicesQuery.isLoading ? (
          <CardSkeleton rows={4} />
        ) : (
          <div className="overflow-x-auto rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] shadow-[var(--shadow-sm)]">
            <table className="w-full border-collapse text-start text-sm">
              <thead>
                <tr className="border-b border-[var(--color-border)] bg-[var(--color-surface-muted)] text-xs text-[var(--color-text-muted)]">
                  <th className="px-4 py-3 text-start">{t("admin.name")}</th>
                  <th className="px-4 py-3 text-start">
                    {t("admin.duration")}
                  </th>
                  <th className="px-4 py-3 text-start">{t("admin.price")}</th>
                  <th className="px-4 py-3 text-start">{t("staff.status")}</th>
                  <th className="px-4 py-3 text-end">{t("staff.actions")}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-[var(--color-border)]">
                {(servicesQuery.data ?? []).map((svc) => (
                  <tr key={svc.id}>
                    <td className="px-4 py-3 font-medium text-[var(--color-text)]">
                      {svc.name}
                    </td>
                    <td className="latin-nums px-4 py-3 text-xs">
                      {svc.durationMinutes}
                    </td>
                    <td className="latin-nums px-4 py-3 text-xs font-semibold text-[var(--color-primary)]">
                      {svc.price}
                    </td>
                    <td className="px-4 py-3">
                      <span
                        className={`inline-flex rounded-[var(--radius-full)] px-2 py-0.5 text-xs font-medium ${
                          svc.isActive
                            ? "bg-[var(--status-confirmed-bg)] text-[var(--status-confirmed-fg)]"
                            : "bg-[var(--status-expired-bg)] text-[var(--status-expired-fg)]"
                        }`}
                      >
                        {svc.isActive ? t("admin.active") : t("admin.inactive")}
                      </span>
                    </td>
                    <td className="px-4 py-3 text-end">
                      <div className="flex justify-end gap-1.5">
                        <button
                          type="button"
                          onClick={() => handleEdit(svc)}
                          className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-2.5 py-1 text-xs"
                        >
                          {t("admin.save")}
                        </button>
                        <button
                          type="button"
                          onClick={() =>
                            toggleActiveMutation.mutate({
                              id: svc.id,
                              isActive: !svc.isActive,
                            })
                          }
                          className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-2.5 py-1 text-xs"
                        >
                          {svc.isActive
                            ? t("admin.inactive")
                            : t("admin.active")}
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  );
}
