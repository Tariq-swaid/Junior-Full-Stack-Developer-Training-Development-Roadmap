import axios from "axios";

const AUTH_STORAGE_KEY = "clinic_auth_session";
const LANG_STORAGE_KEY = "clinic_lang";

let unauthorizedHandler = null;

export function setUnauthorizedHandler(fn) {
  unauthorizedHandler = fn;
}

export function getStoredToken() {
  try {
    const raw = localStorage.getItem(AUTH_STORAGE_KEY);
    if (!raw) return null;
    const parsed = JSON.parse(raw);
    return parsed?.token || null;
  } catch {
    return null;
  }
}

export const httpClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || "https://localhost:7199",
  timeout: 20000,
  headers: {
    "Content-Type": "application/json",
  },
});

httpClient.interceptors.request.use((config) => {
  const token = getStoredToken();
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  const lang = localStorage.getItem(LANG_STORAGE_KEY) || "ar";
  config.headers["Accept-Language"] = lang;
  return config;
});

httpClient.interceptors.response.use(
  (response) => response,
  (error) => {
    const status = error?.response?.status ?? 0;
    const data = error?.response?.data;

    const normalized = {
      status,
      code:
        data?.code || (status === 401 ? "Auth.Unauthorized" : "Network.Error"),
      title: data?.title || error?.message || "Unexpected error",
      raw: data,
    };

    if (status === 401 && typeof unauthorizedHandler === "function") {
      unauthorizedHandler(normalized);
    }

    return Promise.reject(normalized);
  },
);
