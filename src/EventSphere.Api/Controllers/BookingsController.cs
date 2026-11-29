using System.Security.Claims;
using EventSphere.Api.Data;
using EventSphere.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookingsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("{eventId}")]
    public async Task<IActionResult> BookEvent(int eventId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var ev = await _context.Events
            .Include(e => e.Bookings)
            .FirstOrDefaultAsync(e => e.Id == eventId);

        if (ev == null) return NotFound("Event not found.");
        if (ev.Status != "Published") return BadRequest("Cannot book an unpublished or cancelled event.");

        // Duplicate registration check
        var existing = ev.Bookings.FirstOrDefault(b => b.UserId == userId && b.Status != "Cancelled");
        if (existing != null)
            return BadRequest("You have already registered for this event.");

        // Capacity control + Waitlist support
        var confirmedCount = ev.Bookings.Count(b => b.Status == "Confirmed");
        var status = confirmedCount < ev.Capacity ? "Confirmed" : "Waitlisted";

        var booking = new Booking
        {
            EventId = eventId,
            UserId = userId,
            Status = status
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return Ok(new { message = $"Booking {status}.", booking.Id, booking.Status });
    }

    [HttpDelete("{bookingId}")]
    public async Task<IActionResult> CancelBooking(int bookingId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role);

        var booking = await _context.Bookings.FindAsync(bookingId);
        if (booking == null) return NotFound("Booking not found.");

        if (booking.UserId != userId && role != "SuperAdmin" && role != "EventOrganiser")
            return Forbid();

        var wasConfirmed = booking.Status == "Confirmed";
        booking.Status = "Cancelled";

        // Agar confirmed seat khali hui hai, toh pehle waitlisted user ko promote karo
        if (wasConfirmed)
        {
            var nextWaitlisted = await _context.Bookings
                .Where(b => b.EventId == booking.EventId && b.Status == "Waitlisted")
                .OrderBy(b => b.BookingDate)
                .FirstOrDefaultAsync();

            if (nextWaitlisted != null)
                nextWaitlisted.Status = "Confirmed";
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Booking cancelled successfully." });
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyBookings()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var bookings = await _context.Bookings
            .Include(b => b.Event)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.BookingDate)
            .Select(b => new
            {
                b.Id,
                b.EventId,
                EventTitle = b.Event!.Title,
                EventDate = b.Event.EventDate,
                Location = b.Event.Location,
                b.BookingDate,
                b.Status
            })
            .ToListAsync();

        return Ok(bookings);
    }

    [Authorize(Roles = "EventOrganiser,SuperAdmin")]
    [HttpGet("event/{eventId}")]
    public async Task<IActionResult> GetEventBookings(int eventId)
    {
        var bookings = await _context.Bookings
            .Include(b => b.User)
            .Where(b => b.EventId == eventId)
            .Select(b => new
            {
                b.Id,
                ParticipantName = b.User!.FullName,
                ParticipantEmail = b.User.Email,
                b.BookingDate,
                b.Status
            })
            .ToListAsync();

        return Ok(bookings);
    }
}