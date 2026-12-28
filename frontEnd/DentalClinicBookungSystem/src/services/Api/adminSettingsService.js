// src/services/api/adminSettingsService.js
import { httpClient } from "./httpClient";
import { ENDPOINTS } from "../../config/endpoints";

export const adminSettingsService = {
  getSettings: () =>
    httpClient.get(ENDPOINTS.admin.settings).then((r) => r.data),
  updateSettings: (payload) =>
    httpClient.put(ENDPOINTS.admin.settings, payload).then((r) => r.data),
};
