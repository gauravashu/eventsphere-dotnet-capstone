using EventSphere.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,EventOrganiser")]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboardReport()
    {
        var totalEvents = await _context.Events.CountAsync();
        var publishedEvents = await _context.Events.CountAsync(e => e.Status == "Published");
        var totalUsers = await _context.Users.CountAsync();
        var totalConfirmedBookings = await _context.Bookings.CountAsync(b => b.Status == "Confirmed");
        var totalWaitlisted = await _context.Bookings.CountAsync(b => b.Status == "Waitlisted");

        var eventStats = await _context.Events
            .Include(e => e.Bookings)
            .Select(e => new
            {
                e.Id,
                e.Title,
                e.Category,
                e.Status,
                e.Capacity,
                Confirmed = e.Bookings.Count(b => b.Status == "Confirmed"),
                Waitlisted = e.Bookings.Count(b => b.Status == "Waitlisted"),
                OccupancyPercent = e.Capacity > 0
                    ? Math.Round((double)e.Bookings.Count(b => b.Status == "Confirmed") / e.Capacity * 100, 1)
                    : 0
            })
            .ToListAsync();

        return Ok(new
        {
            totalEvents,
            publishedEvents,
            totalUsers,
            totalConfirmedBookings,
            totalWaitlisted,
            eventStats
        });
    }
}
