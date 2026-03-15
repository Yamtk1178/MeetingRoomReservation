namespace MeetingRoomReservation.Models;

/// <summary>
/// Represents a user who can log in and make reservations.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = "User";

    public override string ToString() => DisplayName;
}
