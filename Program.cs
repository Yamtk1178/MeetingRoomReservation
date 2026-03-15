using MeetingRoomReservation.Forms;
using MeetingRoomReservation.Services;

namespace MeetingRoomReservation;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var authService = new AuthService();
        var roomService = new RoomService();
        var reservationService = new ReservationService(roomService, authService);

        // Logout returns to Login; only Exit or closing the app ends the program
        while (true)
        {
            using (var loginForm = new LoginForm(authService))
            {
                if (loginForm.ShowDialog() != DialogResult.OK || !authService.IsLoggedIn)
                    return;
            }

            using (var dashboard = new MainDashboard(authService, roomService, reservationService))
            {
                Application.Run(dashboard);
                // DialogResult.OK = Logout (go back to login); otherwise Exit/close = leave app
                if (dashboard.DialogResult != DialogResult.OK)
                    return;
            }
        }
    }
}
