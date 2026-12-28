// src/services/api/adminStaffService.js
import { httpClient } from "./httpClient";
import { ENDPOINTS } from "../../config/endpoints";

export const adminStaffService = {
  getStaff: () => httpClient.get(ENDPOINTS.admin.staff).then((r) => r.data),
  createStaff: (payload) =>
    httpClient.post(ENDPOINTS.admin.staff, payload).then((r) => r.data),
  setStaffActive: (id, isActive) =>
    httpClient
      .post(ENDPOINTS.admin.staffActive(id), { isActive })
      .then((r) => r.data),
};
