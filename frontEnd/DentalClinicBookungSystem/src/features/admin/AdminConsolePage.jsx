import { NavLink, Route, Routes, Navigate } from "react-router-dom";
import { useTranslation } from "react-i18next";
import {
  BriefcaseMedical,
  CalendarClock,
  Clock,
  Settings,
  Stethoscope,
  Users,
} from "lucide-react";
import { ServicesTab } from "./ServicesTab";
import { DoctorsTab } from "./DoctorsTab";
import { ScheduleTab } from "./ScheduleTab";
import { TimeOffTab } from "./TimeOffTab";
import { StaffTab } from "./StaffTab";
import { SettingsTab } from "./SettingsTab";

const ADMIN_TABS = [
  {
    to: "/admin/services",
    labelKey: "admin.tabs.services",
    icon: BriefcaseMedical,
  },
  { to: "/admin/doctors", labelKey: "admin.tabs.doctors", icon: Stethoscope },
  {
    to: "/admin/schedule",
    labelKey: "admin.tabs.schedule",
    icon: CalendarClock,
  },
  { to: "/admin/time-off", labelKey: "admin.tabs.timeOff", icon: Clock },
  { to: "/admin/staff", labelKey: "admin.tabs.staff", icon: Users },
  { to: "/admin/settings", labelKey: "admin.tabs.settings", icon: Settings },
];

export function AdminConsolePage() {
  const { t } = useTranslation();

  return (
    <div className="space-y-5">
      <div className="rounded-[var(--radius-lg)] border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-[var(--shadow-sm)]">
        <h1 className="text-lg font-bold text-[var(--color-text)]">
          {t("nav.admin")}
        </h1>

        <nav className="mt-3 flex flex-wrap gap-2">
          {ADMIN_TABS.map(({ to, labelKey, icon: Icon }) => (
            <NavLink
              key={to}
              to={to}
              className={({ isActive }) =>
                `inline-flex items-center gap-1.5 rounded-[var(--radius-md)] border px-3 py-1.5 text-xs font-medium transition-colors ${
                  isActive
                    ? "border-[var(--color-primary)] bg-[var(--color-primary)] text-[var(--color-text-inverse)]"
                    : "border-[var(--color-border)] bg-[var(--color-surface)] text-[var(--color-text-muted)] hover:bg-[var(--color-surface-muted)] hover:text-[var(--color-text)]"
                }`
              }
            >
              <Icon className="h-3.5 w-3.5" />
              <span>{t(labelKey)}</span>
            </NavLink>
          ))}
        </nav>
      </div>

      <Routes>
        <Route index element={<Navigate to="services" replace />} />
        <Route path="services" element={<ServicesTab />} />
        <Route path="doctors" element={<DoctorsTab />} />
        <Route path="schedule" element={<ScheduleTab />} />
        <Route path="time-off" element={<TimeOffTab />} />
        <Route path="staff" element={<StaffTab />} />
        <Route path="settings" element={<SettingsTab />} />
      </Routes>
    </div>
  );
}
