function pad2(n) {
  return String(n).padStart(2, "0");
}

/**
 * Formats a Date (or local string) as Amman local ISO without 'Z'
 * Example: 2027-01-03T10:00:00
 */
export function toAmmanLocalIso(input) {
  if (!input) return "";
  if (
    typeof input === "string" &&
    !input.endsWith("Z") &&
    input.includes("T")
  ) {
    return input.slice(0, 19);
  }
  const date = input instanceof Date ? input : new Date(input);
  if (Number.isNaN(date.getTime())) return "";

  const parts = new Intl.DateTimeFormat("en-CA", {
    timeZone: "Asia/Amman",
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
    hour: "2-digit",
    minute: "2-digit",
    second: "2-digit",
    hour12: false,
  }).formatToParts(date);

  const map = Object.fromEntries(parts.map((p) => [p.type, p.value]));
  return `${map.year}-${map.month}-${map.day}T${map.hour}:${map.minute}:${map.second}`;
}

export function toTimeOnlyApi(timeStr) {
  if (!timeStr) return null;
  const clean = timeStr.replace("Z", "").trim();
  if (/^\d{2}:\d{2}:\d{2}$/.test(clean)) return clean;
  if (/^\d{2}:\d{2}$/.test(clean)) return `${clean}:00`;
  return clean;
}

export function formatDisplayDateTime(value, locale = "en") {
  if (!value) return "—";
  const raw = typeof value === "string" ? value.replace(/Z$/, "") : value;
  const date = raw instanceof Date ? raw : new Date(raw);
  if (Number.isNaN(date.getTime())) return String(value);

  const tag = locale === "ar" ? "ar-JO-u-nu-latn" : "en-GB";
  return new Intl.DateTimeFormat(tag, {
    year: "numeric",
    month: "short",
    day: "2-digit",
    hour: "2-digit",
    minute: "2-digit",
    hour12: false,
  }).format(date);
}

export function formatDateParam(year, month, day) {
  return `${year}-${pad2(month)}-${pad2(day)}`;
}
