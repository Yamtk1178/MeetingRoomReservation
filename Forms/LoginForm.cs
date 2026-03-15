using MeetingRoomReservation.Services;

namespace MeetingRoomReservation.Forms;

public partial class LoginForm : Form
{
    private readonly AuthService _authService;

    public LoginForm(AuthService authService)
    {
        _authService = authService;
        InitializeComponent();
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        var username = txtUsername.Text;
        var password = txtPassword.Text;

        var (success, message) = _authService.Login(username, password);
        lblStatus.Text = message;
        lblStatus.ForeColor = success ? Color.Green : Color.Red;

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

    private void btnSignUp_Click(object sender, EventArgs e)
    {
        using var signUpForm = new SignUpForm(_authService);
        signUpForm.ShowDialog();
        if (_authService.IsLoggedIn)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
