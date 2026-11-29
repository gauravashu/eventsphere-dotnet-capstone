using System.Security.Claims;
using EventSphere.Api.Data;
using EventSphere.Api.DTOs;
using EventSphere.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly AppDbContext _context;

    public EventsController(AppDbContext context)
    {
        _context = context;
    }

    // Sab log published events dekh sakte hain; Admin/Organiser saare events dekh sakte hain
    [HttpGet]
    public async Task<IActionResult> GetEvents([FromQuery] bool includeAll = false)
    {
        var query = _context.Events.Include(e => e.Bookings).AsQueryable();

        if (!includeAll)
            query = query.Where(e => e.Status == "Published");

        var events = await query
            .OrderBy(e => e.EventDate)
            .Select(e => new
            {
                e.Id,
                e.Title,
                e.Description,
                e.Category,
                e.Location,
                e.EventDate,
                e.Capacity,
                BookedSeats = e.Bookings.Count(b => b.Status == "Confirmed"),
                AvailableSeats = e.Capacity - e.Bookings.Count(b => b.Status == "Confirmed"),
                e.Status,
                e.OrganiserId
            })
            .ToListAsync();

        return Ok(events);
    }

    [Authorize(Roles = "EventOrganiser,SuperAdmin")]
    [HttpPost]
    public async Task<IActionResult> CreateEvent(CreateEventDto dto)
    {
        if (dto.Capacity <= 0)
            return BadRequest("Capacity must be greater than 0.");

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var ev = new Event
        {
            Title = dto.Title,
            Description = dto.Description,
            Category = dto.Category,
            Location = dto.Location,
            EventDate = dto.EventDate,
            Capacity = dto.Capacity,
            Status = "Draft",
            OrganiserId = userId
        };

        _context.Events.Add(ev);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEvents), new { id = ev.Id }, ev);
    }

    [Authorize(Roles = "EventOrganiser,SuperAdmin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEvent(int id, UpdateEventDto dto)
    {
        var ev = await _context.Events.FindAsync(id);
        if (ev == null) return NotFound("Event not found.");

        ev.Title = dto.Title;
        ev.Description = dto.Description;
        ev.Category = dto.Category;
        ev.Location = dto.Location;
        ev.EventDate = dto.EventDate;
        ev.Capacity = dto.Capacity;
        ev.Status = dto.Status;

        await _context.SaveChangesAsync();
        return Ok(ev);
    }

    [Authorize(Roles = "EventOrganiser,SuperAdmin")]
    [HttpPatch("{id}/publish")]
    public async Task<IActionResult> PublishEvent(int id)
    {
        var ev = await _context.Events.FindAsync(id);
        if (ev == null) return NotFound("Event not found.");

        ev.Status = "Published";
        await _context.SaveChangesAsync();
        return Ok(new { message = "Event published successfully.", ev.Id, ev.Status });
    }

    [Authorize(Roles = "EventOrganiser,SuperAdmin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        var ev = await _context.Events.FindAsync(id);
        if (ev == null) return NotFound("Event not found.");

        _context.Events.Remove(ev);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Event deleted." });
    }
}