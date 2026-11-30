namespace EventSphere.Api.DTOs;

public record CreateEventDto(
    string Title,
    string Description,
    string Category,
    string Location,
    DateTime EventDate,
    int Capacity
);

public record UpdateEventDto(
    string Title,
    string Description,
    string Category,
    string Location,
    DateTime EventDate,
    int Capacity,
    string Status
);
