namespace MeetingRoomReservation.Forms;

partial class MainDashboard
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
        menuStrip = new MenuStrip();
        menuFile = new ToolStripMenuItem();
        menuLogout = new ToolStripMenuItem();
        menuExit = new ToolStripMenuItem();
        menuRooms = new ToolStripMenuItem();
        menuManageRooms = new ToolStripMenuItem();
        menuReservations = new ToolStripMenuItem();
        menuCreateReservation = new ToolStripMenuItem();
        menuReservationList = new ToolStripMenuItem();
        statusStrip = new StatusStrip();
        toolStripStatusLabel = new ToolStripStatusLabel();
        panelHeader = new Panel();
        lblAppTitle = new Label();
        lblWelcomeUser = new Label();
        panelContent = new Panel();
        lblQuickActions = new Label();
        btnQuickManageRooms = new Button();
        btnQuickCreateReservation = new Button();
        btnQuickReservationList = new Button();
        menuStrip.SuspendLayout();
        statusStrip.SuspendLayout();
        panelHeader.SuspendLayout();
        panelContent.SuspendLayout();
        SuspendLayout();

        //
        // MainDashboard (modern)
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(624, 420);
        Font = new Font("Segoe UI", 10F);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(520, 420);
        Name = "MainDashboard";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Meeting Room Reservation - Dashboard";

        //
        // menuStrip
        //
        menuStrip.BackColor = Color.FromArgb(30, 41, 59);
        menuStrip.ForeColor = Color.White;
        menuStrip.Items.AddRange(new ToolStripItem[] { menuFile, menuRooms, menuReservations });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Padding = new Padding(6, 2, 0, 2);
        menuStrip.Size = new Size(624, 28);
        menuStrip.TabIndex = 0;
        menuStrip.Text = "menuStrip1";
        menuStrip.Renderer = new ProfessionalColorTableMenuRenderer();

        //
        // menuFile
        //
        menuFile.DropDownItems.AddRange(new ToolStripItem[] { menuLogout, menuExit });
        menuFile.Name = "menuFile";
        menuFile.Size = new Size(37, 20);
        menuFile.Text = "&File";

        //
        // menuLogout
        //
        menuLogout.Name = "menuLogout";
        menuLogout.Size = new Size(112, 22);
        menuLogout.Text = "&Logout";
        menuLogout.Click += menuLogout_Click;

        //
        // menuExit
        //
        menuExit.Name = "menuExit";
        menuExit.Size = new Size(112, 22);
        menuExit.Text = "E&xit";
        menuExit.Click += menuExit_Click;

        //
        // menuRooms
        //
        menuRooms.DropDownItems.AddRange(new ToolStripItem[] { menuManageRooms });
        menuRooms.Name = "menuRooms";
        menuRooms.Size = new Size(55, 20);
        menuRooms.Text = "&Rooms";

        //
        // menuManageRooms
        //
        menuManageRooms.Name = "menuManageRooms";
        menuManageRooms.Size = new Size(165, 22);
        menuManageRooms.Text = "&Manage Rooms";
        menuManageRooms.Click += menuManageRooms_Click;

        //
        // menuReservations
        //
        menuReservations.DropDownItems.AddRange(new ToolStripItem[] { menuCreateReservation, menuReservationList });
        menuReservations.Name = "menuReservations";
        menuReservations.Size = new Size(85, 20);
        menuReservations.Text = "&Reservations";

        //
        // menuCreateReservation
        //
        menuCreateReservation.Name = "menuCreateReservation";
        menuCreateReservation.Size = new Size(180, 22);
        menuCreateReservation.Text = "&Create Reservation";
        menuCreateReservation.Click += menuCreateReservation_Click;

        //
        // menuReservationList
        //
        menuReservationList.Name = "menuReservationList";
        menuReservationList.Size = new Size(180, 22);
        menuReservationList.Text = "&Reservation List";
        menuReservationList.Click += menuReservationList_Click;

        //
        // statusStrip
        //
        statusStrip.BackColor = Color.FromArgb(226, 232, 240);
        statusStrip.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel });
        statusStrip.Location = new Point(0, 398);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(624, 22);
        statusStrip.TabIndex = 1;
        statusStrip.Text = "statusStrip1";

        //
        // toolStripStatusLabel
        //
        toolStripStatusLabel.Name = "toolStripStatusLabel";
        toolStripStatusLabel.Size = new Size(39, 17);
        toolStripStatusLabel.Text = "Ready.";

        //
        // panelHeader
        //
        panelHeader.BackColor = Color.FromArgb(59, 130, 246);
        panelHeader.Controls.Add(lblAppTitle);
        panelHeader.Controls.Add(lblWelcomeUser);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Location = new Point(0, 28);
        panelHeader.Name = "panelHeader";
        panelHeader.Padding = new Padding(24, 20, 24, 20);
        panelHeader.Size = new Size(624, 100);
        panelHeader.TabIndex = 2;

        //
        // lblAppTitle
        //
        lblAppTitle.AutoSize = true;
        lblAppTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblAppTitle.ForeColor = Color.White;
        lblAppTitle.Location = new Point(24, 20);
        lblAppTitle.Name = "lblAppTitle";
        lblAppTitle.Size = new Size(318, 32);
        lblAppTitle.TabIndex = 0;
        lblAppTitle.Text = "Meeting Room Reservation";

        //
        // lblWelcomeUser
        //
        lblWelcomeUser.AutoSize = true;
        lblWelcomeUser.Font = new Font("Segoe UI", 11F);
        lblWelcomeUser.ForeColor = Color.FromArgb(224, 242, 254);
        lblWelcomeUser.Location = new Point(24, 58);
        lblWelcomeUser.Name = "lblWelcomeUser";
        lblWelcomeUser.Size = new Size(180, 20);
        lblWelcomeUser.TabIndex = 1;
        lblWelcomeUser.Text = "Welcome, loading...";

        //
        // panelContent
        //
        panelContent.BackColor = Color.FromArgb(248, 250, 252);
        panelContent.Controls.Add(btnQuickReservationList);
        panelContent.Controls.Add(btnQuickCreateReservation);
        panelContent.Controls.Add(btnQuickManageRooms);
        panelContent.Controls.Add(lblQuickActions);
        panelContent.Dock = DockStyle.Fill;
        panelContent.Location = new Point(0, 128);
        panelContent.Name = "panelContent";
        panelContent.Padding = new Padding(24, 20, 24, 24);
        panelContent.Size = new Size(624, 270);
        panelContent.TabIndex = 3;

        //
        // lblQuickActions
        //
        lblQuickActions.AutoSize = true;
        lblQuickActions.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblQuickActions.ForeColor = Color.FromArgb(51, 65, 85);
        lblQuickActions.Location = new Point(24, 20);
        lblQuickActions.Name = "lblQuickActions";
        lblQuickActions.Size = new Size(98, 21);
        lblQuickActions.TabIndex = 0;
        lblQuickActions.Text = "Quick actions";

        //
        // btnQuickManageRooms
        //
        btnQuickManageRooms.BackColor = Color.White;
        btnQuickManageRooms.Cursor = Cursors.Hand;
        btnQuickManageRooms.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnQuickManageRooms.FlatAppearance.BorderSize = 1;
        btnQuickManageRooms.FlatAppearance.MouseDownBackColor = Color.FromArgb(241, 245, 249);
        btnQuickManageRooms.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        btnQuickManageRooms.FlatStyle = FlatStyle.Flat;
        btnQuickManageRooms.Font = new Font("Segoe UI", 10F);
        btnQuickManageRooms.ForeColor = Color.FromArgb(51, 65, 85);
        btnQuickManageRooms.Location = new Point(24, 56);
        btnQuickManageRooms.Name = "btnQuickManageRooms";
        btnQuickManageRooms.Padding = new Padding(4);
        btnQuickManageRooms.Size = new Size(180, 72);
        btnQuickManageRooms.TabIndex = 1;
        btnQuickManageRooms.Text = "Manage Rooms";
        btnQuickManageRooms.TextAlign = ContentAlignment.MiddleCenter;
        btnQuickManageRooms.UseVisualStyleBackColor = false;
        btnQuickManageRooms.Click += menuManageRooms_Click;

        //
        // btnQuickCreateReservation
        //
        btnQuickCreateReservation.BackColor = Color.White;
        btnQuickCreateReservation.Cursor = Cursors.Hand;
        btnQuickCreateReservation.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnQuickCreateReservation.FlatAppearance.BorderSize = 1;
        btnQuickCreateReservation.FlatAppearance.MouseDownBackColor = Color.FromArgb(241, 245, 249);
        btnQuickCreateReservation.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        btnQuickCreateReservation.FlatStyle = FlatStyle.Flat;
        btnQuickCreateReservation.Font = new Font("Segoe UI", 10F);
        btnQuickCreateReservation.ForeColor = Color.FromArgb(51, 65, 85);
        btnQuickCreateReservation.Location = new Point(220, 56);
        btnQuickCreateReservation.Name = "btnQuickCreateReservation";
        btnQuickCreateReservation.Padding = new Padding(4);
        btnQuickCreateReservation.Size = new Size(180, 72);
        btnQuickCreateReservation.TabIndex = 2;
        btnQuickCreateReservation.Text = "Create Reservation";
        btnQuickCreateReservation.TextAlign = ContentAlignment.MiddleCenter;
        btnQuickCreateReservation.UseVisualStyleBackColor = false;
        btnQuickCreateReservation.Click += menuCreateReservation_Click;

        //
        // btnQuickReservationList
        //
        btnQuickReservationList.BackColor = Color.White;
        btnQuickReservationList.Cursor = Cursors.Hand;
        btnQuickReservationList.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnQuickReservationList.FlatAppearance.BorderSize = 1;
        btnQuickReservationList.FlatAppearance.MouseDownBackColor = Color.FromArgb(241, 245, 249);
        btnQuickReservationList.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);
        btnQuickReservationList.FlatStyle = FlatStyle.Flat;
        btnQuickReservationList.Font = new Font("Segoe UI", 10F);
        btnQuickReservationList.ForeColor = Color.FromArgb(51, 65, 85);
        btnQuickReservationList.Location = new Point(416, 56);
        btnQuickReservationList.Name = "btnQuickReservationList";
        btnQuickReservationList.Padding = new Padding(4);
        btnQuickReservationList.Size = new Size(180, 72);
        btnQuickReservationList.TabIndex = 3;
        btnQuickReservationList.Text = "Reservation List";
        btnQuickReservationList.TextAlign = ContentAlignment.MiddleCenter;
        btnQuickReservationList.UseVisualStyleBackColor = false;
        btnQuickReservationList.Click += menuReservationList_Click;

        //
        // MainDashboard
        //
        Controls.Add(panelContent);
        Controls.Add(panelHeader);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        panelContent.ResumeLayout(false);
        panelContent.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip;
    private ToolStripMenuItem menuFile;
    private ToolStripMenuItem menuLogout;
    private ToolStripMenuItem menuExit;
    private ToolStripMenuItem menuRooms;
    private ToolStripMenuItem menuManageRooms;
    private ToolStripMenuItem menuReservations;
    private ToolStripMenuItem menuCreateReservation;
    private ToolStripMenuItem menuReservationList;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel toolStripStatusLabel;
    private Panel panelHeader;
    private Label lblAppTitle;
    private Label lblWelcomeUser;
    private Panel panelContent;
    private Label lblQuickActions;
    private Button btnQuickManageRooms;
    private Button btnQuickCreateReservation;
    private Button btnQuickReservationList;
}

