import { httpClient } from "./httpClient";
import { ENDPOINTS } from "../../config/endpoints";

export const staffAppointmentsService = {
  getAppointments: ({ date, doctorId } = {}) =>
    httpClient
      .get(ENDPOINTS.staff.appointments, {
        params: {
          ...(date ? { date } : {}),
          ...(doctorId ? { doctorId } : {}),
        },
      })
      .then((r) => r.data),

  createPhoneAppointment: (payload) =>
    httpClient.post(ENDPOINTS.staff.appointments, payload).then((r) => r.data),

  searchAppointments: (q) =>
    httpClient
      .get(ENDPOINTS.staff.searchAppointments, { params: { q } })
      .then((r) => r.data),

  getNeedsReschedule: () =>
    httpClient.get(ENDPOINTS.staff.needsReschedule).then((r) => r.data),

  changeStatus: (id, payload) =>
    httpClient
      .post(ENDPOINTS.staff.appointmentStatus(id), payload)
      .then((r) => r.data),

  getPatientVisits: (patientId) =>
    httpClient
      .get(ENDPOINTS.staff.patientVisits(patientId))
      .then((r) => r.data),
};
