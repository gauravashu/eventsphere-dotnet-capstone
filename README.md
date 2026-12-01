# EventSphere — Enterprise Event Management System

**EventSphere** is a full-stack role-based Event Management System built with **ASP.NET Core Web API (.NET)**, **Entity Framework Core (SQLite)**, **JWT Authentication**, and a **Role-Based Single Page Application (SPA)** for **XYZ Events Pvt Ltd**.

**Live Azure App:** https://eventsphere-ashish-2026-h2drg8hxhvc7d2ct.centralindia-01.azurewebsites.net

## Business Problem Solved
Replaces manual Excel, email, and Teams event tracking with a centralized platform providing:
- **Duplicate Registration Prevention**
- **Real-Time Seat Capacity Control & Automatic Waitlist Promotion**
- **Role-Based Access Control (RBAC)** via JWT tokens
- **Live Occupancy & Attendance Reporting Dashboard**

## Roles & Demo Credentials

| Role | Email | Password | Capabilities |
| :--- | :--- | :--- | :--- |
| **Super Admin** | `admin@xyzevents.com` | `Admin@123` | Manage users, oversee all events, view system KPIs & reports |
| **Event Organiser** | `organiser@xyzevents.com` | `Org@123` | Create, edit, publish, delete events, view participant rosters & occupancy |
| **Participant** | `user@xyzevents.com` | `User@123` | Browse published events, register/join waitlist, cancel bookings, view history |

## Repository Structure

- `.github/workflows/ci.yml` — GitHub Actions CI pipeline (restore, build, test, publish)
- `docs/architecture.md` — System architecture, auth flow, and design decisions
- `src/EventSphere.Api/` — ASP.NET Core Web API + Static Frontend SPA (`wwwroot`)
- `tests/EventSphere.Tests/` — xUnit unit tests (capacity, waitlist, duplicate checks)
- `EventSphere.slnx` — .NET Solution file

## Local Setup & Execution

1. Clone the repository: `git clone https://github.com/gauravashu/eventsphere-dotnet-capstone.git`
2. Build & Test: `dotnet build && dotnet test`
3. Run Application: `dotnet run --project src/EventSphere.Api`
4. Open `http://localhost:5292` in your browser (database migrations and demo accounts are seeded automatically).

## CI/CD & Cloud Deployment
- **CI Pipeline:** Configured in `.github/workflows/ci.yml` to automatically restore, build (`Release`), run `xUnit` tests, and publish artifacts on every push or pull request to `main` and `develop`.
- **Cloud Hosting:** Deployed on **Microsoft Azure App Service (Linux, Free F1 Tier)** with environment variables (`Jwt__Key`, `ConnectionStrings__DefaultConnection`) configured in Azure App Settings and a `/health` monitoring endpoint.
