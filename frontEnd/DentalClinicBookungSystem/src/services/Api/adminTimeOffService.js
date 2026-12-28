// src/services/api/adminTimeOffService.js
import { httpClient } from "./httpClient";
import { ENDPOINTS } from "../../config/endpoints";

export const adminTimeOffService = {
  getTimeOff: (includePast = false) =>
    httpClient
      .get(ENDPOINTS.admin.timeOff, { params: { includePast } })
      .then((r) => r.data),
  createTimeOff: (payload) =>
    httpClient.post(ENDPOINTS.admin.timeOff, payload).then((r) => r.data),
  deleteTimeOff: (id) =>
    httpClient.delete(ENDPOINTS.admin.timeOffById(id)).then((r) => r.data),
};
