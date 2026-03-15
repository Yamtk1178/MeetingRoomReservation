namespace MeetingRoomReservation.Models;

/// <summary>
/// Represents a meeting room that can be reserved.
/// </summary>
public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string? Location { get; set; }
    public bool IsActive { get; set; } = true;

    public override string ToString() => $"{Name} (Capacity: {Capacity})";
}