/// <summary>
/// Custom renderer so MenuStrip dropdown and hover use dark theme.
/// </summary>
internal class ProfessionalColorTableMenuRenderer : ToolStripProfessionalRenderer
{
    public ProfessionalColorTableMenuRenderer() : base(new MenuColorTable()) { }
}

internal class MenuColorTable : ProfessionalColorTable
{
    public override Color MenuStripGradientBegin => Color.FromArgb(30, 41, 59);
    public override Color MenuStripGradientEnd => Color.FromArgb(30, 41, 59);
    public override Color ToolStripGradientBegin => Color.FromArgb(30, 41, 59);
    public override Color ToolStripGradientMiddle => Color.FromArgb(30, 41, 59);
    public override Color ToolStripGradientEnd => Color.FromArgb(30, 41, 59);
    public override Color MenuItemSelected => Color.FromArgb(59, 130, 246);
    public override Color MenuItemSelectedGradientBegin => Color.FromArgb(59, 130, 246);
    public override Color MenuItemSelectedGradientEnd => Color.FromArgb(59, 130, 246);
    public override Color MenuBorder => Color.FromArgb(51, 65, 85);
    public override Color ImageMarginGradientBegin => Color.FromArgb(30, 41, 59);
    public override Color ImageMarginGradientMiddle => Color.FromArgb(30, 41, 59);
    public override Color ImageMarginGradientEnd => Color.FromArgb(30, 41, 59);
}
