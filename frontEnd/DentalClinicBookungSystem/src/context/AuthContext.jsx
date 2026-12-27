import {
  createContext,
  useContext,
  useEffect,
  useMemo,
  useState,
  useCallback,
} from "react";
import { normalizeRole } from "../config/enums";
import { ENDPOINTS } from "../config/endpoints";
import { httpClient, setUnauthorizedHandler } from "../services/api/httpClient";

const AUTH_STORAGE_KEY = "clinic_auth_session";
const AuthContext = createContext(null);

function readSession() {
  try {
    const raw = localStorage.getItem(AUTH_STORAGE_KEY);
    if (!raw) return null;
    const parsed = JSON.parse(raw);
    if (!parsed?.token) return null;
    return parsed;
  } catch {
    return null;
  }
}

export function AuthProvider({ children }) {
  const [session, setSession] = useState(() => readSession());
  const [isBootstrapping, setIsBootstrapping] = useState(() =>
    Boolean(readSession()?.token),
  );
  const [sessionNotice, setSessionNotice] = useState(null);

  const clearSession = useCallback((notice = null) => {
    localStorage.removeItem(AUTH_STORAGE_KEY);
    setSession(null);
    setSessionNotice(notice);
  }, []);

  const login = useCallback(async (credentials) => {
    const { data } = await httpClient.post(ENDPOINTS.auth.login, credentials);
    const normalizedUser = {
      ...data.user,
      roleId: normalizeRole(data.user?.role),
    };
    const nextSession = {
      token: data.token,
      expiresAtUtc: data.expiresAtUtc,
      user: normalizedUser,
    };
    localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(nextSession));
    setSession(nextSession);
    setSessionNotice(null);
    return nextSession;
  }, []);

  const logout = useCallback(() => {
    clearSession(null);
  }, [clearSession]);

  useEffect(() => {
    setUnauthorizedHandler(() => {
      clearSession("sessionExpired");
    });
    return () => setUnauthorizedHandler(null);
  }, [clearSession]);

  // Sync logout/login across browser tabs
  useEffect(() => {
    const onStorage = (e) => {
      if (e.key === AUTH_STORAGE_KEY) {
        setSession(readSession());
      }
    };
    window.addEventListener("storage", onStorage);
    return () => window.removeEventListener("storage", onStorage);
  }, []);

  // Verify token once on startup
  useEffect(() => {
    let active = true;
    if (!session?.token) {
      setIsBootstrapping(false);
      return;
    }

    httpClient
      .get(ENDPOINTS.auth.me)
      .then(({ data }) => {
        if (!active) return;
        const userPayload = data?.user ?? data;
        const roleId = normalizeRole(userPayload?.role ?? session.user?.roleId);
        setSession((prev) => {
          if (!prev) return prev;
          const updated = {
            ...prev,
            user: { ...prev.user, ...userPayload, roleId },
          };
          localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(updated));
          return updated;
        });
      })
      .catch(() => {
        if (!active) return;
      })
      .finally(() => {
        if (active) setIsBootstrapping(false);
      });

    return () => {
      active = false;
    };
  }, []);

  const user = session?.user ?? null;
  const roleId = user?.roleId ?? normalizeRole(user?.role);

  const value = useMemo(
    () => ({
      token: session?.token ?? null,
      expiresAtUtc: session?.expiresAtUtc ?? null,
      user,
      roleId,
      isAuthenticated: Boolean(session?.token),
      isBootstrapping,
      sessionNotice,
      login,
      logout,
    }),
    [session, user, roleId, isBootstrapping, sessionNotice, login, logout],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("useAuth must be used within AuthProvider");
  return ctx;
}
