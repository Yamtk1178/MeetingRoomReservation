using MeetingRoomReservation.Models;
using MeetingRoomReservation.Services;

namespace MeetingRoomReservation.Forms;

public partial class ManageRoomsForm : Form
{
    private readonly RoomService _roomService;

    public ManageRoomsForm(RoomService roomService)
    {
        _roomService = roomService;
        InitializeComponent();
        LoadRooms();
    }

    private void LoadRooms()
    {
        var rooms = _roomService.GetAllRooms();
        dgvRooms.Rows.Clear();
        foreach (var r in rooms)
        {
            dgvRooms.Rows.Add(r.Id, r.Name, r.Capacity, r.Location ?? "", r.IsActive ? "Yes" : "No");
        }
        UpdateStatus($"Total rooms: {rooms.Count}");
    }

    private void UpdateStatus(string message)
    {
        lblStatus.Text = message;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        var name = txtName.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Room name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!int.TryParse(txtCapacity.Text, out var capacity) || capacity <= 0)
        {
            MessageBox.Show("Please enter a valid capacity (positive number).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var location = txtLocation.Text?.Trim();

        var (success, message) = _roomService.AddRoom(name, capacity, location);
        MessageBox.Show(message, success ? "Success" : "Error", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (success)
        {
            ClearInputs();
            LoadRooms();
        }
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (dgvRooms.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select a room to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var id = (int)dgvRooms.SelectedRows[0].Cells[0].Value;
        var name = txtName.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Room name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!int.TryParse(txtCapacity.Text, out var capacity) || capacity <= 0)
        {
            MessageBox.Show("Please enter a valid capacity (positive number).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var location = txtLocation.Text?.Trim();

        var (success, message) = _roomService.UpdateRoom(id, name, capacity, location);
        MessageBox.Show(message, success ? "Success" : "Error", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (success)
        {
            ClearInputs();
            LoadRooms();
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (dgvRooms.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select a room to deactivate.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var id = (int)dgvRooms.SelectedRows[0].Cells[0].Value;
        if (MessageBox.Show("Deactivate this room? It will no longer appear in room lists for new reservations.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        var (success, message) = _roomService.DeleteRoom(id);
        MessageBox.Show(message, success ? "Success" : "Error", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (success)
        {
            ClearInputs();
            LoadRooms();
        }
    }

    private void dgvRooms_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvRooms.SelectedRows.Count > 0)
        {
            var row = dgvRooms.SelectedRows[0];
            txtName.Text = row.Cells[1].Value?.ToString() ?? "";
            txtCapacity.Text = row.Cells[2].Value?.ToString() ?? "";
            txtLocation.Text = row.Cells[3].Value?.ToString() ?? "";
        }
    }

    private void ClearInputs()
    {
        txtName.Clear();
        txtCapacity.Clear();
        txtLocation.Clear();
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        Close();
    }
}
