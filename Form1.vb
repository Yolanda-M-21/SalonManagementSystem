
Imports System.Data.OleDb
Imports System.Drawing.Drawing2D

Public Class frmBookAppointment

    Private Sub frmBookAppointment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Initialize database connection
            DatabaseHelper.Init("C:\Users\user\OneDrive\Documents\GlamHub.mdb")

            If Not DatabaseHelper.TestConnection() Then
                MessageBox.Show("Cannot connect to database. Please check the database file.",
                              "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            ' Setup form controls
            InitializeForm()
            LoadServices()
            LoadTimeSlots()
            SetMaxLengths()

            ' Set default date (today)
            dtpDate.Value = DateTime.Today
            dtpDate.MinDate = DateTime.Today
            dtpDate.MaxDate = DateTime.Today.AddMonths(3) ' Book up to 3 months in advance

            lblStatus.Text = "Ready to book your appointment"

        Catch ex As Exception
            MessageBox.Show($"Initialization failed: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub InitializeForm()
        ' Configure form appearance
        Me.BackColor = Color.FromArgb(249, 245, 255) ' Light purple background
        Me.Font = New Font("Segoe UI", 9)
        Me.Size = New Size(1000, 650)
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Configure date picker
        dtpDate.Format = DateTimePickerFormat.Custom
        dtpDate.CustomFormat = "dd MMMM yyyy"
        dtpDate.Font = New Font("Segoe UI", 10)

        ' Set form title with current date
        Me.Text = "Book Your Appointment - God's Grace Salon"

        ' Style buttons
        StyleButton(btnBook, Color.FromArgb(103, 58, 183), Color.White) ' Purple
        StyleButton(btnClear, Color.FromArgb(120, 144, 156), Color.White) ' Gray

        ' Set consistent control sizes
        txtFName.Size = New Size(300, 35)
        txtPNum.Size = New Size(300, 35)
        txtEmail.Size = New Size(300, 35)
        cboService.Size = New Size(300, 35)
        cbotimeSlot.Size = New Size(200, 35)
        dtpDate.Size = New Size(200, 35)

        ' Configure labels
        ConfigureLabels()





        ' Add header
        AddHeader()
    End Sub

    Private Sub ConfigureLabels()
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Label AndAlso ctrl.Name.StartsWith("lbl") Then
                ctrl.Font = New Font("Segoe UI", 10, FontStyle.Bold)
                ctrl.ForeColor = Color.FromArgb(69, 39, 160)
            End If
        Next
    End Sub

    Private Sub StyleButton(btn As Button, backColor As Color, foreColor As Color)
        btn.BackColor = backColor
        btn.ForeColor = foreColor
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btn.Size = New Size(140, 40)
        btn.Cursor = Cursors.Hand

        ' Add hover effects
        AddHandler btn.MouseEnter, AddressOf Button_MouseEnter
        AddHandler btn.MouseLeave, AddressOf Button_MouseLeave
    End Sub

    Private Sub Button_MouseEnter(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        btn.BackColor = ControlPaint.Dark(btn.BackColor, 0.1)
    End Sub

    Private Sub Button_MouseLeave(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        If btn.Name = "btnBook" Then
            btn.BackColor = Color.FromArgb(103, 58, 183)
        Else
            btn.BackColor = Color.FromArgb(120, 144, 156)
        End If
    End Sub

    Private Sub AddHeader()
        Dim headerPanel As New Panel()
        headerPanel.Size = New Size(Me.Width, 80)
        headerPanel.Location = New Point(0, 0)
        headerPanel.BackColor = Color.FromArgb(103, 58, 183)

        Dim titleLabel As New Label()
        titleLabel.Text = "BOOK YOUR APPOINTMENT"
        titleLabel.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        titleLabel.ForeColor = Color.White
        titleLabel.AutoSize = True
        titleLabel.Location = New Point(20, 25)

        Dim subtitleLabel As New Label()
        subtitleLabel.Text = "God's Grace Salon"
        subtitleLabel.Font = New Font("Segoe UI", 10, FontStyle.Italic)
        subtitleLabel.ForeColor = Color.White
        subtitleLabel.AutoSize = True
        subtitleLabel.Location = New Point(22, 50)

        headerPanel.Controls.Add(titleLabel)
        headerPanel.Controls.Add(subtitleLabel)
        Me.Controls.Add(headerPanel)


    End Sub

    Private Sub SetMaxLengths()
        txtFName.MaxLength = 100
        txtPNum.MaxLength = 20
        txtEmail.MaxLength = 100
    End Sub

    Private Sub LoadServices()
        Try
            Dim sql = "SELECT ServiceID, ServiceName, Price, Duration FROM Services WHERE Active = True ORDER BY ServiceName"
            Dim dt = DatabaseHelper.GetDataTable(sql)

            cboService.DataSource = dt
            cboService.DisplayMember = "ServiceName"
            cboService.ValueMember = "ServiceID"
            cboService.DropDownStyle = ComboBoxStyle.DropDownList
            cboService.Font = New Font("Segoe UI", 10)

            ' Add service details to display
            cboService.DropDownWidth = 400

        Catch ex As Exception
            MessageBox.Show($"Error loading services: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadTimeSlots()
        Try
            cbotimeSlot.Items.Clear()

            ' Generate time slots from 8:00 AM to 6:00 PM, every 30 minutes
            Dim timeSlots As New List(Of String)
            Dim startTime As New TimeSpan(8, 0, 0) ' 8:00 AM
            Dim endTime As New TimeSpan(18, 0, 0)  ' 6:00 PM

            Dim currentTime As TimeSpan = startTime
            While currentTime <= endTime
                Dim timeString = FormatTimeSpan(currentTime)
                timeSlots.Add(timeString)
                currentTime = currentTime.Add(New TimeSpan(0, 30, 0))
            End While

            cbotimeSlot.Items.AddRange(timeSlots.ToArray())
            cbotimeSlot.DropDownStyle = ComboBoxStyle.DropDownList
            cbotimeSlot.Font = New Font("Segoe UI", 10)

        Catch ex As Exception
            MessageBox.Show($"Error loading time slots: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function FormatTimeSpan(time As TimeSpan) As String
        Dim hours As Integer = time.Hours
        Dim minutes As Integer = time.Minutes
        Dim period As String = If(hours < 12, "AM", "PM")

        ' Convert to 12-hour format
        If hours > 12 Then hours -= 12
        If hours = 0 Then hours = 12

        Return $"{hours}:{minutes:D2} {period}"
    End Function

    ' Service selection change - show price and duration
    Private Sub cboService_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboService.SelectedIndexChanged
        If cboService.SelectedIndex >= 0 Then
            Try
                Dim selectedRow As DataRowView = TryCast(cboService.SelectedItem, DataRowView)
                If selectedRow IsNot Nothing Then
                    Dim price As Decimal = 0D
                    Dim duration As Integer = 0

                    ' Safe conversion for price
                    If Not IsDBNull(selectedRow("Price")) Then
                        Decimal.TryParse(selectedRow("Price").ToString(), price)
                    End If

                    ' Safe conversion for duration
                    If Not IsDBNull(selectedRow("Duration")) Then
                        Integer.TryParse(selectedRow("Duration").ToString(), duration)
                    End If

                    lblServiceDetails.Text = $"Price: R{price:N2} | Duration: {duration} minutes"
                End If
            Catch ex As Exception
                ' Silent fail for service details display
                lblServiceDetails.Text = "Price: R0.00 | Duration: 0 minutes"
            End Try
        End If
    End Sub

    ' Real-time availability checking
    Private Sub cboTimeSlot_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbotimeSlot.SelectedIndexChanged
        If cbotimeSlot.SelectedIndex >= 0 AndAlso dtpDate.Value >= DateTime.Today Then
            CheckTimeSlotAvailability()
        End If
    End Sub

    Private Sub dtpDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpDate.ValueChanged
        ' Update status when date changes
        lblStatus.Text = $"Booking for {dtpDate.Value:dd MMMM yyyy}"

        ' Check availability if time slot is selected
        If cbotimeSlot.SelectedIndex >= 0 Then
            CheckTimeSlotAvailability()
        End If
    End Sub

    Private Sub CheckTimeSlotAvailability()
        Try
            If IsTimeSlotAvailable() Then
                lblTimeSlotStatus.Text = "✓ Time slot available"
                lblTimeSlotStatus.ForeColor = Color.Green
            Else
                lblTimeSlotStatus.Text = "✗ Time slot booked"
                lblTimeSlotStatus.ForeColor = Color.Red
            End If
        Catch ex As Exception
            lblTimeSlotStatus.Text = "? Availability unknown"
            lblTimeSlotStatus.ForeColor = Color.Orange
        End Try
    End Sub

    Private Function ValidateBooking() As Boolean
        ' Full Name validation
        If String.IsNullOrWhiteSpace(txtFName.Text) OrElse txtFName.Text.Trim().Length < 2 Then
            MessageBox.Show("Please enter your full name (minimum 2 characters).", "Validation Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtFName.Focus()
            Return False
        End If

        ' Phone Number validation
        If String.IsNullOrWhiteSpace(txtPNum.Text) Then
            MessageBox.Show("Please enter your phone number.", "Validation Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPNum.Focus()
            Return False
        End If

        ' Basic phone validation (at least 10 digits)
        Dim cleanPhone = New String(txtPNum.Text.Where(Function(c) Char.IsDigit(c)).ToArray())
        If cleanPhone.Length < 10 Then
            MessageBox.Show("Please enter a valid phone number (at least 10 digits).", "Validation Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPNum.Focus()
            Return False
        End If

        ' Email validation (optional but must be valid if provided)
        If Not String.IsNullOrWhiteSpace(txtEmail.Text) Then
            Try
                Dim addr = New System.Net.Mail.MailAddress(txtEmail.Text)
                If addr.Address <> txtEmail.Text Then
                    Throw New FormatException()
                End If
            Catch
                MessageBox.Show("Please enter a valid email address.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtEmail.Focus()
                Return False
            End Try
        End If

        ' Service selection validation
        If cboService.SelectedIndex = -1 Then
            MessageBox.Show("Please select a service.", "Validation Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboService.Focus()
            Return False
        End If

        ' Date validation
        If dtpDate.Value < DateTime.Today Then
            MessageBox.Show("Booking date cannot be in the past.", "Validation Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpDate.Focus()
            Return False
        End If

        ' Time slot validation
        If cbotimeSlot.SelectedIndex = -1 Then
            MessageBox.Show("Please select your preferred time slot.", "Validation Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cbotimeSlot.Focus()
            Return False
        End If

        ' Check if the selected time slot is available
        If Not IsTimeSlotAvailable() Then
            MessageBox.Show("The selected time slot is not available. Please choose another time.",
                      "Time Slot Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cbotimeSlot.Focus()
            Return False
        End If

        Return True
    End Function

    Private Function IsTimeSlotAvailable() As Boolean
        Try
            Dim selectedDate = dtpDate.Value.Date
            Dim selectedTimeSlot = cbotimeSlot.SelectedItem?.ToString()

            If String.IsNullOrEmpty(selectedTimeSlot) Then Return True

            ' Check if there are any existing bookings for this date and time
            Dim sql = "SELECT COUNT(*) FROM Appointments " &
                 "WHERE AppointDate = @AppointmentDate " &
                 "AND TimeSlot = @TimeSlot " &
                 "AND Status <> 'Cancelled'"

            Dim parameters As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@AppointmentDate", selectedDate, OleDbType.Date),
            DatabaseHelper.CreateParam("@TimeSlot", selectedTimeSlot, OleDbType.VarChar)
        }

            Dim count = DatabaseHelper.ExecuteScalar(Of Integer)(sql, parameters, 0)
            Return count = 0

        Catch ex As Exception
            ' If there's an error checking availability, assume it's available
            Return True
        End Try
    End Function

    Private Sub btnBookAppointment_Click(sender As Object, e As EventArgs) Handles btnBook.Click
        If Not ValidateBooking() Then Exit Sub

        Try
            ' Show loading state
            btnBook.Enabled = False
            btnBook.Text = "Booking..."
            Application.DoEvents()

            ' Create or get client
            Dim clientId As Integer = GetOrCreateClient()
            If clientId <= 0 Then
                MessageBox.Show("Failed to create or retrieve client record.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Get service details
            Dim serviceId As Integer
            Dim serviceName As String = ""
            Dim servicePrice As Decimal = 0D

            If cboService.SelectedValue IsNot Nothing AndAlso Integer.TryParse(cboService.SelectedValue.ToString(), serviceId) Then
                serviceName = cboService.Text
                servicePrice = GetServicePrice(serviceId)
            Else
                MessageBox.Show("Invalid service selection.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Generate booking reference
            Dim bookingRef = GenerateBookingReference()

            ' Insert appointment
            Dim sql = "INSERT INTO Appointments ([BookingReference], [CustomerID], [ServiceID], " &
                 "[AppointDate], [TimeSlot], [Status], [TotalAmount], [CreatedDate]) " &
                 "VALUES (@BookingRef, @ClientID, @ServiceID, @AppointmentDate, " &
                 "@TimeSlot, @Status, @TotalAmount, @CreatedDate)"

            Dim parameters As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@BookingRef", bookingRef, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@ClientID", clientId, OleDbType.Integer),
            DatabaseHelper.CreateParam("@ServiceID", serviceId, OleDbType.Integer),
            DatabaseHelper.CreateParam("@AppointmentDate", dtpDate.Value.Date, OleDbType.Date),
            DatabaseHelper.CreateParam("@TimeSlot", cbotimeSlot.SelectedItem.ToString(), OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Status", "Confirmed", OleDbType.VarChar),
            DatabaseHelper.CreateParam("@TotalAmount", servicePrice, OleDbType.Decimal),
            DatabaseHelper.CreateParam("@CreatedDate", DateTime.Now, OleDbType.Date)
        }

            Dim rowsAffected = DatabaseHelper.ExecuteNonQuery(sql, parameters)

            If rowsAffected > 0 Then
                ' Log activity
                LogBookingActivity(bookingRef, clientId)

                ' Show confirmation
                ShowBookingConfirmation(bookingRef, dtpDate.Value.Date,
                                      cbotimeSlot.SelectedItem.ToString(), serviceName, servicePrice)

                ' Clear form for next booking
                ClearForm()
            Else
                MessageBox.Show("Failed to book appointment. Please try again.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error booking appointment: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Reset button state
            btnBook.Enabled = True
            btnBook.Text = "BOOK NOW"
            lblStatus.Text = "Ready to book your appointment"
        End Try
    End Sub

    Private Function GetOrCreateClient() As Integer
        Try
            Dim phone = txtPNum.Text.Trim()
            Dim email = If(String.IsNullOrWhiteSpace(txtEmail.Text), DBNull.Value, txtEmail.Text.Trim())

            ' Check if client already exists by phone number
            Dim checkSql = "SELECT PersonID FROM Persons WHERE Cellphone = @Phone AND Role = 'Client'"
            Dim checkParams As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@Phone", phone, OleDbType.VarChar)
        }

            Dim existingClientId = DatabaseHelper.ExecuteScalar(Of Integer)(checkSql, checkParams, 0)

            If existingClientId > 0 Then
                Return existingClientId
            Else
                ' Create new client
                Return CreateNewClient()
            End If
        Catch ex As Exception
            MessageBox.Show($"Error with client record: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0
        End Try
    End Function

    Private Function CreateNewClient() As Integer
        Try
            Dim nameParts = SplitFullName(txtFName.Text.Trim())
            Dim phone = txtPNum.Text.Trim()
            Dim email = If(String.IsNullOrWhiteSpace(txtEmail.Text), DBNull.Value, txtEmail.Text.Trim())

            ' Generate username from phone number
            Dim username = "CLIENT_" & phone.Replace(" ", "").Substring(Math.Max(0, phone.Length - 6))

            ' Use a simple default password instead of hashing if SecurityHelper is not available
            Dim defaultPassword = "welcome123"

            Dim insertSql = "INSERT INTO Persons ([FName], [LName], [Cellphone], [Email], [Username], [Password], [Role], [Date_Created]) " &
                           "VALUES (@FName, @LName, @Cellphone, @Email, @Username, @Password, @Role, @DateCreated)"

            Dim insertParams As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@FName", nameParts.FirstName, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@LName", nameParts.LastName, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Cellphone", phone, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Email", email, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Username", username, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Password", defaultPassword, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Role", "Client", OleDbType.VarChar),
                DatabaseHelper.CreateParam("@DateCreated", DateTime.Now, OleDbType.Date)
            }

            DatabaseHelper.ExecuteNonQuery(insertSql, insertParams)

            ' Get the new client ID
            Return DatabaseHelper.ExecuteScalar(Of Integer)("SELECT MAX(PersonID) FROM Persons", Nothing, 0)
        Catch ex As Exception
            MessageBox.Show($"Error creating client: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0
        End Try
    End Function

    Private Function SplitFullName(fullName As String) As (FirstName As String, LastName As String)
        If String.IsNullOrWhiteSpace(fullName) Then Return ("", "")

        Dim parts = fullName.Trim().Split(" "c)
        If parts.Length >= 2 Then
            Return (parts(0), String.Join(" ", parts.Skip(1)))
        Else
            Return (fullName, "") ' Use full name as first name if no last name provided
        End If
    End Function

    Private Function GetServicePrice(serviceId As Integer) As Decimal
        Try
            Dim sql = "SELECT Price FROM Services WHERE ServiceID = @ServiceID"
            Dim parameters As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@ServiceID", serviceId, OleDbType.Integer)
        }

            Return DatabaseHelper.ExecuteScalar(Of Decimal)(sql, parameters, 0D)
        Catch
            Return 0D
        End Try
    End Function

    Private Function GenerateBookingReference() As String
        Dim timestamp = DateTime.Now.ToString("yyyyMMddHHmmss")
        Dim random = New Random().Next(1000, 9999)
        Return $"BOOK{timestamp}{random}"
    End Function

    Private Sub ShowBookingConfirmation(bookingRef As String, appointmentDate As Date, timeSlot As String, serviceName As String, servicePrice As Decimal)
        Dim message = $"🎉 BOOKING CONFIRMED! 🎉{vbCrLf}{vbCrLf}" &
                      $"📋 Reference: {bookingRef}{vbCrLf}" &
                      $"💅 Service: {serviceName}{vbCrLf}" &
                      $"💰 Price: R{servicePrice:N2}{vbCrLf}" &
                      $"📅 Date: {appointmentDate:dd MMMM yyyy}{vbCrLf}" &
                      $"⏰ Time: {timeSlot}{vbCrLf}{vbCrLf}" &
                      $"We look forward to seeing you at God's Grace!"

        MessageBox.Show(message, "Booking Confirmed",
                       MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ClearForm()
        ' Clear all input fields
        txtFName.Clear()
        txtPNum.Clear()
        txtEmail.Clear()

        ' Reset selections
        If cboService.Items.Count > 0 Then cboService.SelectedIndex = 0
        cbotimeSlot.SelectedIndex = -1

        ' Reset date to today
        dtpDate.Value = DateTime.Today

        ' Clear status labels
        If lblServiceDetails IsNot Nothing Then lblServiceDetails.Text = ""
        If lblTimeSlotStatus IsNot Nothing Then lblTimeSlotStatus.Text = ""

        ' Set focus to first field
        txtFName.Focus()

        ' Update status
        lblStatus.Text = "Ready for new booking"
    End Sub

    Private Sub LogBookingActivity(bookingRef As String, clientId As Integer)
        Try
            Dim activity = $"New booking created: {bookingRef} for client ID: {clientId}"

            Dim logSql = "INSERT INTO ActivityLog (Username, Activity, ActivityDate) VALUES (@Username, @Activity, @ActivityDate)"
            Dim logParams As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@Username", "ClientBooking", OleDbType.VarChar),
            DatabaseHelper.CreateParam("@Activity", activity, OleDbType.VarChar),
            DatabaseHelper.CreateParam("@ActivityDate", DateTime.Now, OleDbType.Date)
        }

            DatabaseHelper.ExecuteNonQuery(logSql, logParams)

        Catch
            ' Silent fail for logging
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
        Me.Hide()
        Form3.Show()
    End Sub

    ' Input validation and formatting
    Private Sub txtPNum_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPNum.KeyPress
        ' Allow only numbers, plus, dash, space, and control characters
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "+"c AndAlso e.KeyChar <> "-"c AndAlso e.KeyChar <> " "c AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtFullName_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtFName.KeyPress
        ' Allow only letters, spaces, and control characters
        If Not Char.IsLetter(e.KeyChar) AndAlso e.KeyChar <> " "c AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    ' Enter key navigation
    Private Sub Control_KeyDown(sender As Object, e As KeyEventArgs) Handles _
    txtFName.KeyDown, txtPNum.KeyDown, txtEmail.KeyDown, cboService.KeyDown, cbotimeSlot.KeyDown

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            SelectNextControl(sender, True, True, True, True)
        End If
    End Sub

End Class