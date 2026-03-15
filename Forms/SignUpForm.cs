using MeetingRoomReservation.Services;

namespace MeetingRoomReservation.Forms;

public partial class SignUpForm : Form
{
    private readonly AuthService _authService;
    private static readonly string[] RoleOptions = { "User", "Room Owner", "Expert" };

    public SignUpForm(AuthService authService)
    {
        _authService = authService;
        InitializeComponent();
        LoadRoles();
    }

    private void LoadRoles()
    {
        cmbRole.Items.Clear();
        foreach (var role in RoleOptions)
            cmbRole.Items.Add(role);
        if (cmbRole.Items.Count > 0)
            cmbRole.SelectedIndex = 0;
    }

    private void btnSignUp_Click(object sender, EventArgs e)
    {
        var username = txtUsername.Text?.Trim() ?? "";
        var password = txtPassword.Text ?? "";
        var confirmPassword = txtConfirmPassword.Text ?? "";
        var displayName = txtDisplayName.Text?.Trim();
        var role = cmbRole.SelectedItem?.ToString();

        if (string.IsNullOrEmpty(username))
        {
            lblStatus.Text = "Username is required.";
            lblStatus.ForeColor = Color.Red;
            return;
        }
        if (string.IsNullOrEmpty(password))
        {
            lblStatus.Text = "Password is required.";
            lblStatus.ForeColor = Color.Red;
            return;
        }
        if (password != confirmPassword)
        {
            lblStatus.Text = "Password and Confirm Password do not match.";
            lblStatus.ForeColor = Color.Red;
            return;
        }

        var (success, message) = _authService.Register(username, password, displayName, role);
        lblStatus.Text = message;
        lblStatus.ForeColor = success ? Color.Green : Color.Red;

        if (success)
        {
            _authService.Login(username, password);
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
