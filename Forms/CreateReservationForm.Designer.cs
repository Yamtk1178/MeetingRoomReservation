namespace MeetingRoomReservation.Forms;

partial class CreateReservationForm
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
        lblHeader = new Label();
        lblTitle = new Label();
        txtTitle = new TextBox();
        lblRoom = new Label();
        cmbRoom = new ComboBox();
        lblStart = new Label();
        dtpStart = new DateTimePicker();
        lblEnd = new Label();
        dtpEnd = new DateTimePicker();
        lblDescription = new Label();
        txtDescription = new TextBox();
        btnCreate = new Button();
        btnCancel = new Button();
        SuspendLayout();

        //
        // CreateReservationForm (modern)
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(520, 380);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CreateReservationForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Create Reservation";

        //
        // lblHeader
        //
        lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblHeader.Location = new Point(24, 20);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(ClientSize.Width - 48, 30);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "Create Reservation";
        lblHeader.TextAlign = ContentAlignment.MiddleCenter;
        lblHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.ForeColor = Color.FromArgb(51, 65, 85);
        lblTitle.Location = new Point(40, 86);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(34, 19);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Title";

        //
        // txtTitle
        //
        txtTitle.BackColor = Color.White;
        txtTitle.BorderStyle = BorderStyle.FixedSingle;
        txtTitle.Location = new Point(170, 82);
        txtTitle.Name = "txtTitle";
        txtTitle.Size = new Size(300, 25);
        txtTitle.TabIndex = 2;

        //
        // lblRoom
        //
        lblRoom.AutoSize = true;
        lblRoom.ForeColor = Color.FromArgb(51, 65, 85);
        lblRoom.Location = new Point(40, 126);
        lblRoom.Name = "lblRoom";
        lblRoom.Size = new Size(45, 19);
        lblRoom.TabIndex = 3;
        lblRoom.Text = "Room";

        //
        // cmbRoom
        //
        cmbRoom.BackColor = Color.White;
        cmbRoom.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRoom.FlatStyle = FlatStyle.Flat;
        cmbRoom.FormattingEnabled = true;
        cmbRoom.Location = new Point(170, 122);
        cmbRoom.Name = "cmbRoom";
        cmbRoom.Size = new Size(220, 25);
        cmbRoom.TabIndex = 4;

        //
        // lblStart
        //
        lblStart.AutoSize = true;
        lblStart.ForeColor = Color.FromArgb(51, 65, 85);
        lblStart.Location = new Point(40, 166);
        lblStart.Name = "lblStart";
        lblStart.Size = new Size(69, 19);
        lblStart.TabIndex = 5;
        lblStart.Text = "Start time";

        //
        // dtpStart
        //
        dtpStart.CustomFormat = "yyyy-MM-dd HH:mm";
        dtpStart.Format = DateTimePickerFormat.Custom;
        dtpStart.Location = new Point(170, 162);
        dtpStart.Name = "dtpStart";
        dtpStart.Size = new Size(200, 25);
        dtpStart.TabIndex = 6;

        //
        // lblEnd
        //
        lblEnd.AutoSize = true;
        lblEnd.ForeColor = Color.FromArgb(51, 65, 85);
        lblEnd.Location = new Point(40, 206);
        lblEnd.Name = "lblEnd";
        lblEnd.Size = new Size(64, 19);
        lblEnd.TabIndex = 7;
        lblEnd.Text = "End time";

        //
        // dtpEnd
        //
        dtpEnd.CustomFormat = "yyyy-MM-dd HH:mm";
        dtpEnd.Format = DateTimePickerFormat.Custom;
        dtpEnd.Location = new Point(170, 202);
        dtpEnd.Name = "dtpEnd";
        dtpEnd.Size = new Size(200, 25);
        dtpEnd.TabIndex = 8;

        //
        // lblDescription
        //
        lblDescription.AutoSize = true;
        lblDescription.ForeColor = Color.FromArgb(51, 65, 85);
        lblDescription.Location = new Point(40, 246);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(79, 19);
        lblDescription.TabIndex = 9;
        lblDescription.Text = "Description";

        //
        // txtDescription
        //
        txtDescription.BackColor = Color.White;
        txtDescription.BorderStyle = BorderStyle.FixedSingle;
        txtDescription.Location = new Point(170, 242);
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.ScrollBars = ScrollBars.Vertical;
        txtDescription.Size = new Size(300, 70);
        txtDescription.TabIndex = 10;

        //
        // btnCreate (primary)
        //
        btnCreate.BackColor = Color.FromArgb(59, 130, 246);
        btnCreate.FlatAppearance.BorderSize = 0;
        btnCreate.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
        btnCreate.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
        btnCreate.FlatStyle = FlatStyle.Flat;
        btnCreate.ForeColor = Color.White;
        btnCreate.Location = new Point(170, 322);
        btnCreate.Name = "btnCreate";
        btnCreate.Size = new Size(110, 32);
        btnCreate.TabIndex = 11;
        btnCreate.Text = "Create";
        btnCreate.UseVisualStyleBackColor = false;
        btnCreate.Click += btnCreate_Click;

        //
        // btnCancel (secondary)
        //
        btnCancel.BackColor = Color.White;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnCancel.FlatAppearance.BorderSize = 1;
        btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.ForeColor = Color.FromArgb(30, 41, 59);
        btnCancel.Location = new Point(300, 322);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(110, 32);
        btnCancel.TabIndex = 12;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.Click += btnCancel_Click;

        //
        // CreateReservationForm
        //
        Controls.Add(btnCancel);
        Controls.Add(btnCreate);
        Controls.Add(txtDescription);
        Controls.Add(lblDescription);
        Controls.Add(dtpEnd);
        Controls.Add(lblEnd);
        Controls.Add(dtpStart);
        Controls.Add(lblStart);
        Controls.Add(cmbRoom);
        Controls.Add(lblRoom);
        Controls.Add(txtTitle);
        Controls.Add(lblTitle);
        Controls.Add(lblHeader);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblHeader;
    private Label lblTitle;
    private TextBox txtTitle;
    private Label lblRoom;
    private ComboBox cmbRoom;
    private Label lblStart;
    private DateTimePicker dtpStart;
    private Label lblEnd;
    private DateTimePicker dtpEnd;
    private Label lblDescription;
    private TextBox txtDescription;
    private Button btnCreate;
    private Button btnCancel;
}
