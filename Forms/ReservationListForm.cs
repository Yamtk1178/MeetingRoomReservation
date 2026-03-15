using MeetingRoomReservation.Models;
using MeetingRoomReservation.Services;

namespace MeetingRoomReservation.Forms;

public partial class ReservationListForm : Form
{
    private readonly ReservationService _reservationService;
    private readonly RoomService _roomService;
    private readonly int? _userIdFilter;

    public ReservationListForm(ReservationService reservationService, RoomService roomService, int? userIdFilter = null)
    {
        _reservationService = reservationService;
        _roomService = roomService;
        _userIdFilter = userIdFilter;
        InitializeComponent();
        LoadRoomFilter();
        Search();
    }

    private void LoadRoomFilter()
    {
        cmbRoomFilter.Items.Clear();
        cmbRoomFilter.Items.Add("(All rooms)");
        foreach (var r in _roomService.GetActiveRooms())
            cmbRoomFilter.Items.Add(r.Name);
        cmbRoomFilter.SelectedIndex = 0;
    }

    private void Search()
    {
        DateTime? onDate = chkFilterByDate.Checked ? dtpFilterDate.Value.Date : null;
        int? roomId = null;
        if (cmbRoomFilter.SelectedIndex > 0 && cmbRoomFilter.SelectedItem is string name)
        {
            var room = _roomService.GetAllRooms().FirstOrDefault(r => r.Name == name);
            roomId = room?.Id;
        }

        var list = _reservationService.SearchReservations(onDate, roomId, _userIdFilter);
        dgvReservations.Rows.Clear();
        foreach (var r in list)
        {
            dgvReservations.Rows.Add(
                r.Id,
                r.RoomName,
                r.Title,
                r.StartTime.ToString("yyyy-MM-dd HH:mm"),
                r.EndTime.ToString("yyyy-MM-dd HH:mm"),
                r.UserDisplayName ?? "—");
        }
        lblStatus.Text = $"Found {list.Count} reservation(s).";
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }

    private void chkFilterByDate_CheckedChanged(object sender, EventArgs e)
    {
        dtpFilterDate.Enabled = chkFilterByDate.Checked;
        if (!chkFilterByDate.Checked)
            Search();
    }

    private void dtpFilterDate_ValueChanged(object sender, EventArgs e)
    {
        Search();
    }

    private void cmbRoomFilter_SelectedIndexChanged(object sender, EventArgs e)
    {
        Search();
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        Close();
    }
}
