# 🦷 Dental Clinic Booking System

A web application for booking dental appointments. Patients book **without an account**, while clinic staff manage schedules, leaves, and appointments through role-based dashboards.

> Internship project at **Javna** · Target delivery: **31 Dec 2026**

---

## 🔗 Links

| What | Link |
|---|---|
| Live demo | _TBD_ |
| API docs (Swagger) | _TBD_ |
| Design / ERD | _TBD_ |
| Project board | _TBD_ |

---

## 🧰 Tech Stack

| Layer | Technology |
|---|---|
| Frontend | React (responsive, mobile-friendly) |
| Backend | ASP.NET Core Web API |
| ORM | Entity Framework Core, **Database First** (`Scaffold-DbContext`) |
| Database | SQL Server |
| Auth | JWT (staff only) + role-based authorization |
| Background jobs | ASP.NET `BackgroundService` (expire unconfirmed bookings) |
| Deployment | _TBD (IIS / server provided by the company)_ |

---

## ✨ Core Idea

The strong logic of the project:

1. **Availability engine**: working hours − breaks − time off − existing appointments, split by service duration.
2. **Conflict prevention**: transaction + locking, plus a unique index as a safety net (handles simultaneous bookings).
3. **Temporary booking with expiry**: appointments start as `Pending` and expire automatically if not confirmed.
4. **WhatsApp confirmation**: prefilled `wa.me` message with a booking code; the receptionist confirms manually.

---

## 👥 Roles

| Role | Account? | Responsibilities |
|---|:-:|---|
| **Patient** | ❌ | Picks service, doctor, date, and slot; enters name and phone; confirms via WhatsApp; views or cancels their appointment via a private link |
| **Receptionist** | ✅ | Views all schedules, confirms bookings, books on behalf of patients, cancels or moves appointments, marks Check-in / No-show, sends reminders |
| **Doctor** | ✅ | Views own schedule only, sees patient info and history, marks Completed, writes visit notes |
| **Admin** | ✅ | Manages users, doctors, services, working hours, time off, clinic settings, and reports |

---

## 🔄 Appointment Lifecycle

```
Pending ──► Confirmed ──► CheckedIn ──► Completed
   │            │
   │            ├──► Cancelled
   │            └──► NoShow
   └──► Expired (auto, confirmation timeout)
```

Final states (`Completed`, `Cancelled`, `NoShow`, `Expired`) cannot change.

---

## 🗄️ Database (planned tables)

`Roles` · `Users` · `Doctors` · `Services` · `DoctorServices` · `DoctorSchedules` · `DoctorTimeOff` · `Patients` · `Appointments` · `ClinicSettings` · `AppointmentStatusHistory`

---

## 🔌 Main API Endpoints (planned)

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/availability` | Available slots for doctor + service + date |
| GET | `/api/calendar` | Available / unavailable days for a month |
| POST | `/api/appointments` | Create a booking (with conflict check) |
| GET | `/api/appointments/public/{token}` | Patient views their appointment |
| PATCH | `/api/appointments/{id}/confirm` | Confirm (staff) |
| PATCH | `/api/appointments/{id}/cancel` | Cancel |
| PATCH | `/api/appointments/{id}/complete` | Complete + notes (doctor) |
| CRUD | `/api/admin/*` | Doctors, services, schedules, time off, settings |

---

## 📁 Repository Structure

```
dental-clinic/
├── backend/            # ASP.NET Core Web API
│   ├── Controllers/
│   ├── Models/         # Scaffolded from the DB (do not edit by hand)
│   ├── Services/       # Business logic (availability, booking rules)
│   ├── BackgroundJobs/
│   └── Program.cs
├── frontend/           # React app
│   └── src/
├── database/
│   ├── 01_schema.sql
│   ├── 02_seed.sql
│   └── README.md
├── docs/               # Requirements, ERD, diagrams, decisions
└── README.md
```

---

## 🚀 Getting Started

### Prerequisites
- .NET SDK (version _TBD_)
- Node.js (LTS)
- SQL Server (local or remote)

### 1. Database
```bash
# Run in SQL Server Management Studio or sqlcmd
database/01_schema.sql
database/02_seed.sql
```

### 2. Backend
```bash
cd backend
# set the connection string in appsettings.Development.json
dotnet restore
dotnet run
```

Re-scaffold the models after any DB change:
```bash
dotnet ef dbcontext scaffold "<connection-string>" Microsoft.EntityFrameworkCore.SqlServer -o Models --force
```
> Keep custom code in `partial` classes so `--force` never overwrites it.

### 3. Frontend
```bash
cd frontend
npm install
npm start
```

---

## 🗺️ Roadmap

- [x] Idea and scope
- [x] Roles, permissions, and events analysis
- [ ] Final requirements document
- [ ] Database design and SQL script
- [ ] Backend: Auth, availability, booking, statuses
- [ ] Backend: Admin (schedules, time off, services)
- [ ] Frontend: Booking flow
- [ ] Frontend: Reception, Doctor, and Admin dashboards
- [ ] Seed data and testing
- [ ] Deployment (by 31 Dec 2026)

### Future ideas (out of scope for v1)
- Automatic WhatsApp messages (WhatsApp Business API)
- Patient follow-up appointments booked by the doctor
- Multi-period working hours per day
- Reports and analytics dashboard

---

## 📌 Key Decisions

- Patients are **data, not users** (name + normalized phone).
- Confirmation is **manual** by the receptionist.
- Only the **Admin** defines working hours and time off.
- Time off that conflicts with bookings flags them as `NeedsReschedule`.
- No appointment editing: **cancel and rebook**.
- Spam protection: per-phone limit, rate limiting, and auto-expiry.

---

## 📄 License

Internal training project. _TBD_
