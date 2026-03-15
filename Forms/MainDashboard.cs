using MeetingRoomReservation.Forms;
using MeetingRoomReservation.Services;

namespace MeetingRoomReservation.Forms;

public partial class MainDashboard : Form
{
    private readonly AuthService _authService;
    private readonly RoomService _roomService;
    private readonly ReservationService _reservationService;
    private readonly string _role;

    public MainDashboard(AuthService authService, RoomService roomService, ReservationService reservationService)
    {
        _authService = authService;
        _roomService = roomService;
        _reservationService = reservationService;
        InitializeComponent();

        var user = _authService.CurrentUser;
        var name = user?.DisplayName ?? "User";
        _role = AuthService.NormalizeRole(user?.Role);
        lblWelcomeUser.Text = $"Welcome, {name}.";
        ApplyRoleUi(_role);
        UpdateStatus($"Logged in as {name}. Use the menu or quick actions below.");
    }

    private void ApplyRoleUi(string role)
    {
        var canManageRooms = CanManageRooms(role);
        menuRooms.Visible = canManageRooms;
        menuManageRooms.Enabled = canManageRooms;
        btnQuickManageRooms.Visible = canManageRooms;

        LayoutQuickActions(canManageRooms);
    }

    private void LayoutQuickActions(bool showManageRooms)
    {
        var x = 24;
        const int y = 56;
        const int gap = 16;

        if (showManageRooms)
        {
            btnQuickManageRooms.Location = new Point(x, y);
            x += btnQuickManageRooms.Width + gap;
        }

        btnQuickCreateReservation.Location = new Point(x, y);
        x += btnQuickCreateReservation.Width + gap;
        btnQuickReservationList.Location = new Point(x, y);
    }

    private static bool CanManageRooms(string role)
    {
        return IsRole(role, "Administrator", "Room Owner");
    }

    private static bool CanViewAllReservations(string role)
    {
        return IsRole(role, "Administrator", "Room Owner", "Expert");
    }

    private static bool IsRole(string role, params string[] roles)
    {
        foreach (var item in roles)
        {
            if (string.Equals(role, item, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    private void UpdateStatus(string message)
    {
        toolStripStatusLabel.Text = message;
    }

    private void menuManageRooms_Click(object sender, EventArgs e)
    {
        if (!CanManageRooms(_role))
        {
            MessageBox.Show("You do not have permission to manage rooms.", "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var form = new ManageRoomsForm(_roomService);
        form.ShowDialog();
        UpdateStatus("Manage Rooms closed.");
    }

    private void menuCreateReservation_Click(object sender, EventArgs e)
    {
        var user = _authService.CurrentUser;
        if (user == null)
        {
            MessageBox.Show("You must be logged in.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        using var form = new CreateReservationForm(_roomService, _reservationService, user.Id);
        if (form.ShowDialog() == DialogResult.OK)
            UpdateStatus("Reservation created.");
    }

    private void menuReservationList_Click(object sender, EventArgs e)
    {
        var user = _authService.CurrentUser;
        var restrictToUser = !CanViewAllReservations(_role);
        var filterUserId = restrictToUser ? user?.Id : null;

        using var form = new ReservationListForm(_reservationService, _roomService, filterUserId);
        form.ShowDialog();
        UpdateStatus("Reservation list closed.");
    }

    private void menuLogout_Click(object sender, EventArgs e)
    {
        _authService.Logout();
        DialogResult = DialogResult.OK;
        Close();
    }

    private void menuExit_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }
}
