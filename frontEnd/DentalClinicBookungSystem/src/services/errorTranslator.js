import i18n from "../i18n";

export function translateApiError(error) {
  const code = error?.code;
  if (code) {
    const key = `errors.codes.${code}`;
    if (i18n.exists(key)) {
      return i18n.t(key);
    }
  }
  if (error?.status === 403) return i18n.t("errors.forbidden");
  if (error?.status === 401) return i18n.t("errors.sessionExpired");
  return i18n.t("errors.generic");
}
