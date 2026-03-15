namespace MeetingRoomReservation.Forms;

partial class SignUpForm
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
        lblConfirmPassword = new Label();
        lblDisplayName = new Label();
        lblRole = new Label();
        txtUsername = new TextBox();
        txtPassword = new TextBox();
        txtConfirmPassword = new TextBox();
        txtDisplayName = new TextBox();
        cmbRole = new ComboBox();
        btnSignUp = new Button();
        btnCancel = new Button();
        lblStatus = new Label();
        SuspendLayout();

        //
        // SignUpForm (modern)
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(460, 380);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Create Account";

        //
        // lblTitle
        //
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.Location = new Point(24, 20);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(ClientSize.Width - 48, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Create Account";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        //
        // lblUsername
        //
        lblUsername.AutoSize = true;
        lblUsername.ForeColor = Color.FromArgb(51, 65, 85);
        lblUsername.Location = new Point(40, 84);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(73, 19);
        lblUsername.TabIndex = 1;
        lblUsername.Text = "Username";

        //
        // txtUsername
        //
        txtUsername.BackColor = Color.White;
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Location = new Point(160, 80);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(240, 25);
        txtUsername.TabIndex = 2;

        //
        // lblPassword
        //
        lblPassword.AutoSize = true;
        lblPassword.ForeColor = Color.FromArgb(51, 65, 85);
        lblPassword.Location = new Point(40, 124);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(67, 19);
        lblPassword.TabIndex = 3;
        lblPassword.Text = "Password";

        //
        // txtPassword
        //
        txtPassword.BackColor = Color.White;
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Location = new Point(160, 120);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '●';
        txtPassword.Size = new Size(240, 25);
        txtPassword.TabIndex = 4;

        //
        // lblConfirmPassword
        //
        lblConfirmPassword.AutoSize = true;
        lblConfirmPassword.ForeColor = Color.FromArgb(51, 65, 85);
        lblConfirmPassword.Location = new Point(40, 164);
        lblConfirmPassword.Name = "lblConfirmPassword";
        lblConfirmPassword.Size = new Size(119, 19);
        lblConfirmPassword.TabIndex = 5;
        lblConfirmPassword.Text = "Confirm password";

        //
        // txtConfirmPassword
        //
        txtConfirmPassword.BackColor = Color.White;
        txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
        txtConfirmPassword.Location = new Point(160, 160);
        txtConfirmPassword.Name = "txtConfirmPassword";
        txtConfirmPassword.PasswordChar = '●';
        txtConfirmPassword.Size = new Size(240, 25);
        txtConfirmPassword.TabIndex = 6;

        //
        // lblDisplayName
        //
        lblDisplayName.AutoSize = true;
        lblDisplayName.ForeColor = Color.FromArgb(51, 65, 85);
        lblDisplayName.Location = new Point(40, 204);
        lblDisplayName.Name = "lblDisplayName";
        lblDisplayName.Size = new Size(95, 19);
        lblDisplayName.TabIndex = 7;
        lblDisplayName.Text = "Display name";

        //
        // txtDisplayName
        //
        txtDisplayName.BackColor = Color.White;
        txtDisplayName.BorderStyle = BorderStyle.FixedSingle;
        txtDisplayName.Location = new Point(160, 200);
        txtDisplayName.Name = "txtDisplayName";
        txtDisplayName.Size = new Size(240, 25);
        txtDisplayName.TabIndex = 8;
        txtDisplayName.PlaceholderText = "Optional";

        //
        // lblRole
        //
        lblRole.AutoSize = true;
        lblRole.ForeColor = Color.FromArgb(51, 65, 85);
        lblRole.Location = new Point(40, 244);
        lblRole.Name = "lblRole";
        lblRole.Size = new Size(35, 19);
        lblRole.TabIndex = 9;
        lblRole.Text = "Role";

        //
        // cmbRole
        //
        cmbRole.BackColor = Color.White;
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRole.FlatStyle = FlatStyle.Flat;
        cmbRole.FormattingEnabled = true;
        cmbRole.Location = new Point(160, 240);
        cmbRole.Name = "cmbRole";
        cmbRole.Size = new Size(240, 25);
        cmbRole.TabIndex = 10;

        //
        // btnSignUp (primary)
        //
        btnSignUp.BackColor = Color.FromArgb(59, 130, 246);
        btnSignUp.FlatAppearance.BorderSize = 0;
        btnSignUp.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
        btnSignUp.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
        btnSignUp.FlatStyle = FlatStyle.Flat;
        btnSignUp.ForeColor = Color.White;
        btnSignUp.Location = new Point(160, 288);
        btnSignUp.Name = "btnSignUp";
        btnSignUp.Size = new Size(110, 32);
        btnSignUp.TabIndex = 11;
        btnSignUp.Text = "Sign Up";
        btnSignUp.UseVisualStyleBackColor = false;
        btnSignUp.Click += btnSignUp_Click;

        //
        // btnCancel (secondary)
        //
        btnCancel.BackColor = Color.White;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCancel.FlatAppearance.BorderSize = 1;
        btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.ForeColor = Color.FromArgb(30, 41, 59);
        btnCancel.Location = new Point(290, 288);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(110, 32);
        btnCancel.TabIndex = 12;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.Click += btnCancel_Click;

        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblStatus.Location = new Point(40, 332);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(0, 19);
        lblStatus.TabIndex = 13;
        lblStatus.MaximumSize = new Size(360, 0);
        lblStatus.AutoEllipsis = true;

        //
        // SignUpForm
        //
        Controls.Add(lblStatus);
        Controls.Add(btnCancel);
        Controls.Add(btnSignUp);
        Controls.Add(cmbRole);
        Controls.Add(lblRole);
        Controls.Add(txtDisplayName);
        Controls.Add(lblDisplayName);
        Controls.Add(txtConfirmPassword);
        Controls.Add(lblConfirmPassword);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtUsername);
        Controls.Add(lblUsername);
        Controls.Add(lblTitle);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle;
    private Label lblUsername;
    private Label lblPassword;
    private Label lblConfirmPassword;
    private Label lblDisplayName;
    private Label lblRole;
    private TextBox txtUsername;
    private TextBox txtPassword;
    private TextBox txtConfirmPassword;
    private TextBox txtDisplayName;
    private ComboBox cmbRole;
    private Button btnSignUp;
    private Button btnCancel;
    private Label lblStatus;
}
