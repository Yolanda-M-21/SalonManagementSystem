Imports System.Data.OleDb

Public Class frmClientDashboard
    Private PersonID As Integer
    Private clientID As Integer

    Public Sub New(loggedInClientID As Integer)
        InitializeComponent()
        PersonID = loggedInClientID
    End Sub

    Public Sub SetClientID(id As Integer)
        PersonID = id
    End Sub

    Private Sub InitializeDatabase()
        Try
            Dim dbPath As String = "C:\Users\user\OneDrive\Documents\GlamHub.mdb"
            DatabaseHelper.Init(dbPath)
        Catch ex As Exception
            MessageBox.Show($"Database initialization failed: {ex.Message}{Environment.NewLine}Please contact support.",
                          "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub

    ' Form Load
    Private Sub frmClientDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If PersonID > 0 Then
            InitializeDatabase()
            LoadServices()
            LoadEmployees()
            LoadTimeSlots()
            LoadPayments()
        Else
            MessageBox.Show("Client not authenticated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End If
    End Sub

    ' Load available services into DataGridView and ComboBox
    Private Sub LoadServices()
        Try
            Dim query As String = "SELECT ServiceID, ServiceName, Description, Price FROM Services"
            Dim dt As DataTable = DatabaseHelper.GetDataTable(query)

            If dgvServices IsNot Nothing Then
                dgvServices.DataSource = dt
            End If

            If cboService IsNot Nothing Then
                cboService.DataSource = dt.Copy()
                cboService.DisplayMember = "ServiceName"
                cboService.ValueMember = "ServiceID"
                cboService.SelectedIndex = -1
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading services: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Load employees into ComboBox
    Private Sub LoadEmployees()
        Try
            ' Fixed SQL query
            Dim query As String = "SELECT e.EmpId, p.FName + ' ' + p.LName AS EmployeeName " &
                                  "FROM Employee e, Persons p " &
                                  "WHERE e.PersonID = p.PersonID"
            Dim dt As DataTable = DatabaseHelper.GetDataTable(query)

            If cboEmployee IsNot Nothing Then
                cboEmployee.DataSource = dt
                cboEmployee.DisplayMember = "EmployeeName"
                cboEmployee.ValueMember = "EmpId"
                cboEmployee.SelectedIndex = -1
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading employees: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Load time slots
    Private Sub LoadTimeSlots()
        Try
            If cboTimeSlot IsNot Nothing Then
                cboTimeSlot.Items.Clear()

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

                cboTimeSlot.Items.AddRange(timeSlots.ToArray())
                cboTimeSlot.DropDownStyle = ComboBoxStyle.DropDownList
                cboTimeSlot.SelectedIndex = -1
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading time slots: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

    ' Load payment history for this client
    Private Sub LoadPayments()
        Try
            Dim query As String = "SELECT a.BookingReference, a.AppointID, s.ServiceName, p.TotalAmount, p.PayDate, a.Status, a.AppointDate, a.TimeSlot " &
                                  "FROM (Appointments a " &
                                  "INNER JOIN Services s ON a.ServiceID = s.ServiceID) " &
                                  "LEFT JOIN Payments p ON a.AppointID = p.AppointID " &
                                  "WHERE a.CustomerID = @ClientID " &
                                  "ORDER BY a.AppointDate DESC"

            Dim parameters As New List(Of OleDbParameter) From {
                New OleDbParameter("@ClientID", PersonID)
            }

            Dim dt As DataTable = DatabaseHelper.GetDataTable(query, parameters)
            dgvPayments.DataSource = dt

            ' Format columns if data exists
            If dt.Rows.Count > 0 Then
                dgvPayments.Columns("BookingReference").HeaderText = "Booking Ref"
                dgvPayments.Columns("AppointID").HeaderText = "Appointment ID"
                dgvPayments.Columns("ServiceName").HeaderText = "Service"
                dgvPayments.Columns("TotalAmount").HeaderText = "Amount"
                dgvPayments.Columns("PayDate").HeaderText = "Payment Date"
                dgvPayments.Columns("AppointDate").HeaderText = "Appointment Date"
                dgvPayments.Columns("TimeSlot").HeaderText = "Time Slot"
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading payment history: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Check time slot availability
    Private Function IsTimeSlotAvailable(selectedDate As Date, timeSlot As String, employeeID As Integer) As Boolean
        Try
            Dim query As String = "SELECT COUNT(*) FROM Appointments " &
                                 "WHERE AppointDate = @AppointmentDate " &
                                 "AND TimeSlot = @TimeSlot " &
                                 "AND EmpID = @EmployeeID " &
                                 "AND Status <> 'Cancelled'"

            Dim parameters As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@AppointmentDate", selectedDate, OleDbType.Date),
                DatabaseHelper.CreateParam("@TimeSlot", timeSlot, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@EmployeeID", employeeID, OleDbType.Integer)
            }

            Dim count = DatabaseHelper.ExecuteScalar(Of Integer)(query, parameters, 0)
            Return count = 0

        Catch ex As Exception
            ' If there's an error checking availability, assume it's available
            Return True
        End Try
    End Function

    ' Generate booking reference
    Private Function GenerateBookingReference() As String
        Dim timestamp = DateTime.Now.ToString("yyyyMMddHHmmss")
        Dim random = New Random().Next(1000, 9999)
        Return $"BOOK{timestamp}{random}"
    End Function

    ' Book an appointment
    Private Sub btnBookAppointment_Click(sender As Object, e As EventArgs) Handles btnBookAppointment.Click
        If cboService.SelectedIndex = -1 Or cboEmployee.SelectedIndex = -1 Or cboTimeSlot.SelectedIndex = -1 Then
            MessageBox.Show("Please select a service, employee, and time slot.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim serviceID As Integer = CInt(cboService.SelectedValue)
            Dim employeeID As Integer = CInt(cboEmployee.SelectedValue)
            Dim appDate As Date = dtpDate.Value.Date
            Dim timeSlot As String = cboTimeSlot.SelectedItem.ToString()
            Dim bookingRef As String = GenerateBookingReference()

            ' Validate future date
            If appDate < DateTime.Today Then
                MessageBox.Show("Appointment date must be in the future.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Check time slot availability
            If Not IsTimeSlotAvailable(appDate, timeSlot, employeeID) Then
                MessageBox.Show("The selected time slot is not available for this employee. Please choose another time or employee.",
                              "Time Slot Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Get service price
            Dim servicePrice As Decimal = GetServicePrice(serviceID)

            ' Insert appointment with booking reference and time slot
            Dim query As String = "INSERT INTO Appointments (BookingReference, CustomerID, EmpID, ServiceID, AppointDate, TimeSlot, Status, TotalAmount) " &
                                  "VALUES (@BookingRef, @ClientID, @EmployeeID, @ServiceID, @AppDate, @TimeSlot, 'Booked', @TotalAmount)"

            Dim parameters As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@BookingRef", bookingRef),
                DatabaseHelper.CreateParam("@ClientID", PersonID),
                DatabaseHelper.CreateParam("@EmployeeID", employeeID),
                DatabaseHelper.CreateParam("@ServiceID", serviceID),
                DatabaseHelper.CreateParam("@AppDate", appDate),
                DatabaseHelper.CreateParam("@TimeSlot", timeSlot),
                DatabaseHelper.CreateParam("@TotalAmount", servicePrice)
            }

            Dim rowsAffected As Integer = DatabaseHelper.ExecuteNonQuery(query, parameters)

            If rowsAffected > 0 Then
                MessageBox.Show($"Appointment booked successfully!{vbCrLf}Booking Reference: {bookingRef}",
                              "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadPayments() ' refresh payment history

                ' Clear selection
                cboService.SelectedIndex = -1
                cboEmployee.SelectedIndex = -1
                cboTimeSlot.SelectedIndex = -1
                dtpDate.Value = DateTime.Now
            Else
                MessageBox.Show("Error booking appointment.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error booking appointment: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Get service price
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

    ' Refresh all data
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadServices()
        LoadEmployees()
        LoadTimeSlots()
        LoadPayments()
    End Sub

    ' Check availability when time slot or date changes
    Private Sub cboTimeSlot_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTimeSlot.SelectedIndexChanged
        CheckAvailability()
    End Sub

    Private Sub dtpDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpDate.ValueChanged
        CheckAvailability()
    End Sub

    Private Sub cboEmployee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboEmployee.SelectedIndexChanged
        CheckAvailability()
    End Sub

    Private Sub CheckAvailability()
        If cboTimeSlot.SelectedIndex >= 0 AndAlso cboEmployee.SelectedIndex >= 0 AndAlso dtpDate.Value >= DateTime.Today Then
            Try
                Dim selectedDate As Date = dtpDate.Value.Date
                Dim timeSlot As String = cboTimeSlot.SelectedItem.ToString()
                Dim employeeID As Integer = CInt(cboEmployee.SelectedValue)

                If IsTimeSlotAvailable(selectedDate, timeSlot, employeeID) Then
                    lblTimeSlotStatus.Text = "✓ Time slot available"
                    lblTimeSlotStatus.ForeColor = Color.Green
                Else
                    lblTimeSlotStatus.Text = "✗ Time slot booked"
                    lblTimeSlotStatus.ForeColor = Color.Red
                End If
            Catch ex As Exception
                lblTimeSlotStatus.Text = "? Check availability"
                lblTimeSlotStatus.ForeColor = Color.Orange
            End Try
        Else
            lblTimeSlotStatus.Text = "Select date, time & employee"
            lblTimeSlotStatus.ForeColor = Color.Blue
        End If
    End Sub

    Private Sub btnManageAppointments_Click(sender As Object, e As EventArgs) Handles btnManageAppointments.Click
        Dim appointmentsForm As New frmViewAndManageAppointments(PersonID)
        appointmentsForm.Show()
    End Sub

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Dim result = MessageBox.Show("Are you sure you want to Log out?", "Confirm Exit",
                                   MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            frmLoginForm.Show()
            Me.Hide()
        End If
    End Sub
End Class