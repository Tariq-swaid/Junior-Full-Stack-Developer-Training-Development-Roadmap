// src/features/admin/StaffTab.jsx
import { useState } from "react";
import { useTranslation } from "react-i18next";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { adminStaffService } from "../../services/api";
import { ROLE_TYPE, getRoleKey } from "../../config/enums";
import { translateApiError } from "../../services/errorTranslator";
import { CardSkeleton } from "../../components/loaders/Skeleton";

export function StaffTab() {
  const { t } = useTranslation();
  const queryClient = useQueryClient();

  const [fullName, setFullName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [role, setRole] = useState(ROLE_TYPE.Receptionist);
  const [errorMsg, setErrorMsg] = useState("");

  const staffQuery = useQuery({
    queryKey: ["admin", "staff"],
    queryFn: adminStaffService.getStaff,
  });

  const createMutation = useMutation({
    mutationFn: adminStaffService.createStaff,
    onSuccess: () => {
      setErrorMsg("");
      setFullName("");
      setEmail("");
      setPassword("");
      queryClient.invalidateQueries({ queryKey: ["admin", "staff"] });
    },
    onError: (err) => setErrorMsg(translateApiError(err)),
  });

  const toggleActiveMutation = useMutation({
    mutationFn: ({ id, isActive }) =>
      adminStaffService.setStaffActive(id, isActive),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: ["admin", "staff"] }),
    onError: (err) => setErrorMsg(translateApiError(err)),
  });

  const handleSubmit = (e) => {
    e.preventDefault();
    setErrorMsg("");
    createMutation.mutate({
      fullName: fullName.trim(),
      email: email.trim(),
      password,
      role: Number(role),
    });
  };

  return (
    <div className="grid grid-cols-1 gap-5 lg:grid-cols-12">
      <form
        onSubmit={handleSubmit}
        className="h-fit space-y-3 rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-[var(--shadow-sm)] lg:col-span-4"
      >
        <h2 className="text-sm font-bold text-[var(--color-text)]">
          {t("admin.create")}
        </h2>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("admin.name")}
          </label>
          <input
            type="text"
            required
            value={fullName}
            onChange={(e) => setFullName(e.target.value)}
            className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-2 text-sm"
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
            className="latin-nums w-full rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("admin.password")}
          </label>
          <input
            type="password"
            required
            dir="ltr"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-2 text-sm"
          />
        </div>

        <div>
          <label className="mb-1 block text-xs font-medium">
            {t("admin.role")}
          </label>
          <select
            value={role}
            onChange={(e) => setRole(Number(e.target.value))}
            className="w-full rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          >
            <option value={ROLE_TYPE.Admin}>{t("roles.admin")}</option>
            <option value={ROLE_TYPE.Receptionist}>
              {t("roles.receptionist")}
            </option>
            <option value={ROLE_TYPE.Doctor}>{t("roles.doctor")}</option>
          </select>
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

      <div className="lg:col-span-8">
        {staffQuery.isLoading ? (
          <CardSkeleton rows={4} />
        ) : (
          <div className="overflow-x-auto rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] shadow-[var(--shadow-sm)]">
            <table className="w-full border-collapse text-start text-sm">
              <thead>
                <tr className="border-b border-[var(--color-border)] bg-[var(--color-surface-muted)] text-xs text-[var(--color-text-muted)]">
                  <th className="px-4 py-3 text-start">{t("admin.name")}</th>
                  <th className="px-4 py-3 text-start">{t("admin.email")}</th>
                  <th className="px-4 py-3 text-start">{t("admin.role")}</th>
                  <th className="px-4 py-3 text-end">{t("staff.actions")}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-[var(--color-border)]">
                {(staffQuery.data ?? []).map((member) => (
                  <tr key={member.id}>
                    <td className="px-4 py-3 font-medium">{member.fullName}</td>
                    <td className="latin-nums px-4 py-3 text-xs text-[var(--color-text-muted)]">
                      {member.email}
                    </td>
                    <td className="px-4 py-3 text-xs">
                      {t(`roles.${getRoleKey(member.role)}`)}
                    </td>
                    <td className="px-4 py-3 text-end">
                      <button
                        type="button"
                        onClick={() =>
                          toggleActiveMutation.mutate({
                            id: member.id,
                            isActive: !member.isActive,
                          })
                        }
                        className="rounded-[var(--radius-md)] border border-[var(--color-border)] px-2.5 py-1 text-xs"
                      >
                        {member.isActive
                          ? t("admin.inactive")
                          : t("admin.active")}
                      </button>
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
