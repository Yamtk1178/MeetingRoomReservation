namespace MeetingRoomReservation.Forms;

partial class ManageRoomsForm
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
        dgvRooms = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colName = new DataGridViewTextBoxColumn();
        colCapacity = new DataGridViewTextBoxColumn();
        colLocation = new DataGridViewTextBoxColumn();
        colActive = new DataGridViewTextBoxColumn();
        grpEdit = new GroupBox();
        txtLocation = new TextBox();
        lblLocation = new Label();
        txtCapacity = new TextBox();
        lblCapacity = new Label();
        txtName = new TextBox();
        lblName = new Label();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClose = new Button();
        lblStatus = new Label();
        lblTitle = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
        grpEdit.SuspendLayout();
        SuspendLayout();

        //
        // ManageRoomsForm (modern)
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(720, 480);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ManageRoomsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Manage Rooms";

        //
        // lblTitle
        //
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.Location = new Point(24, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(ClientSize.Width - 48, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Manage Rooms";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        //
        // dgvRooms
        //
        dgvRooms.AllowUserToAddRows = false;
        dgvRooms.AlternatingRowsDefaultCellStyle = alternateStyle;
        dgvRooms.BackgroundColor = Color.White;
        dgvRooms.BorderStyle = BorderStyle.None;
        dgvRooms.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvRooms.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvRooms.ColumnHeadersDefaultCellStyle = headerStyle;
        dgvRooms.ColumnHeadersHeight = 34;
        dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvRooms.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colCapacity, colLocation, colActive });
        dgvRooms.DefaultCellStyle = cellStyle;
        dgvRooms.EnableHeadersVisualStyles = false;
        dgvRooms.GridColor = Color.FromArgb(226, 232, 240);
        dgvRooms.Location = new Point(24, 60);
        dgvRooms.MultiSelect = false;
        dgvRooms.Name = "dgvRooms";
        dgvRooms.ReadOnly = true;
        dgvRooms.RowHeadersVisible = false;
        dgvRooms.RowTemplate.Height = 32;
        dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvRooms.Size = new Size(672, 240);
        dgvRooms.TabIndex = 1;
        dgvRooms.SelectionChanged += dgvRooms_SelectionChanged;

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
        // colName
        //
        colName.HeaderText = "Name";
        colName.Name = "colName";
        colName.ReadOnly = true;
        colName.Width = 160;

        //
        // colCapacity
        //
        colCapacity.HeaderText = "Capacity";
        colCapacity.Name = "colCapacity";
        colCapacity.ReadOnly = true;
        colCapacity.Width = 90;

        //
        // colLocation
        //
        colLocation.HeaderText = "Location";
        colLocation.Name = "colLocation";
        colLocation.ReadOnly = true;
        colLocation.Width = 200;

        //
        // colActive
        //
        colActive.HeaderText = "Active";
        colActive.Name = "colActive";
        colActive.ReadOnly = true;
        colActive.Width = 80;

        //
        // grpEdit
        //
        grpEdit.BackColor = Color.White;
        grpEdit.Controls.Add(txtLocation);
        grpEdit.Controls.Add(lblLocation);
        grpEdit.Controls.Add(txtCapacity);
        grpEdit.Controls.Add(lblCapacity);
        grpEdit.Controls.Add(txtName);
        grpEdit.Controls.Add(lblName);
        grpEdit.ForeColor = Color.FromArgb(51, 65, 85);
        grpEdit.Location = new Point(24, 316);
        grpEdit.Name = "grpEdit";
        grpEdit.Size = new Size(420, 120);
        grpEdit.TabIndex = 2;
        grpEdit.TabStop = false;
        grpEdit.Text = "Room details";

        //
        // txtLocation
        //
        txtLocation.BackColor = Color.White;
        txtLocation.BorderStyle = BorderStyle.FixedSingle;
        txtLocation.Location = new Point(110, 86);
        txtLocation.Name = "txtLocation";
        txtLocation.Size = new Size(290, 25);
        txtLocation.TabIndex = 5;

        //
        // lblLocation
        //
        lblLocation.AutoSize = true;
        lblLocation.ForeColor = Color.FromArgb(51, 65, 85);
        lblLocation.Location = new Point(20, 90);
        lblLocation.Name = "lblLocation";
        lblLocation.Size = new Size(62, 19);
        lblLocation.TabIndex = 4;
        lblLocation.Text = "Location";

        //
        // txtCapacity
        //
        txtCapacity.BackColor = Color.White;
        txtCapacity.BorderStyle = BorderStyle.FixedSingle;
        txtCapacity.Location = new Point(110, 54);
        txtCapacity.Name = "txtCapacity";
        txtCapacity.Size = new Size(100, 25);
        txtCapacity.TabIndex = 3;

        //
        // lblCapacity
        //
        lblCapacity.AutoSize = true;
        lblCapacity.ForeColor = Color.FromArgb(51, 65, 85);
        lblCapacity.Location = new Point(20, 58);
        lblCapacity.Name = "lblCapacity";
        lblCapacity.Size = new Size(67, 19);
        lblCapacity.TabIndex = 2;
        lblCapacity.Text = "Capacity";

        //
        // txtName
        //
        txtName.BackColor = Color.White;
        txtName.BorderStyle = BorderStyle.FixedSingle;
        txtName.Location = new Point(110, 22);
        txtName.Name = "txtName";
        txtName.Size = new Size(290, 25);
        txtName.TabIndex = 1;

        //
        // lblName
        //
        lblName.AutoSize = true;
        lblName.ForeColor = Color.FromArgb(51, 65, 85);
        lblName.Location = new Point(20, 26);
        lblName.Name = "lblName";
        lblName.Size = new Size(47, 19);
        lblName.TabIndex = 0;
        lblName.Text = "Name";

        //
        // btnAdd (primary)
        //
        btnAdd.BackColor = Color.FromArgb(59, 130, 246);
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
        btnAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(468, 320);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(200, 32);
        btnAdd.TabIndex = 3;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;

        //
        // btnUpdate (secondary)
        //
        btnUpdate.BackColor = Color.White;
        btnUpdate.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnUpdate.FlatAppearance.BorderSize = 1;
        btnUpdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.ForeColor = Color.FromArgb(30, 41, 59);
        btnUpdate.Location = new Point(468, 358);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(200, 32);
        btnUpdate.TabIndex = 4;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = false;
        btnUpdate.Click += btnUpdate_Click;

        //
        // btnDelete (danger)
        //
        btnDelete.BackColor = Color.FromArgb(239, 68, 68);
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 38, 38);
        btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 28, 28);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(468, 396);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(200, 32);
        btnDelete.TabIndex = 5;
        btnDelete.Text = "Deactivate";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;

        //
        // btnClose (secondary)
        //
        btnClose.BackColor = Color.White;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnClose.FlatAppearance.BorderSize = 1;
        btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.ForeColor = Color.FromArgb(30, 41, 59);
        btnClose.Location = new Point(468, 434);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(200, 32);
        btnClose.TabIndex = 6;
        btnClose.Text = "Close";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;

        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblStatus.Location = new Point(24, 446);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(0, 19);
        lblStatus.TabIndex = 7;

        //
        // ManageRoomsForm
        //
        Controls.Add(lblStatus);
        Controls.Add(btnClose);
        Controls.Add(btnDelete);
        Controls.Add(btnUpdate);
        Controls.Add(btnAdd);
        Controls.Add(grpEdit);
        Controls.Add(dgvRooms);
        Controls.Add(lblTitle);
        ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
        grpEdit.ResumeLayout(false);
        grpEdit.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DataGridView dgvRooms;
    private GroupBox grpEdit;
    private TextBox txtName;
    private Label lblName;
    private TextBox txtCapacity;
    private Label lblCapacity;
    private TextBox txtLocation;
    private Label lblLocation;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClose;
    private Label lblStatus;
    private DataGridViewTextBoxColumn colId;
    private DataGridViewTextBoxColumn colName;
    private DataGridViewTextBoxColumn colCapacity;
    private DataGridViewTextBoxColumn colLocation;
    private DataGridViewTextBoxColumn colActive;
    private Label lblTitle;
}
