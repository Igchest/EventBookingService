namespace EventBookingService.Dtos;

public record EventResponse(
    Guid Id,
    string Title,
    string? DesDescription,
    DateTime StartAt,
    DateTime EndAt);
    

