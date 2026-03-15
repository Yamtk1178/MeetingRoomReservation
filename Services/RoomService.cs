using MeetingRoomReservation.Models;

namespace MeetingRoomReservation.Services;

/// <summary>
/// Business logic for rooms (CRUD) using in-memory List.
/// </summary>
public class RoomService
{
    private readonly List<Room> _rooms = new();
    private int _nextId = 1;

    public IReadOnlyList<Room> GetAllRooms() => _rooms.AsReadOnly();

    public IReadOnlyList<Room> GetActiveRooms() =>
        _rooms.Where(r => r.IsActive).ToList().AsReadOnly();

    public Room? GetById(int id) => _rooms.Find(r => r.Id == id);

    public (bool Success, string Message) AddRoom(string name, int capacity, string? location)
    {
        if (string.IsNullOrWhiteSpace(name))
            return (false, "Room name is required.");
        if (capacity <= 0)
            return (false, "Capacity must be greater than 0.");

        var trimmedName = name.Trim();
        if (_rooms.Exists(r => string.Equals(r.Name, trimmedName, StringComparison.OrdinalIgnoreCase)))
            return (false, "A room with this name already exists.");

        _rooms.Add(new Room
        {
            Id = _nextId++,
            Name = trimmedName,
            Capacity = capacity,
            Location = string.IsNullOrWhiteSpace(location) ? null : location.Trim(),
            IsActive = true
        });
        return (true, "Room added successfully.");
    }

    public (bool Success, string Message) UpdateRoom(int id, string name, int capacity, string? location)
    {
        var room = GetById(id);
        if (room == null)
            return (false, "Room not found.");

        if (string.IsNullOrWhiteSpace(name))
            return (false, "Room name is required.");
        if (capacity <= 0)
            return (false, "Capacity must be greater than 0.");

        var trimmedName = name.Trim();
        var duplicate = _rooms.Find(r => r.Id != id && string.Equals(r.Name, trimmedName, StringComparison.OrdinalIgnoreCase));
        if (duplicate != null)
            return (false, "Another room with this name already exists.");

        room.Name = trimmedName;
        room.Capacity = capacity;
        room.Location = string.IsNullOrWhiteSpace(location) ? null : location.Trim();
        return (true, "Room updated successfully.");
    }

    public (bool Success, string Message) DeleteRoom(int id)
    {
        var room = GetById(id);
        if (room == null)
            return (false, "Room not found.");

        room.IsActive = false;
        return (true, "Room deactivated successfully.");
    }
}
