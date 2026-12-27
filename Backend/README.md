# Backend (ASP.NET Core Web API)

The server side of the Dental Clinic Booking System.
It exposes a REST API used by the React frontend.

**Stack:** ASP.NET Core · Entity Framework Core (Database First) · SQL Server · JWT

---

## How the code is organized

Clean Architecture: four projects, and each one only knows the ones below it.

```
Clinic.Api             →  HTTP: controllers, login check, rate limiting, error format
Clinic.Infrastructure  →  Technical parts: database, JWT, password hashing, background job
Clinic.Application     →  The business rules (booking, availability, admin actions)
Clinic.Domain          →  Entities, enums, and simple rules (e.g. allowed status changes)
```

A simple way to remember it:

| If the code is about... | It lives in... |
|---|---|
| a business rule ("max 2 bookings per phone") | `Application` |
| a technology (SQL, JWT, BCrypt) | `Infrastructure` |
| an HTTP request or response | `Api` |
| the shape of the data | `Domain` |

Controllers contain no business logic. They only call a service and turn the result into an HTTP response.

---

## Run it

1. **Database:** run `database/01_schema.sql`, then `database/02_seed.sql` in SQL Server.
2. **Settings:** in `src/Clinic.Api/appsettings.json` set the connection string
   (`ConnectionStrings:DefaultConnection`).
3. **Start:**
   ```bash
   dotnet run --project src/Clinic.Api
   ```
4. **Try it:** open `src/Clinic.Api/Clinic.Api.http` in Visual Studio and send the requests.
5. **Tests:** `dotnet test`

### Settings you may change (`appsettings.json`)

| Setting | Meaning |
|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server connection |
| `Jwt:Key` | Secret used to sign login tokens (32+ characters). **Never commit a real one.** In production set the environment variable `Jwt__Key` |
| `Cors:AllowedOrigins` | Frontend addresses allowed to call the API |
| `RateLimiting:*` | Requests per minute for booking, reading, and login |
| `Jobs:ExpirePendingIntervalSeconds` | How often unconfirmed bookings are cleaned up |

### Demo accounts (from the seed script)

Password for all of them: `Clinic@123` (change it before going live).

| Role | Email |
|---|---|
| Admin | `admin@clinic.local` |
| Receptionist | `reception@clinic.local` |
| Doctor | `layla@clinic.local`, `omar@clinic.local`, `rana@clinic.local` |

---

## What the API offers

### Public (no login): for patients

| Endpoint | Purpose |
|---|---|
| `GET /api/public/services` | List services |
| `GET /api/public/doctors` | List doctors |
| `GET /api/public/availability/calendar` | Status of each day in a month |
| `GET /api/public/availability/slots` | Free times in a day |
| `POST /api/public/appointments` | Book an appointment |
| `GET /api/public/appointments/{token}` | The patient's private appointment page |
| `POST /api/public/appointments/{token}/cancel` | Cancel |

### Staff (login required)

| Endpoint | Who |
|---|---|
| `POST /api/auth/login`, `GET /api/auth/me` | Everyone |
| `GET /api/staff/appointments` | Reception, Admin (all) · Doctor (own only) |
| `GET /api/staff/appointments/search` | Reception, Admin |
| `GET /api/staff/appointments/needs-reschedule` | Reception, Admin |
| `POST /api/staff/appointments` | Reception, Admin (book by phone) |
| `POST /api/staff/appointments/{id}/status` | Confirm, check in, cancel, no-show (Reception) · complete (Doctor) |
| `GET /api/staff/patients/{id}/visits` | Doctor (own visits), Admin |

### Admin only (`/api/admin/...`)

Services · Doctors (and their services) · Weekly working hours · Time off and clinic closures · Staff accounts · Clinic settings.

---

## The main ideas

**1. Available times are calculated, not stored.**
Working hours − break − time off − existing appointments, cut into slots of the service length.
The same calculation is used to show times and to validate a booking, so they never disagree.

**2. No double booking.**
All changes for the same doctor on the same day wait for each other (a database lock), and a unique index is a second safety net.
Tested with 12 requests at the same moment for one slot: exactly one succeeds.

**3. Patients have no account.**
A patient is identified by phone number. Each booking gets a private link token and a short code (sent in the WhatsApp message).

**4. Appointment lifecycle**

```
Pending ──► Confirmed ──► CheckedIn ──► Completed
   │            ├──► Cancelled
   │            └──► NoShow
   ├──► Cancelled
   └──► Expired   (not confirmed in time; set automatically)
```
Public bookings start as `Pending` and expire if the reception does not confirm them (default 120 minutes). Bookings made by the reception start as `Confirmed`.

**5. Admin changes keep appointments consistent.**
Adding time off, changing hours, or disabling a doctor automatically marks the affected appointments as `NeedsReschedule`. Reception sees them in one list.

**6. Roles**

| Role | Can |
|---|---|
| Receptionist | Manage the day's appointments (cannot see medical notes) |
| Doctor | See own appointments, complete visits, write notes |
| Admin | Everything, plus manage hours, leave, services, accounts, settings |

---

## Good to know

- **Time:** everything is the clinic's **local time** (Amman). Send dates **without** a time zone: `2027-01-03T10:00:00` (no `Z`).
- **Errors** always look like this, and `code` is stable so the frontend can translate it:
  ```json
  { "status": 409, "title": "This time is no longer available...", "code": "Appointment.SlotTaken" }
  ```
- **Business rules (editable by Admin):** confirmation window 120 min · cancel up to 2 h before · max 2 upcoming bookings per phone · 15-minute slot step · book at least 60 min ahead · up to 60 days ahead.
- **Background job:** `ExpirePendingAppointmentsJob` runs with the app and frees expired bookings. If the app is stopped, bookings stay correct anyway (an expired booking never blocks a time).

### Known limits (future work)

- A login token stays valid for 8 hours even if the account is disabled.
- No "reset password" screen yet; the admin sets the password when creating an account.
- No reports.
- Automatic WhatsApp sending is not included; the confirmation uses a `wa.me` link and the reception confirms by hand.

---

## Folder map

```
src/
├── Clinic.Domain/          Entities (generated from the database), enums, status rules
├── Clinic.Application/     Availability, Appointments, Admin, Auth, Settings, Catalog
├── Clinic.Infrastructure/  AppDbContext, JWT, BCrypt, transaction lock, background job
└── Clinic.Api/             Controllers, Program.cs, appsettings, Clinic.Api.http
tests/
└── Clinic.Application.Tests/   Unit tests for the business rules
```

Entities and `AppDbContext` are **generated** by `dotnet ef dbcontext scaffold` (see the root README). Never edit the generated files. Put extra code in `partial` classes.
