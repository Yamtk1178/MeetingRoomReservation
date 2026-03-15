namespace MeetingRoomReservation.Models;

/// <summary>
/// Represents a reservation for a room within a time range.
/// </summary>
public class Reservation
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation (for display; not persisted in DB in Phase 1)
    public string? RoomName { get; set; }
    public string? UserDisplayName { get; set; }
}
