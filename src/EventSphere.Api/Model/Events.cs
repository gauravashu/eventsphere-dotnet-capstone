namespace EventSphere.Api.Models;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = "Conference"; // Conference, Workshop, Webinar, Hackathon, Cultural
    public string Location { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public int Capacity { get; set; }
    public string Status { get; set; } = "Draft"; // Draft, Published, Cancelled
    public int OrganiserId { get; set; }
    public User? Organiser { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}