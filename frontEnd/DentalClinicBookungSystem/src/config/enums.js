export const APPOINTMENT_STATUS = Object.freeze({
  Pending: 0,
  Confirmed: 1,
  CheckedIn: 2,
  Completed: 3,
  Cancelled: 4,
  NoShow: 5,
  Expired: 6,
});

export const APPOINTMENT_STATUS_KEY = Object.freeze({
  [APPOINTMENT_STATUS.Pending]: "pending",
  [APPOINTMENT_STATUS.Confirmed]: "confirmed",
  [APPOINTMENT_STATUS.CheckedIn]: "checkedIn",
  [APPOINTMENT_STATUS.Completed]: "completed",
  [APPOINTMENT_STATUS.Cancelled]: "cancelled",
  [APPOINTMENT_STATUS.NoShow]: "noShow",
  [APPOINTMENT_STATUS.Expired]: "expired",
});

export const ROLE_TYPE = Object.freeze({
  Admin: 1,
  Receptionist: 2,
  Doctor: 3,
});

const ROLE_NAME_TO_ID = Object.freeze({
  admin: ROLE_TYPE.Admin,
  receptionist: ROLE_TYPE.Receptionist,
  doctor: ROLE_TYPE.Doctor,
  1: ROLE_TYPE.Admin,
  2: ROLE_TYPE.Receptionist,
  3: ROLE_TYPE.Doctor,
});

export const DAY_STATUS = Object.freeze({
  Available: 0,
  Full: 1,
  Closed: 2,
  TimeOff: 3,
});

function normalizeEnumValue(enumObj, value, fallback) {
  if (typeof value === "number") {
    return Object.values(enumObj).includes(value) ? value : fallback;
  }
  if (typeof value === "string") {
    const trimmed = value.trim().toLowerCase();
    if (!trimmed) return fallback;

    const matchedKey = Object.keys(enumObj).find(
      (k) => k.toLowerCase() === trimmed,
    );
    if (matchedKey) return enumObj[matchedKey];

    const numeric = Number(trimmed);
    if (!Number.isNaN(numeric) && Object.values(enumObj).includes(numeric)) {
      return numeric;
    }
  }
  return fallback;
}

export function normalizeRole(role) {
  if (typeof role === "number") {
    return Object.values(ROLE_TYPE).includes(role) ? role : null;
  }
  if (typeof role === "string") {
    return ROLE_NAME_TO_ID[role.trim().toLowerCase()] ?? null;
  }
  return null;
}

export function getRoleKey(role) {
  const id = normalizeRole(role);
  if (id === ROLE_TYPE.Admin) return "admin";
  if (id === ROLE_TYPE.Receptionist) return "receptionist";
  if (id === ROLE_TYPE.Doctor) return "doctor";
  return "unknown";
}

export function normalizeAppointmentStatus(status) {
  return normalizeEnumValue(
    APPOINTMENT_STATUS,
    status,
    APPOINTMENT_STATUS.Pending,
  );
}

export function normalizeDayStatus(status) {
  return normalizeEnumValue(DAY_STATUS, status, DAY_STATUS.Available);
}
