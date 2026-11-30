using System.Security.Claims;
using EventSphere.Api.Controllers;
using EventSphere.Api.Data;
using EventSphere.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.Tests;

public class BookingTests
{
    private static AppDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static BookingsController CreateControllerWithUser(AppDbContext context, int userId, string role = "Participant")
    {
        var controller = new BookingsController(context);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Role, role)
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
        return controller;
    }

    [Fact]
    public async Task BookEvent_ShouldConfirm_WhenSeatsAreAvailable()
    {
        using var context = GetInMemoryDbContext();
        context.Events.Add(new Event { Id = 1, Title = "Tech Conf", Capacity = 2, Status = "Published", OrganiserId = 10 });
        await context.SaveChangesAsync();

        var controller = CreateControllerWithUser(context, userId: 1);
        var result = await controller.BookEvent(1);

        Assert.IsType<OkObjectResult>(result);
        var booking = await context.Bookings.FirstOrDefaultAsync(b => b.UserId == 1 && b.EventId == 1);
        Assert.NotNull(booking);
        Assert.Equal("Confirmed", booking.Status);
    }

    [Fact]
    public async Task BookEvent_ShouldWaitlist_WhenCapacityIsFull()
    {
        using var context = GetInMemoryDbContext();
        context.Events.Add(new Event { Id = 1, Title = "AI Workshop", Capacity = 1, Status = "Published", OrganiserId = 10 });
        context.Bookings.Add(new Booking { EventId = 1, UserId = 1, Status = "Confirmed" });
        await context.SaveChangesAsync();

        var controller = CreateControllerWithUser(context, userId: 2);
        var result = await controller.BookEvent(1);

        Assert.IsType<OkObjectResult>(result);
        var booking = await context.Bookings.FirstOrDefaultAsync(b => b.UserId == 2);
        Assert.NotNull(booking);
        Assert.Equal("Waitlisted", booking.Status);
    }

    [Fact]
    public async Task BookEvent_ShouldFail_OnDuplicateRegistration()
    {
        using var context = GetInMemoryDbContext();
        context.Events.Add(new Event { Id = 1, Title = "Hackathon", Capacity = 5, Status = "Published", OrganiserId = 10 });
        context.Bookings.Add(new Booking { EventId = 1, UserId = 1, Status = "Confirmed" });
        await context.SaveChangesAsync();

        var controller = CreateControllerWithUser(context, userId: 1);
        var result = await controller.BookEvent(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CancelBooking_ShouldPromoteNextWaitlistedUser()
    {
        using var context = GetInMemoryDbContext();
        context.Events.Add(new Event { Id = 1, Title = "Cloud Summit", Capacity = 1, Status = "Published", OrganiserId = 10 });
        var firstBooking = new Booking { Id = 101, EventId = 1, UserId = 1, Status = "Confirmed", BookingDate = DateTime.UtcNow.AddMinutes(-10) };
        var secondBooking = new Booking { Id = 102, EventId = 1, UserId = 2, Status = "Waitlisted", BookingDate = DateTime.UtcNow };
        context.Bookings.AddRange(firstBooking, secondBooking);
        await context.SaveChangesAsync();

        var controller = CreateControllerWithUser(context, userId: 1);
        var result = await controller.CancelBooking(101);

        Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Cancelled", (await context.Bookings.FindAsync(101))!.Status);
        Assert.Equal("Confirmed", (await context.Bookings.FindAsync(102))!.Status);
    }
}
