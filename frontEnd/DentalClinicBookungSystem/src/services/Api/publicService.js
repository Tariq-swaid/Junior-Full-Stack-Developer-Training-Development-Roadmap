import { httpClient } from "./httpClient";
import { ENDPOINTS } from "../../config/endpoints";

export const publicService = {
  getServices: () =>
    httpClient.get(ENDPOINTS.public.services).then((r) => r.data),

  getDoctors: (serviceId) =>
    httpClient
      .get(ENDPOINTS.public.doctors, {
        params: serviceId ? { serviceId } : undefined,
      })
      .then((r) => r.data),

  getCalendar: ({ doctorId, serviceId, year, month }) =>
    httpClient
      .get(ENDPOINTS.public.calendar, {
        params: { doctorId, serviceId, year, month },
      })
      .then((r) => r.data),

  getSlots: ({ doctorId, serviceId, date }) =>
    httpClient
      .get(ENDPOINTS.public.slots, {
        params: { doctorId, serviceId, date },
      })
      .then((r) => r.data),

  createAppointment: (payload) =>
    httpClient.post(ENDPOINTS.public.appointments, payload).then((r) => r.data),

  getAppointmentByToken: (token) =>
    httpClient
      .get(ENDPOINTS.public.appointmentByToken(token))
      .then((r) => r.data),

  cancelAppointment: (token) =>
    httpClient
      .post(ENDPOINTS.public.cancelAppointment(token))
      .then((r) => r.data),
};
