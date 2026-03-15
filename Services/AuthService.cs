using System.Text.Json;
using MeetingRoomReservation.Models;

namespace MeetingRoomReservation.Services;

/// <summary>
/// Handles authentication and current user state. Users are persisted to Users.json so
/// sign-ups are remembered after logout or app restart.
/// </summary>
public class AuthService
{
    private const string DefaultRole = "User";
    private readonly List<User> _users = new();
    private int _nextUserId = 1;
    private static readonly string UsersFilePath = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "Users.json");

    public User? CurrentUser { get; private set; }

    public bool IsLoggedIn => CurrentUser != null;

    public AuthService()
    {
        LoadUsers();
        if (_users.Count == 0)
        {
            SeedDefaultUser();
            SaveUsers();
        }
    }

    public static string NormalizeRole(string? role)
    {
        var trimmed = (role ?? string.Empty).Trim();
        if (trimmed.Length == 0)
            return DefaultRole;

        var key = trimmed.Replace(" ", string.Empty).Replace("-", string.Empty).ToLowerInvariant();
        return key switch
        {
            "admin" or "administrator" => "Administrator",
            "roomowner" or "owner" => "Room Owner",
            "expert" or "experts" => "Expert",
            "user" => "User",
            _ => trimmed
        };
    }

    public User? GetById(int id)
    {
        return _users.Find(u => u.Id == id);
    }

    public string GetDisplayNameById(int id)
    {
        var user = GetById(id);
        if (user == null)
            return "Unknown";

        if (!string.IsNullOrWhiteSpace(user.DisplayName))
            return user.DisplayName;

        return string.IsNullOrWhiteSpace(user.Username) ? "Unknown" : user.Username;
    }

    private void SeedDefaultUser()
    {
        _users.Add(new User
        {
            Id = _nextUserId++,
            Username = "admin",
            Password = "admin",
            DisplayName = "Administrator",
            Role = "Administrator"
        });
    }

    private void LoadUsers()
    {
        if (!File.Exists(UsersFilePath))
            return;
        try
        {
            var json = File.ReadAllText(UsersFilePath);
            var loaded = JsonSerializer.Deserialize<List<User>>(json);
            if (loaded != null && loaded.Count > 0)
            {
                _users.Clear();
                _users.AddRange(loaded);
                _nextUserId = _users.Max(u => u.Id) + 1;

                var updated = false;
                foreach (var user in _users)
                {
                    var normalized = NormalizeRole(user.Role);
                    if (!string.Equals(user.Role, normalized, StringComparison.Ordinal))
                    {
                        user.Role = normalized;
                        updated = true;
                    }
                }

                if (updated)
                    SaveUsers();
            }
        }
        catch
        {
            // Keep default/empty list if file is missing or invalid
        }
    }

    private void SaveUsers()
    {
        try
        {
            var json = JsonSerializer.Serialize(_users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(UsersFilePath, json);
        }
        catch
        {
            // Ignore save errors (e.g. read-only folder)
        }
    }

    public (bool Success, string Message) Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username))
            return (false, "Username is required.");
        if (string.IsNullOrWhiteSpace(password))
            return (false, "Password is required.");

        var user = _users.Find(u =>
            string.Equals(u.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));

        if (user == null)
            return (false, "Invalid username or password.");
        if (user.Password != password)
            return (false, "Invalid username or password.");

        CurrentUser = user;
        return (true, "Login successful.");
    }

    public (bool Success, string Message) Register(string username, string password, string? displayName, string? role)
    {
        if (string.IsNullOrWhiteSpace(username))
            return (false, "Username is required.");
        if (string.IsNullOrWhiteSpace(password))
            return (false, "Password is required.");
        if (password.Length < 3)
            return (false, "Password must be at least 3 characters.");

        var trimmedUsername = username.Trim();
        if (_users.Exists(u => string.Equals(u.Username, trimmedUsername, StringComparison.OrdinalIgnoreCase)))
            return (false, "Username is already taken.");

        var display = string.IsNullOrWhiteSpace(displayName) ? trimmedUsername : displayName.Trim();
        var normalizedRole = NormalizeRole(role);
        _users.Add(new User
        {
            Id = _nextUserId++,
            Username = trimmedUsername,
            Password = password,
            DisplayName = display,
            Role = normalizedRole
        });
        SaveUsers();
        return (true, "Account created successfully. You can now log in.");
    }

    public void Logout()
    {
        CurrentUser = null;
    }
}
