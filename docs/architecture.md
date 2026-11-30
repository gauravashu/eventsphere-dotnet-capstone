# EventSphere — Architecture & Design Notes

## 1. Layered Architecture
- **Presentation Layer (`wwwroot/index.html` & `Controllers/`):** RESTful JSON APIs consumed by a role-aware Single Page Application.
- **Service Layer (`Services/TokenService.cs`):** Encapsulates JWT token generation and claim mapping.
- **Data Access Layer (`Data/AppDbContext.cs` & `Models/`):** Entity Framework Core ORM with automatic startup migrations (`db.Database.Migrate()`).

## 2. Security & Authentication Flow
1. Passwords are salted and hashed using **BCrypt (`BCrypt.Net-Next`)** before persistence.
2. On `/api/auth/login`, the API validates credentials and issues a signed **HMAC-SHA256 JWT** containing `NameIdentifier`, `Name`, `Email`, and `Role` claims.
3. Protected endpoints enforce authorization via `[Authorize]` and `[Authorize(Roles = "...")]` attributes.
4. Production secrets (`Jwt:Key` and database paths) are injected via Azure App Service Environment Variables rather than hardcoded in source control.

## 3. Booking & Capacity Logic
- **Duplicate Check:** Queries active (`Status != "Cancelled"`) bookings for `(UserId, EventId)` before creating a new entry.
- **Capacity & Waitlist:** Compares `Confirmed` booking count against `Event.Capacity`. If full, the booking is saved as `Waitlisted`.
- **Auto-Promotion:** Cancelling a `Confirmed` booking automatically promotes the earliest `Waitlisted` booking (`OrderBy(b => b.BookingDate)`) to `Confirmed`.
