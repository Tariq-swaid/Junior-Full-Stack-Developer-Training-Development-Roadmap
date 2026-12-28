import { httpClient } from "./httpClient";
import { ENDPOINTS } from "../../config/endpoints";

export const adminCatalogService = {
  getServices: () =>
    httpClient.get(ENDPOINTS.admin.services).then((r) => r.data),
  createService: (payload) =>
    httpClient.post(ENDPOINTS.admin.services, payload).then((r) => r.data),
  updateService: (id, payload) =>
    httpClient
      .put(ENDPOINTS.admin.serviceById(id), payload)
      .then((r) => r.data),
  setServiceActive: (id, isActive) =>
    httpClient
      .post(ENDPOINTS.admin.serviceActive(id), { isActive })
      .then((r) => r.data),

  getDoctors: () => httpClient.get(ENDPOINTS.admin.doctors).then((r) => r.data),
  createDoctor: (payload) =>
    httpClient.post(ENDPOINTS.admin.doctors, payload).then((r) => r.data),
  updateDoctor: (id, payload) =>
    httpClient.put(ENDPOINTS.admin.doctorById(id), payload).then((r) => r.data),
  setDoctorActive: (id, isActive) =>
    httpClient
      .post(ENDPOINTS.admin.doctorActive(id), { isActive })
      .then((r) => r.data),
  setDoctorServices: (id, serviceIds) =>
    httpClient
      .put(ENDPOINTS.admin.doctorServices(id), { serviceIds })
      .then((r) => r.data),
  getDoctorSchedule: (id) =>
    httpClient.get(ENDPOINTS.admin.doctorSchedule(id)).then((r) => r.data),
  saveDoctorSchedule: (id, days) =>
    httpClient
      .put(ENDPOINTS.admin.doctorSchedule(id), { days })
      .then((r) => r.data),
};
