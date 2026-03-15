namespace MeetingRoomReservation.Forms;

partial class ReservationListForm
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
        DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle alternateStyle = new DataGridViewCellStyle();
        dgvReservations = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colRoom = new DataGridViewTextBoxColumn();
        colTitle = new DataGridViewTextBoxColumn();
        colStart = new DataGridViewTextBoxColumn();
        colEnd = new DataGridViewTextBoxColumn();
        colUser = new DataGridViewTextBoxColumn();
        grpFilter = new GroupBox();
        chkFilterByDate = new CheckBox();
        dtpFilterDate = new DateTimePicker();
        lblRoomFilter = new Label();
        cmbRoomFilter = new ComboBox();
        btnSearch = new Button();
        btnClose = new Button();
        lblStatus = new Label();
        lblTitle = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
        grpFilter.SuspendLayout();
        SuspendLayout();

        //
        // ReservationListForm (modern)
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(760, 500);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ReservationListForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Reservation List";

        //
        // lblTitle
        //
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.Location = new Point(24, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(ClientSize.Width - 48, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Reservation List";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        //
        // dgvReservations
        //
        dgvReservations.AllowUserToAddRows = false;
        dgvReservations.AlternatingRowsDefaultCellStyle = alternateStyle;
        dgvReservations.BackgroundColor = Color.White;
        dgvReservations.BorderStyle = BorderStyle.None;
        dgvReservations.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvReservations.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvReservations.ColumnHeadersDefaultCellStyle = headerStyle;
        dgvReservations.ColumnHeadersHeight = 34;
        dgvReservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvReservations.Columns.AddRange(new DataGridViewColumn[] { colId, colRoom, colTitle, colStart, colEnd, colUser });
        dgvReservations.DefaultCellStyle = cellStyle;
        dgvReservations.EnableHeadersVisualStyles = false;
        dgvReservations.GridColor = Color.FromArgb(226, 232, 240);
        dgvReservations.Location = new Point(24, 60);
        dgvReservations.MultiSelect = false;
        dgvReservations.Name = "dgvReservations";
        dgvReservations.ReadOnly = true;
        dgvReservations.RowHeadersVisible = false;
        dgvReservations.RowTemplate.Height = 32;
        dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReservations.Size = new Size(712, 260);
        dgvReservations.TabIndex = 1;

        //
        // headerStyle
        //
        headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        headerStyle.BackColor = Color.FromArgb(241, 245, 249);
        headerStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        headerStyle.ForeColor = Color.FromArgb(51, 65, 85);
        headerStyle.Padding = new Padding(8, 0, 0, 0);
        headerStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
        headerStyle.SelectionForeColor = Color.FromArgb(51, 65, 85);
        headerStyle.WrapMode = DataGridViewTriState.True;

        //
        // cellStyle
        //
        cellStyle.BackColor = Color.White;
        cellStyle.ForeColor = Color.FromArgb(15, 23, 42);
        cellStyle.Padding = new Padding(8, 0, 0, 0);
        cellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        cellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
        cellStyle.WrapMode = DataGridViewTriState.False;

        //
        // alternateStyle
        //
        alternateStyle.BackColor = Color.FromArgb(248, 250, 252);

        //
        // colId
        //
        colId.HeaderText = "Id";
        colId.Name = "colId";
        colId.ReadOnly = true;
        colId.Visible = false;

        //
        // colRoom
        //
        colRoom.HeaderText = "Room";
        colRoom.Name = "colRoom";
        colRoom.ReadOnly = true;
        colRoom.Width = 120;

        //
        // colTitle
        //
        colTitle.HeaderText = "Title";
        colTitle.Name = "colTitle";
        colTitle.ReadOnly = true;
        colTitle.Width = 170;

        //
        // colStart
        //
        colStart.HeaderText = "Start";
        colStart.Name = "colStart";
        colStart.ReadOnly = true;
        colStart.Width = 140;

        //
        // colEnd
        //
        colEnd.HeaderText = "End";
        colEnd.Name = "colEnd";
        colEnd.ReadOnly = true;
        colEnd.Width = 140;

        //
        // colUser
        //
        colUser.HeaderText = "Booked by";
        colUser.Name = "colUser";
        colUser.ReadOnly = true;
        colUser.Width = 120;

        //
        // grpFilter
        //
        grpFilter.BackColor = Color.White;
        grpFilter.Controls.Add(chkFilterByDate);
        grpFilter.Controls.Add(dtpFilterDate);
        grpFilter.Controls.Add(lblRoomFilter);
        grpFilter.Controls.Add(cmbRoomFilter);
        grpFilter.ForeColor = Color.FromArgb(51, 65, 85);
        grpFilter.Location = new Point(24, 336);
        grpFilter.Name = "grpFilter";
        grpFilter.Size = new Size(480, 110);
        grpFilter.TabIndex = 2;
        grpFilter.TabStop = false;
        grpFilter.Text = "Search / Filter";

        //
        // chkFilterByDate
        //
        chkFilterByDate.AutoSize = true;
        chkFilterByDate.ForeColor = Color.FromArgb(51, 65, 85);
        chkFilterByDate.Location = new Point(16, 28);
        chkFilterByDate.Name = "chkFilterByDate";
        chkFilterByDate.Size = new Size(99, 23);
        chkFilterByDate.TabIndex = 0;
        chkFilterByDate.Text = "Filter by date";
        chkFilterByDate.UseVisualStyleBackColor = true;
        chkFilterByDate.CheckedChanged += chkFilterByDate_CheckedChanged;

        //
        // dtpFilterDate
        //
        dtpFilterDate.Enabled = false;
        dtpFilterDate.Format = DateTimePickerFormat.Short;
        dtpFilterDate.Location = new Point(150, 26);
        dtpFilterDate.Name = "dtpFilterDate";
        dtpFilterDate.Size = new Size(140, 25);
        dtpFilterDate.TabIndex = 1;
        dtpFilterDate.ValueChanged += dtpFilterDate_ValueChanged;

        //
        // lblRoomFilter
        //
        lblRoomFilter.AutoSize = true;
        lblRoomFilter.ForeColor = Color.FromArgb(51, 65, 85);
        lblRoomFilter.Location = new Point(16, 68);
        lblRoomFilter.Name = "lblRoomFilter";
        lblRoomFilter.Size = new Size(45, 19);
        lblRoomFilter.TabIndex = 2;
        lblRoomFilter.Text = "Room";

        //
        // cmbRoomFilter
        //
        cmbRoomFilter.BackColor = Color.White;
        cmbRoomFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRoomFilter.FlatStyle = FlatStyle.Flat;
        cmbRoomFilter.FormattingEnabled = true;
        cmbRoomFilter.Location = new Point(150, 64);
        cmbRoomFilter.Name = "cmbRoomFilter";
        cmbRoomFilter.Size = new Size(250, 25);
        cmbRoomFilter.TabIndex = 3;
        cmbRoomFilter.SelectedIndexChanged += cmbRoomFilter_SelectedIndexChanged;

        //
        // btnSearch (primary)
        //
        btnSearch.BackColor = Color.FromArgb(59, 130, 246);
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
        btnSearch.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(520, 350);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(180, 32);
        btnSearch.TabIndex = 3;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = false;
        btnSearch.Click += btnSearch_Click;

        //
        // btnClose (secondary)
        //
        btnClose.BackColor = Color.White;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClose.FlatAppearance.BorderSize = 1;
        btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.ForeColor = Color.FromArgb(30, 41, 59);
        btnClose.Location = new Point(520, 390);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(180, 32);
        btnClose.TabIndex = 4;
        btnClose.Text = "Close";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;

        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblStatus.Location = new Point(24, 462);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(0, 19);
        lblStatus.TabIndex = 5;

        //
        // ReservationListForm
        //
        Controls.Add(lblStatus);
        Controls.Add(btnClose);
        Controls.Add(btnSearch);
        Controls.Add(grpFilter);
        Controls.Add(dgvReservations);
        Controls.Add(lblTitle);
        ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
        grpFilter.ResumeLayout(false);
        grpFilter.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView dgvReservations;
    private GroupBox grpFilter;
    private CheckBox chkFilterByDate;
    private DateTimePicker dtpFilterDate;
    private Label lblRoomFilter;
    private ComboBox cmbRoomFilter;
    private Button btnSearch;
    private Button btnClose;
    private Label lblStatus;
    private DataGridViewTextBoxColumn colId;
    private DataGridViewTextBoxColumn colRoom;
    private DataGridViewTextBoxColumn colTitle;
    private DataGridViewTextBoxColumn colStart;
    private DataGridViewTextBoxColumn colEnd;
    private DataGridViewTextBoxColumn colUser;
    private Label lblTitle;
}
