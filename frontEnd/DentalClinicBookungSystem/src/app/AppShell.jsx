import { useState } from "react";
import { Link, NavLink, Outlet } from "react-router-dom";
import { useTranslation } from "react-i18next";
import { Globe, LogOut, Menu, X } from "lucide-react";
import { useAuth } from "../context/AuthContext";
import { useLanguage } from "../context/LanguageContext";
import { ROLE_TYPE, getRoleKey } from "../config/enums";

export function AppShell() {
  const { t } = useTranslation();
  const { isAuthenticated, user, roleId, logout } = useAuth();
  const { toggleLanguage } = useLanguage();
  const [drawerOpen, setDrawerOpen] = useState(false);

  const navItems = [
    { to: "/", label: t("nav.booking"), show: true },
    {
      to: "/staff/appointments",
      label:
        roleId === ROLE_TYPE.Doctor
          ? t("nav.myAppointments")
          : t("nav.appointments"),
      show: isAuthenticated,
    },
    {
      to: "/staff/search",
      label: t("nav.search"),
      show:
        isAuthenticated &&
        (roleId === ROLE_TYPE.Receptionist || roleId === ROLE_TYPE.Admin),
    },
    {
      to: "/staff/needs-reschedule",
      label: t("nav.needsReschedule"),
      show:
        isAuthenticated &&
        (roleId === ROLE_TYPE.Receptionist || roleId === ROLE_TYPE.Admin),
    },
    {
      to: "/admin/services",
      label: t("nav.services"),
      show: isAuthenticated && roleId === ROLE_TYPE.Admin,
    },
    {
      to: "/admin/doctors",
      label: t("nav.doctors"),
      show: isAuthenticated && roleId === ROLE_TYPE.Admin,
    },
    {
      to: "/admin/time-off",
      label: t("nav.timeOff"),
      show: isAuthenticated && roleId === ROLE_TYPE.Admin,
    },
    {
      to: "/admin/staff",
      label: t("nav.staff"),
      show: isAuthenticated && roleId === ROLE_TYPE.Admin,
    },
    {
      to: "/admin/settings",
      label: t("nav.settings"),
      show: isAuthenticated && roleId === ROLE_TYPE.Admin,
    },
  ].filter((item) => item.show);

  return (
    <div className="min-h-screen bg-[var(--color-bg)]">
      {/* Topbar */}
      <header className="sticky top-0 z-30 flex h-[var(--topbar-height)] items-center justify-between border-b border-[var(--color-border)] bg-[var(--color-surface)] px-4 shadow-[var(--shadow-sm)]">
        <div className="flex items-center gap-3">
          <button
            type="button"
            onClick={() => setDrawerOpen((v) => !v)}
            className="inline-flex h-9 w-9 items-center justify-center rounded-[var(--radius-md)] border border-[var(--color-border)] text-[var(--color-text)] lg:hidden"
            aria-label="Toggle navigation"
          >
            {drawerOpen ? (
              <X className="h-5 w-5" />
            ) : (
              <Menu className="h-5 w-5" />
            )}
          </button>
          <Link
            to="/"
            className="text-base font-bold text-[var(--color-primary)]"
          >
            {t("appName")}
          </Link>
        </div>

        <div className="flex items-center gap-2">
          {isAuthenticated && user && (
            <div className="hidden items-center gap-2 text-xs sm:flex">
              <span className="font-medium text-[var(--color-text)]">
                {user.fullName}
              </span>
              <span className="rounded-[var(--radius-full)] bg-[var(--color-primary-soft)] px-2.5 py-1 text-[var(--color-primary)]">
                {t(`roles.${getRoleKey(roleId)}`)}
              </span>
            </div>
          )}

          <button
            type="button"
            onClick={toggleLanguage}
            className="inline-flex items-center gap-1.5 rounded-[var(--radius-md)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-1.5 text-xs font-medium text-[var(--color-text)] hover:bg-[var(--color-surface-muted)]"
          >
            <Globe className="h-4 w-4 text-[var(--color-primary)]" />
            {t("actions.switchLang")}
          </button>

          {isAuthenticated ? (
            <button
              type="button"
              onClick={logout}
              className="inline-flex items-center gap-1.5 rounded-[var(--radius-md)] border border-[var(--color-border)] px-3 py-1.5 text-xs font-medium text-[var(--status-cancelled-fg)] hover:bg-[var(--status-cancelled-bg)]"
            >
              <LogOut className="h-4 w-4" />
              <span className="hidden sm:inline">{t("nav.logout")}</span>
            </button>
          ) : (
            <Link
              to="/login"
              className="rounded-[var(--radius-md)] bg-[var(--color-primary)] px-3 py-1.5 text-xs font-medium text-[var(--color-text-inverse)] hover:bg-[var(--color-primary-hover)]"
            >
              {t("nav.login")}
            </Link>
          )}
        </div>
      </header>

      <div className="flex">
        {/* Mobile Drawer Backdrop */}
        {drawerOpen && (
          <button
            type="button"
            aria-label="Close menu"
            onClick={() => setDrawerOpen(false)}
            className="fixed inset-0 z-30 bg-slate-900/30 lg:hidden"
          />
        )}

        {/* Sidebar */}
        <aside
          className={`fixed inset-y-0 start-0 z-40 mt-[var(--topbar-height)] w-[var(--sidebar-width)] border-e border-[var(--color-border)] bg-[var(--color-surface)] p-3 transition-transform duration-200 lg:static lg:mt-0 lg:translate-x-0 ${
            drawerOpen
              ? "translate-x-0"
              : "-translate-x-full rtl:translate-x-full lg:rtl:translate-x-0"
          }`}
        >
          <nav className="flex flex-col gap-1">
            {navItems.map((item) => (
              <NavLink
                key={item.to}
                to={item.to}
                end={item.to === "/"}
                onClick={() => setDrawerOpen(false)}
                className={({ isActive }) =>
                  `rounded-[var(--radius-md)] px-3 py-2 text-sm font-medium transition-colors ${
                    isActive
                      ? "bg-[var(--color-primary-soft)] text-[var(--color-primary)]"
                      : "text-[var(--color-text-muted)] hover:bg-[var(--color-surface-muted)] hover:text-[var(--color-text)]"
                  }`
                }
              >
                {item.label}
              </NavLink>
            ))}
          </nav>
        </aside>

        {/* Main Content */}
        <main className="min-w-0 flex-1 p-4 sm:p-6">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
