namespace MeetingRoomReservation.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components?.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblUsername = new Label();
        lblPassword = new Label();
        txtUsername = new TextBox();
        txtPassword = new TextBox();
        btnLogin = new Button();
        btnCancel = new Button();
        btnSignUp = new Button();
        lblStatus = new Label();
        SuspendLayout();

        //
        // LoginForm (modern)
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(460, 300);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Meeting Room Reservation - Login";

        //
        // lblTitle
        //
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.Location = new Point(24, 20);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(ClientSize.Width - 48, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Meeting Room Reservation";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        //
        // lblUsername
        //
        lblUsername.AutoSize = true;
        lblUsername.ForeColor = Color.FromArgb(51, 65, 85);
        lblUsername.Location = new Point(40, 86);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(73, 19);
        lblUsername.TabIndex = 1;
        lblUsername.Text = "Username";

        //
        // txtUsername
        //
        txtUsername.BackColor = Color.White;
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Location = new Point(160, 82);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(240, 25);
        txtUsername.TabIndex = 2;

        //
        // lblPassword
        //
        lblPassword.AutoSize = true;
        lblPassword.ForeColor = Color.FromArgb(51, 65, 85);
        lblPassword.Location = new Point(40, 126);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(67, 19);
        lblPassword.TabIndex = 3;
        lblPassword.Text = "Password";

        //
        // txtPassword
        //
        txtPassword.BackColor = Color.White;
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Location = new Point(160, 122);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '●';
        txtPassword.Size = new Size(240, 25);
        txtPassword.TabIndex = 4;

        //
        // btnLogin (primary)
        //
        btnLogin.BackColor = Color.FromArgb(59, 130, 246);
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
        btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(160, 176);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(110, 32);
        btnLogin.TabIndex = 5;
        btnLogin.Text = "Login";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;

        //
        // btnCancel (secondary)
        //
        btnCancel.BackColor = Color.White;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCancel.FlatAppearance.BorderSize = 1;
        btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.ForeColor = Color.FromArgb(30, 41, 59);
        btnCancel.Location = new Point(290, 176);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(110, 32);
        btnCancel.TabIndex = 6;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.Click += btnCancel_Click;

        //
        // btnSignUp (link-style)
        //
        btnSignUp.BackColor = Color.Transparent;
        btnSignUp.FlatAppearance.BorderSize = 0;
        btnSignUp.FlatStyle = FlatStyle.Flat;
        btnSignUp.ForeColor = Color.FromArgb(59, 130, 246);
        btnSignUp.Location = new Point(160, 220);
        btnSignUp.Name = "btnSignUp";
        btnSignUp.Size = new Size(240, 28);
        btnSignUp.TabIndex = 7;
        btnSignUp.Text = "Create a new account";
        btnSignUp.TextAlign = ContentAlignment.MiddleLeft;
        btnSignUp.UseVisualStyleBackColor = false;
        btnSignUp.Click += btnSignUp_Click;

        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblStatus.Location = new Point(40, 258);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(0, 19);
        lblStatus.TabIndex = 8;

        //
        // LoginForm
        //
        Controls.Add(lblStatus);
        Controls.Add(btnSignUp);
        Controls.Add(btnCancel);
        Controls.Add(btnLogin);
        Controls.Add(txtPassword);
        Controls.Add(txtUsername);
        Controls.Add(lblPassword);
        Controls.Add(lblUsername);
        Controls.Add(lblTitle);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblUsername;
    private Label lblPassword;
    private TextBox txtUsername;
    private TextBox txtPassword;
    private Button btnLogin;
    private Button btnCancel;
    private Button btnSignUp;
    private Label lblStatus;
}
