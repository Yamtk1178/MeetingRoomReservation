using MeetingRoomReservation.Models;
using MeetingRoomReservation.Services;

namespace MeetingRoomReservation.Forms;

public partial class CreateReservationForm : Form
{
    private readonly RoomService _roomService;
    private readonly ReservationService _reservationService;
    private readonly int _userId;

    public CreateReservationForm(RoomService roomService, ReservationService reservationService, int userId)
    {
        _roomService = roomService;
        _reservationService = reservationService;
        _userId = userId;
        InitializeComponent();
        LoadRooms();
        dtpStart.Value = DateTime.Now.Date.AddHours(DateTime.Now.Hour + 1);
        dtpEnd.Value = DateTime.Now.Date.AddHours(DateTime.Now.Hour + 2);
    }

    private void LoadRooms()
    {
        cmbRoom.Items.Clear();
        foreach (var r in _roomService.GetActiveRooms())
            cmbRoom.Items.Add(new RoomItem(r));
        if (cmbRoom.Items.Count > 0)
            cmbRoom.SelectedIndex = 0;
    }

    private void btnCreate_Click(object sender, EventArgs e)
    {
        var title = txtTitle.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(title))
        {
            MessageBox.Show("Reservation title is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (cmbRoom.SelectedItem is not RoomItem roomItem)
        {
            MessageBox.Show("Please select a room.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var start = dtpStart.Value;
        var end = dtpEnd.Value;
        if (end <= start)
        {
            MessageBox.Show("End time must be after start time.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (start < DateTime.Now)
        {
            MessageBox.Show("Start time cannot be in the past.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var description = txtDescription.Text?.Trim();

        var (success, message) = _reservationService.CreateReservation(
            roomItem.Room.Id, _userId, title, start, end, description, out var created);

        MessageBox.Show(message, success ? "Success" : "Error", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (success)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private sealed class RoomItem
    {
        public Room Room { get; }
        public RoomItem(Room room) => Room = room;
        public override string ToString() => Room.Name;
    }
}
