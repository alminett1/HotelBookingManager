namespace HotelBookingManager;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    //Declare a BookingManager Object
    private readonly BookingManager manager = new();

    //Events
    private void btnBook_Click(object sender, EventArgs e) => BookRoom();
    private void btnCancel_Click(object sender, EventArgs e) => CancelBooking();
    private void btnView_Click(object sender, EventArgs e) => RefreshList();
    private void btnExit_Click(object sender, EventArgs e) => Close();



    //Void to Book a Hotel Room
    private void BookRoom()
    {
        try
        {
            var room = txtRoom.Text.Trim();
            var guest = txtGuest.Text.Trim();
            var c_in = dtIn.Value;
            var c_out = dtOut.Value;

            //Validate that Guest and Room Number are not Empty
            if (string.IsNullOrWhiteSpace(room) || string.IsNullOrWhiteSpace(guest))
                throw new ArgumentException("Guest and room are required.");
            //Validate that check out is after check in
            if (c_out <= c_in)
                throw new ArgumentException("Check-Out must be after Check-In. ");

            //Create a booking and add it 
            var b = new Booking(room, guest, c_in, c_out);
            manager.Add(b);

            //Call Helpers
            RefreshList();
            ClearInputs();
            SetStatus($"Room {room} book for {guest}.", success: true);


           
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            SetStatus(ex.Message, success: false);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            SetStatus(ex.Message, success: false);
        }
        catch(Exception ex)
        {
            MessageBox.Show("Unexpected error. See details.\n", ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetStatus("Unexpected Error.", success: false);
        }
    }

    //void to Cancel a Booking
    private void CancelBooking()
    {
        //get information from the text boxes
        var room = txtRoom.Text.Trim();
        var guest = txtGuest.Text.Trim();

        //Reject empty textboxes
        if (string.IsNullOrWhiteSpace(room) || string.IsNullOrWhiteSpace(guest))
        {
            MessageBox.Show("Enter both Room and Guest to cancel.", "Cancel Booking",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;

        }

        //Attempt to Cancel the reservation
        var ok = manager.Cancel(room, guest);
        if (ok)
        {
            RefreshList();
            ClearInputs();
            SetStatus($"Cancel booking for {guest} in room {room}.", success: true);

        }
        else
        {
            MessageBox.Show("No matching booking found.", "Cancel Booking,",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            SetStatus($"No matching booking found.", success: false);
        }
    }

            //method to refresh the bookings List View
            private void RefreshList()
            {
                lvBookings.BeginUpdate();
                lvBookings.Items.Clear();

                foreach (var b in manager.All())
                {
                    var item = new ListViewItem(new[]
                        {
                        b.RoomNumber,
                        b.CheckIn.ToString("yyyy-MM-dd HH:mm"),
                        b.CheckOut.ToString("yyyy-MM-dd HH:mm"),
                        b.GuestName
                    });
                    lvBookings.Items.Add(item);



                }

                lvBookings.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
                lvBookings.EndUpdate();
                SetStatus($"Loaded{lvBookings.Items.Count} booking(s).", success: true);
            }

    //void to load selected booking into inputs
    private void LoadSelectionIntoInputs()
    {
        if (lvBookings.SelectedItems.Count == 0) return;
        var sel = lvBookings.SelectedItems[0];
        txtRoom.Text = sel.SubItems[0].Text;
        dtIn.Value = DateTime.Parse(sel.SubItems[1].Text);
        dtOut.Value= DateTime.Parse(sel.SubItems[2].Text);
        txtGuest.Text = sel.SubItems[3].Text;
        SetStatus("Loaded selection into inputs.", success: true);
    }

    //void to update the Status Label
    private void SetStatus(string message, bool success)
    {
        lblStatus.Text = message;
        lblStatus.ForeColor = success ? Color.FromArgb(24, 128, 26) : Color.FromArgb(176, 32, 32);

    }

    //Void to clear all inputs
    private void ClearInputs()
    {
        txtGuest.Clear();
        txtRoom.Clear();
        txtGuest.Focus();
        
    }


    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblWelcomeLabel = new Label();
        lblGuestName = new Label();
        lblRoomNumber = new Label();
        lblCheckIn = new Label();
        lblCheckOut = new Label();
        txtGuest = new TextBox();
        txtRoom = new TextBox();
        dtIn = new DateTimePicker();
        dtOut = new DateTimePicker();
        btnBook = new Button();
        btnCancelBooking = new Button();
        btnView = new Button();
        btnExit = new Button();
        lblStatus = new Label();
        lvBookings = new ListView();
        Room = new ColumnHeader();
        Check_In = new ColumnHeader();
        Check_Out = new ColumnHeader();
        columnHeader2 = new ColumnHeader();
        SuspendLayout();
        // 
        // lblWelcomeLabel
        // 
        lblWelcomeLabel.AutoSize = true;
        lblWelcomeLabel.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblWelcomeLabel.ForeColor = Color.White;
        lblWelcomeLabel.Location = new Point(218, 23);
        lblWelcomeLabel.Name = "lblWelcomeLabel";
        lblWelcomeLabel.Size = new Size(481, 45);
        lblWelcomeLabel.TabIndex = 0;
        lblWelcomeLabel.Text = "Welcome to the Wrenfield Hotel";
        lblWelcomeLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblGuestName
        // 
        lblGuestName.AutoSize = true;
        lblGuestName.ForeColor = Color.White;
        lblGuestName.Location = new Point(24, 89);
        lblGuestName.Name = "lblGuestName";
        lblGuestName.Size = new Size(109, 25);
        lblGuestName.TabIndex = 1;
        lblGuestName.Text = "Guest Name";
        lblGuestName.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblRoomNumber
        // 
        lblRoomNumber.AutoSize = true;
        lblRoomNumber.ForeColor = Color.White;
        lblRoomNumber.Location = new Point(462, 92);
        lblRoomNumber.Name = "lblRoomNumber";
        lblRoomNumber.Size = new Size(134, 25);
        lblRoomNumber.TabIndex = 2;
        lblRoomNumber.Text = "Room Number:";
        // 
        // lblCheckIn
        // 
        lblCheckIn.AutoSize = true;
        lblCheckIn.ForeColor = Color.White;
        lblCheckIn.Location = new Point(57, 161);
        lblCheckIn.Name = "lblCheckIn";
        lblCheckIn.Size = new Size(85, 25);
        lblCheckIn.TabIndex = 3;
        lblCheckIn.Text = "Check-In:";
        // 
        // lblCheckOut
        // 
        lblCheckOut.AutoSize = true;
        lblCheckOut.ForeColor = Color.White;
        lblCheckOut.Location = new Point(475, 156);
        lblCheckOut.Name = "lblCheckOut";
        lblCheckOut.Size = new Size(100, 25);
        lblCheckOut.TabIndex = 4;
        lblCheckOut.Text = "Check-Out:";
        // 
        // txtGuest
        // 
        txtGuest.Location = new Point(148, 86);
        txtGuest.Name = "txtGuest";
        txtGuest.Size = new Size(300, 31);
        txtGuest.TabIndex = 5;
        txtGuest.Text = "Guest Name";
        txtGuest.Click += txtGuest_TextChanged;
        txtGuest.TextChanged += txtGuest_TextChanged;
        // 
        // txtRoom
        // 
        txtRoom.Location = new Point(614, 89);
        txtRoom.Name = "txtRoom";
        txtRoom.Size = new Size(150, 31);
        txtRoom.TabIndex = 6;
        txtRoom.Text = "Room (e.g. 101)";
        // 
        // dtIn
        // 
        dtIn.Location = new Point(148, 156);
        dtIn.Name = "dtIn";
        dtIn.Size = new Size(321, 31);
        dtIn.TabIndex = 7;
        // 
        // dtOut
        // 
        dtOut.Location = new Point(614, 156);
        dtOut.Name = "dtOut";
        dtOut.Size = new Size(359, 31);
        dtOut.TabIndex = 8;
        dtOut.ValueChanged += dtOut_ValueChanged;
        // 
        // btnBook
        // 
        btnBook.Location = new Point(104, 259);
        btnBook.Name = "btnBook";
        btnBook.Size = new Size(165, 34);
        btnBook.TabIndex = 9;
        btnBook.Text = "Book Room";
        btnBook.UseVisualStyleBackColor = true;
        btnBook.Click += btnBook_Click;
        // 
        // btnCancelBooking
        // 
        btnCancelBooking.Location = new Point(348, 259);
        btnCancelBooking.Name = "btnCancelBooking";
        btnCancelBooking.Size = new Size(165, 34);
        btnCancelBooking.TabIndex = 10;
        btnCancelBooking.Text = "Cancel Booking";
        btnCancelBooking.UseVisualStyleBackColor = true;
        btnCancelBooking.Click += btnCancel_Click;
        // 
        // btnView
        // 
        btnView.Location = new Point(588, 259);
        btnView.Name = "btnView";
        btnView.Size = new Size(167, 34);
        btnView.TabIndex = 11;
        btnView.Text = "View All Bookings";
        btnView.UseVisualStyleBackColor = true;
        btnView.Click += btnView_Click;
        // 
        // btnExit
        // 
        btnExit.Location = new Point(806, 259);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(167, 34);
        btnExit.TabIndex = 12;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = true;
        btnExit.Click += btnExit_Click;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.ForeColor = Color.White;
        lblStatus.Location = new Point(59, 624);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(61, 30);
        lblStatus.TabIndex = 13;
        lblStatus.Text = "Ready.";
        lblStatus.UseCompatibleTextRendering = true;
        // 
        // lvBookings
        // 
        lvBookings.Columns.AddRange(new ColumnHeader[] { Room, Check_In, Check_Out, columnHeader2 });
        lvBookings.Location = new Point(104, 351);
        lvBookings.Name = "lvBookings";
        lvBookings.Size = new Size(858, 242);
        lvBookings.TabIndex = 14;
        lvBookings.UseCompatibleStateImageBehavior = false;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Black;
        ClientSize = new Size(1128, 804);
        Controls.Add(lvBookings);
        Controls.Add(lblStatus);
        Controls.Add(btnExit);
        Controls.Add(btnView);
        Controls.Add(btnCancelBooking);
        Controls.Add(btnBook);
        Controls.Add(dtOut);
        Controls.Add(dtIn);
        Controls.Add(txtRoom);
        Controls.Add(txtGuest);
        Controls.Add(lblCheckOut);
        Controls.Add(lblCheckIn);
        Controls.Add(lblRoomNumber);
        Controls.Add(lblGuestName);
        Controls.Add(lblWelcomeLabel);
        Name = "MainForm";
        Text = "Hotel Booking Manager";
        Click += txtGuest_TextChanged;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblWelcomeLabel;
    private Label lblGuestName;
    private Label lblRoomNumber;
    private Label lblCheckIn;
    private Label lblCheckOut;
    private TextBox txtGuest;
    private TextBox txtRoom;
    private DateTimePicker dtIn;
    private DateTimePicker dtOut;
    private Button btnBook;
    private Button btnCancelBooking;
    private Button btnView;
    private Button btnExit;
    private Label lblStatus;
    private ListView lvBookings;
    private ColumnHeader Room;
    private ColumnHeader Check_In;
    private ColumnHeader Check_Out;
    private ColumnHeader columnHeader2;
}
