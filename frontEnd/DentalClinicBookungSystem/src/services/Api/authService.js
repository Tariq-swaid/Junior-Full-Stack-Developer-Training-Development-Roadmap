import { httpClient } from "./httpClient";
import { ENDPOINTS } from "../../config/endpoints";

export const authService = {
  login: (payload) =>
    httpClient.post(ENDPOINTS.auth.login, payload).then((r) => r.data),
  me: () => httpClient.get(ENDPOINTS.auth.me).then((r) => r.data),
};
