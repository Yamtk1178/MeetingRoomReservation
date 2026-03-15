using MeetingRoomReservation.Models;

namespace MeetingRoomReservation.Services;

/// <summary>
/// Business logic for reservations: create, search, and prevent double booking.
/// </summary>
public class ReservationService
{
    private readonly List<Reservation> _reservations = new();
    private readonly RoomService _roomService;
    private readonly AuthService _authService;
    private int _nextId = 1;

    public ReservationService(RoomService roomService, AuthService authService)
    {
        _roomService = roomService;
        _authService = authService;
    }

    public IReadOnlyList<Reservation> GetAllReservations()
    {
        return EnrichReservations(_reservations).ToList().AsReadOnly();
    }

    /// <summary>
    /// Get reservations filtered by optional date and/or room.
    /// </summary>
    public IReadOnlyList<Reservation> SearchReservations(DateTime? onDate, int? roomId, int? userId = null)
    {
        var query = _reservations.AsEnumerable();

        if (userId.HasValue)
            query = query.Where(r => r.UserId == userId.Value);

        if (onDate.HasValue)
        {
            var date = onDate.Value.Date;
            query = query.Where(r => r.StartTime.Date <= date && r.EndTime.Date >= date);
        }

        if (roomId.HasValue)
            query = query.Where(r => r.RoomId == roomId.Value);

        return EnrichReservations(query.OrderBy(r => r.StartTime).ToList()).ToList().AsReadOnly();
    }

    /// <summary>
    /// Check if the time range overlaps with any existing reservation for the same room.
    /// Exclude reservationId when editing (pass null when creating).
    /// </summary>
    public bool HasOverlap(int roomId, DateTime start, DateTime end, int? excludeReservationId = null)
    {
        return _reservations.Any(r =>
            r.RoomId == roomId &&
            (excludeReservationId == null || r.Id != excludeReservationId) &&
            start < r.EndTime &&
            end > r.StartTime);
    }

    public (bool Success, string Message) CreateReservation(
        int roomId,
        int userId,
        string title,
        DateTime startTime,
        DateTime endTime,
        string? description,
        out Reservation? created)
    {
        created = null;

        if (string.IsNullOrWhiteSpace(title))
            return (false, "Reservation title is required.");
        if (_roomService.GetById(roomId) == null)
            return (false, "Selected room not found.");
        if (endTime <= startTime)
            return (false, "End time must be after start time.");
        if (startTime < DateTime.Now)
            return (false, "Start time cannot be in the past.");

        if (HasOverlap(roomId, startTime, endTime))
            return (false, "This room is already booked for the selected time range (double booking not allowed).");

        var reservation = new Reservation
        {
            Id = _nextId++,
            RoomId = roomId,
            UserId = userId,
            Title = title.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            StartTime = startTime,
            EndTime = endTime,
            CreatedAt = DateTime.Now
        };
        _reservations.Add(reservation);
        created = EnrichReservation(reservation);
        return (true, "Reservation created successfully.");
    }

    public Reservation? GetById(int id)
    {
        var r = _reservations.Find(x => x.Id == id);
        return r == null ? null : EnrichReservation(r);
    }

    private Reservation EnrichReservation(Reservation r)
    {
        var room = _roomService.GetById(r.RoomId);
        var userName = _authService.GetDisplayNameById(r.UserId);
        return new Reservation
        {
            Id = r.Id,
            RoomId = r.RoomId,
            UserId = r.UserId,
            Title = r.Title,
            Description = r.Description,
            StartTime = r.StartTime,
            EndTime = r.EndTime,
            CreatedAt = r.CreatedAt,
            RoomName = room?.Name ?? "?",
            UserDisplayName = userName
        };
    }

    private IEnumerable<Reservation> EnrichReservations(IEnumerable<Reservation> list)
    {
        return list.Select(EnrichReservation);
    }
}
