Imports System.Data.OleDb

Public Class frmAppointmentBookings
    Private adminID As Integer

    ' Pass logged-in admin ID when opening the form
    Public Sub New(loggedInAdminID As Integer)
        InitializeComponent()
        adminID = loggedInAdminID
    End Sub

    Private Sub frmAppointmentBookings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Initialize database connection
            DatabaseHelper.Init("C:\Users\user\OneDrive\Documents\GlamHub.mdb")

            If Not DatabaseHelper.TestConnection() Then
                MessageBox.Show("Cannot connect to database. Please check the database file.",
                              "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            ' Check if user is logged in and is admin
            If Not SessionManager.IsLoggedIn() OrElse Not SessionManager.IsInRole("Admin") Then
                MessageBox.Show("Admin access required to manage appointments.", "Access Denied",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.Close()
                Return
            End If

            LoadClients()
            LoadServices()
            LoadEmployees()
            LoadStatuses() ' Load status options
            LoadAppointments()
            ConfigureDataGridView()

            ' Set default dates
            dtpDate.Value = DateTime.Today
            dtpTime.Value = DateTime.Today.AddHours(9) ' Default to 9 AM

            lblSt.Text = "Ready to manage appointments"

        Catch ex As Exception
            MessageBox.Show($"Initialization failed: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ConfigureDataGridView()
        dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAppointments.MultiSelect = False
        dgvAppointments.ReadOnly = True
        dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAppointments.AllowUserToAddRows = False
        dgvAppointments.AllowUserToDeleteRows = False
    End Sub

    ' Load appointment statuses into combo
    Private Sub LoadStatuses()
        Try
            ' Clear existing items
            cboStatus.Items.Clear()

            ' Add predefined status options
            cboStatus.Items.Add("Pending")
            cboStatus.Items.Add("Confirmed")
            cboStatus.Items.Add("Completed")
            cboStatus.Items.Add("Cancelled")
            cboStatus.Items.Add("No-Show")

            ' Set default selection
            cboStatus.SelectedIndex = 1 ' Confirmed

            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList

        Catch ex As Exception
            MessageBox.Show($"Error loading status options: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Load clients into combo
    Private Sub LoadClients()
        Try
            Dim sql As String = "SELECT PersonID, FName + ' ' + LName AS FullName, Cellphone " &
                           "FROM Persons WHERE Role='Client' ORDER BY FName, LName"

            Dim dt = DatabaseHelper.GetDataTable(sql)

            ' Clear existing items first
            cboCustomer.DataSource = Nothing
            cboCustomer.Items.Clear()

            cboCustomer.DataSource = dt
            cboCustomer.DisplayMember = "FullName"
            cboCustomer.ValueMember = "PersonID"
            cboCustomer.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show($"Error loading clients: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Load services into combo
    Private Sub LoadServices()
        Try
            Dim sql As String = "SELECT ServiceID, ServiceName, Price, Duration FROM Services WHERE Active = True ORDER BY ServiceName"

            Dim dt = DatabaseHelper.GetDataTable(sql)

            ' Clear existing items first
            cboService.DataSource = Nothing
            cboService.Items.Clear()

            cboService.DataSource = dt
            cboService.DisplayMember = "ServiceName"
            cboService.ValueMember = "ServiceID"
            cboService.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show($"Error loading services: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Load employees into combo
    Private Sub LoadEmployees()
        Try
            Dim sql As String = "SELECT p.PersonID, p.FName + ' ' + p.LName AS EmployeeName " &
                           "FROM Persons p " &
                           "INNER JOIN Employee e ON p.PersonID = e.PersonID " &
                           "WHERE p.Role IN ('Employee', 'Admin') " &
                           "ORDER BY p.FName, p.LName"

            Dim dt = DatabaseHelper.GetDataTable(sql)

            ' Clear existing items first
            cboEmployee.DataSource = Nothing
            cboEmployee.Items.Clear()

            cboEmployee.DataSource = dt
            cboEmployee.DisplayMember = "EmployeeName"
            cboEmployee.ValueMember = "PersonID"
            cboEmployee.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show($"Error loading employees: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Load all appointments - SIMPLIFIED AND CORRECTED
    Private Sub LoadAppointments()
        Try
            ' First, let's try the simplest possible query to verify basic connectivity
            Dim sql As String = "SELECT " &
                           "AppointID AS AppointmentID, " &
                           "BookingReference, " &
                           "CustomerID AS ClientID, " &
                           "ServiceID, " &
                           "EmpId AS EmployeeID, " &
                           "AppointDate AS AppointmentDate, " &
                           "Timeslot AS TimeSlot, " &
                           "Status, " &
                           "TotalAmount, " &
                           "DepositPaid " &
                           "FROM Appointments " &
                           "ORDER BY AppointDate DESC, Timeslot DESC"

            Dim dt = DatabaseHelper.GetDataTable(sql)
            dgvAppointments.DataSource = dt

            ' Format the DataGridView
            FormatAppointmentsGrid()

            lblSt.Text = $"Loaded {dt.Rows.Count} appointment(s)"

        Catch ex As Exception
            MessageBox.Show($"Error loading appointments: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatAppointmentsGrid()
        If dgvAppointments.Columns.Count > 0 Then
            ' Format date columns
            If dgvAppointments.Columns.Contains("AppointmentDate") Then
                dgvAppointments.Columns("AppointmentDate").DefaultCellStyle.Format = "dd MMM yyyy"
            End If

            ' Format amount column
            If dgvAppointments.Columns.Contains("TotalAmount") Then
                dgvAppointments.Columns("TotalAmount").DefaultCellStyle.Format = "R #,##0.00"
            End If

            ' Color code by status
            For Each row As DataGridViewRow In dgvAppointments.Rows
                If row.Cells("Status").Value IsNot Nothing Then
                    Dim status = row.Cells("Status").Value.ToString().ToLower()
                    Select Case status
                        Case "confirmed"
                            row.DefaultCellStyle.BackColor = Color.LightGreen
                        Case "completed"
                            row.DefaultCellStyle.BackColor = Color.LightBlue
                        Case "cancelled"
                            row.DefaultCellStyle.BackColor = Color.LightCoral
                        Case "pending"
                            row.DefaultCellStyle.BackColor = Color.LightYellow
                        Case "no-show"
                            row.DefaultCellStyle.BackColor = Color.LightGray
                    End Select
                End If
            Next

            ' Hide ID column
            If dgvAppointments.Columns.Contains("AppointmentID") Then
                dgvAppointments.Columns("AppointmentID").Visible = False
            End If
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If Not ValidateInputs() Then Exit Sub

        Try
            ' Safely get ComboBox values
            Dim clientID As Integer = GetSelectedComboValue(cboCustomer)
            Dim serviceID As Integer = GetSelectedComboValue(cboService)
            Dim employeeID As Integer = GetSelectedComboValue(cboEmployee)
            Dim selectedStatus As String = cboStatus.SelectedItem?.ToString()

            If clientID = 0 Or serviceID = 0 Or employeeID = 0 Then
                MessageBox.Show("Please select valid client, service and employee.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If String.IsNullOrEmpty(selectedStatus) Then
                MessageBox.Show("Please select an appointment status.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cboStatus.Focus()
                Return
            End If

            Dim appDate As Date = dtpDate.Value.Date
            Dim timeSlot As String = dtpTime.Value.ToString("hh:mm tt")
            Dim depositPaid As Boolean = chkDepositPaid.Checked

            ' Get service price
            Dim servicePrice = GetServicePrice(serviceID)

            ' Generate booking reference
            Dim bookingRef = GenerateBookingReference()

            ' Check if time slot is available (only for confirmed and pending appointments)
            If selectedStatus = "Confirmed" OrElse selectedStatus = "Pending" Then
                If Not IsTimeSlotAvailable(employeeID, appDate, timeSlot) Then
                    MessageBox.Show("The selected time slot is not available for this employee. Please choose another time.",
                              "Time Slot Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If

            ' Insert appointment
            Dim sql As String = "INSERT INTO Appointments ([AdminID], [CustomerID], [EmpId], [ServiceID], " &
                   "[AppointDate], [Timeslot], [Status], [TotalAmount], [DepositPaid], [BookingReference]) " &
                   "VALUES (@AdminID, @CustomerID, @EmpId, @ServiceID, @AppointDate, " &
                   "@Timeslot, @Status, @TotalAmount, @DepositPaid, @BookingRef)"

            Dim parameters As New List(Of OleDbParameter) From {
    DatabaseHelper.CreateParam("@AdminID", adminID, OleDbType.Integer),
    DatabaseHelper.CreateParam("@CustomerID", clientID, OleDbType.Integer),
    DatabaseHelper.CreateParam("@EmpId", employeeID, OleDbType.Integer),
    DatabaseHelper.CreateParam("@ServiceID", serviceID, OleDbType.Integer),
    DatabaseHelper.CreateParam("@AppointDate", appDate, OleDbType.Date),
    DatabaseHelper.CreateParam("@Timeslot", timeSlot, OleDbType.VarChar),
    DatabaseHelper.CreateParam("@Status", selectedStatus, OleDbType.VarChar),
    DatabaseHelper.CreateParam("@TotalAmount", servicePrice, OleDbType.Decimal),
    DatabaseHelper.CreateParam("@DepositPaid", depositPaid, OleDbType.Boolean),
    DatabaseHelper.CreateParam("@BookingRef", bookingRef, OleDbType.VarChar)
}

            Dim rowsAffected = DatabaseHelper.ExecuteNonQuery(sql, parameters)

            If rowsAffected > 0 Then
                LogAppointmentActivity(bookingRef, $"Admin created appointment - Status: {selectedStatus}")
                MessageBox.Show($"Appointment booked successfully with status: {selectedStatus}!", "Success",
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadAppointments()
                ClearForm()
            Else
                MessageBox.Show("Failed to book appointment. Please try again.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error booking appointment: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If dgvAppointments.CurrentRow Is Nothing Then
            MessageBox.Show("Please select an appointment to update.", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not ValidateInputs() Then Exit Sub

        Try
            Dim appointmentID As Integer = GetSafeInteger(dgvAppointments.CurrentRow.Cells("AppointmentID").Value)
            Dim currentStatus = GetSafeString(dgvAppointments.CurrentRow.Cells("Status").Value)
            Dim newStatus = cboStatus.SelectedItem?.ToString()

            If String.IsNullOrEmpty(newStatus) Then
                MessageBox.Show("Please select an appointment status.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cboStatus.Focus()
                Return
            End If

            ' Use the helper method to get ComboBox values safely
            Dim clientID As Integer = GetSelectedComboValue(cboCustomer)
            Dim serviceID As Integer = GetSelectedComboValue(cboService)
            Dim employeeID As Integer = GetSelectedComboValue(cboEmployee)

            Dim appDate As Date = dtpDate.Value.Date
            Dim timeSlot As String = dtpTime.Value.ToString("hh:mm tt")
            Dim depositPaid As Boolean = chkDepositPaid.Checked
            Dim bookingRef = GetSafeString(dgvAppointments.CurrentRow.Cells("BookingReference").Value)

            ' Check if new time slot is available (excluding current appointment, only for confirmed and pending status)
            If (newStatus = "Confirmed" OrElse newStatus = "Pending") Then
                If Not IsTimeSlotAvailable(employeeID, appDate, timeSlot, appointmentID) Then
                    MessageBox.Show("The selected time slot is not available for this employee. Please choose another time.",
                              "Time Slot Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If

            ' Update appointment
            Dim sql As String = "UPDATE Appointments SET " &
                   "CustomerID = @CustomerID, EmpId = @EmpId, ServiceID = @ServiceID, " &
                   "AppointDate = @AppointDate, Timeslot = @Timeslot, " &
                   "Status = @Status, DepositPaid = @DepositPaid " &
                   "WHERE AppointID = @AppointID"

            Dim parameters As New List(Of OleDbParameter) From {
    DatabaseHelper.CreateParam("@CustomerID", clientID, OleDbType.Integer),
    DatabaseHelper.CreateParam("@EmpId", employeeID, OleDbType.Integer),
    DatabaseHelper.CreateParam("@ServiceID", serviceID, OleDbType.Integer),
    DatabaseHelper.CreateParam("@AppointDate", appDate, OleDbType.Date),
    DatabaseHelper.CreateParam("@Timeslot", timeSlot, OleDbType.VarChar),
    DatabaseHelper.CreateParam("@Status", newStatus, OleDbType.VarChar),
    DatabaseHelper.CreateParam("@DepositPaid", depositPaid, OleDbType.Boolean),
    DatabaseHelper.CreateParam("@AppointID", appointmentID, OleDbType.Integer)
}

            Dim rowsAffected = DatabaseHelper.ExecuteNonQuery(sql, parameters)

            If rowsAffected > 0 Then
                LogAppointmentActivity(bookingRef, $"Admin updated appointment - Status changed from {currentStatus} to {newStatus}")
                MessageBox.Show($"Appointment updated successfully! Status: {newStatus}", "Success",
                          MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadAppointments()
                ClearForm()
            Else
                MessageBox.Show("Failed to update appointment. Please try again.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error updating appointment: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvAppointments.CurrentRow Is Nothing Then
            MessageBox.Show("Please select an appointment to delete.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim appointmentID As Integer = GetSafeInteger(dgvAppointments.CurrentRow.Cells("AppointmentID").Value)
        Dim bookingRef = GetSafeString(dgvAppointments.CurrentRow.Cells("BookingReference").Value)
        Dim appDateValue = dgvAppointments.CurrentRow.Cells("AppointmentDate").Value
        Dim timeSlot = GetSafeString(dgvAppointments.CurrentRow.Cells("TimeSlot").Value)
        Dim status = GetSafeString(dgvAppointments.CurrentRow.Cells("Status").Value)

        Dim message = $"Are you sure you want to delete this appointment?" & vbCrLf & vbCrLf &
                     $"Date: {GetSafeDate(appDateValue):dd MMM yyyy}" & vbCrLf &
                     $"Time: {timeSlot}" & vbCrLf &
                     $"Status: {status}" & vbCrLf &
                     $"Reference: {bookingRef}"

        If MessageBox.Show(message, "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            Try
                Dim sql As String = "DELETE FROM Appointments WHERE AppointID = @AppointID"
                Dim parameters As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@AppointID", appointmentID, OleDbType.Integer)
}

                Dim rowsAffected = DatabaseHelper.ExecuteNonQuery(sql, parameters)

                If rowsAffected > 0 Then
                    LogAppointmentActivity(bookingRef, "Admin deleted appointment")
                    MessageBox.Show("Appointment deleted successfully.", "Deleted",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LoadAppointments()
                    ClearForm()
                Else
                    MessageBox.Show("Failed to delete appointment. Please try again.", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            Catch ex As Exception
                MessageBox.Show($"Error deleting appointment: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    Private Sub ClearForm()
        cboCustomer.SelectedIndex = -1
        cboService.SelectedIndex = -1
        cboEmployee.SelectedIndex = -1
        cboStatus.SelectedIndex = 1 ' Default to "Confirmed"
        dtpDate.Value = DateTime.Today
        dtpTime.Value = DateTime.Today.AddHours(9)
        chkDepositPaid.Checked = False
        dgvAppointments.ClearSelection()
        lblSt.Text = "Form cleared - ready for new appointment"
    End Sub

    Private Function ValidateInputs() As Boolean
        If cboCustomer.SelectedIndex = -1 Then
            MessageBox.Show("Please select a client.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboCustomer.Focus()
            Return False
        End If

        If cboService.SelectedIndex = -1 Then
            MessageBox.Show("Please select a service.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboService.Focus()
            Return False
        End If

        If cboEmployee.SelectedIndex = -1 Then
            MessageBox.Show("Please select an employee.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboEmployee.Focus()
            Return False
        End If

        If cboStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please select an appointment status.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboStatus.Focus()
            Return False
        End If

        If dtpDate.Value.Date < Date.Today Then
            MessageBox.Show("Appointment date cannot be in the past.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpDate.Focus()
            Return False
        End If

        Return True
    End Function

    Private Function GetServicePrice(serviceID As Integer) As Decimal
        Dim sql = "SELECT Price FROM Services WHERE ServiceID = @ServiceID"
        Dim parameters As New List(Of OleDbParameter) From {
            DatabaseHelper.CreateParam("@ServiceID", serviceID, OleDbType.Integer)
        }
        Return DatabaseHelper.ExecuteScalar(Of Decimal)(sql, parameters, 0D)
    End Function

    Private Function GenerateBookingReference() As String
        Dim timestamp = DateTime.Now.ToString("yyyyMMddHHmmss")
        Dim random = New Random().Next(1000, 9999)
        Return $"ADM{timestamp}{random}"
    End Function

    Private Function IsTimeSlotAvailable(employeeID As Integer, dateVal As Date, timeSlot As String, Optional excludeAppointmentID As Integer = 0) As Boolean
        Dim sql = "SELECT COUNT(*) FROM Appointments " &
             "WHERE EmpId = @EmpId AND AppointDate = @AppointDate " &
             "AND Timeslot = @Timeslot AND Status IN ('Confirmed', 'Pending')"

        Dim parameters As New List(Of OleDbParameter) From {
        DatabaseHelper.CreateParam("@EmpId", employeeID, OleDbType.Integer),
        DatabaseHelper.CreateParam("@AppointDate", dateVal, OleDbType.Date),
        DatabaseHelper.CreateParam("@Timeslot", timeSlot, OleDbType.VarChar)
    }

        If excludeAppointmentID > 0 Then
            sql &= " AND AppointID <> @AppointID"
            parameters.Add(DatabaseHelper.CreateParam("@AppointID", excludeAppointmentID, OleDbType.Integer))
        End If

        Dim count = DatabaseHelper.ExecuteScalar(Of Integer)(sql, parameters, 0)
        Return count = 0
    End Function

    Private Sub LogAppointmentActivity(bookingRef As String, action As String)
        Try
            Dim currentUser = SessionManager.CurrentSession.Username
            Dim activity = $"{action} - Booking Ref: {bookingRef}"

            Dim logSql = "INSERT INTO ActivityLog (Username, Activity, ActivityDate) VALUES (@Username, @Activity, @ActivityDate)"
            Dim logParams As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@Username", currentUser, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Activity", activity, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@ActivityDate", DateTime.Now, OleDbType.Date)
            }

            DatabaseHelper.ExecuteNonQuery(logSql, logParams)

        Catch
            ' Silent fail for logging
        End Try
    End Sub

    Private Sub dgvAppointments_SelectionChanged(sender As Object, e As EventArgs) Handles dgvAppointments.SelectionChanged
        If dgvAppointments.CurrentRow IsNot Nothing AndAlso dgvAppointments.CurrentRow.Index >= 0 Then
            LoadSelectedAppointment()
        End If
    End Sub

    Private Sub LoadSelectedAppointment()
        Try
            Dim row = dgvAppointments.CurrentRow

            ' Load basic details - use safe conversion methods
            SafeSetComboValue(cboCustomer, GetSafeInteger(row.Cells("ClientID").Value))
            SafeSetComboValue(cboService, GetSafeInteger(row.Cells("ServiceID").Value))
            SafeSetComboValue(cboEmployee, GetSafeInteger(row.Cells("EmployeeID").Value))

            ' Load status
            Dim status = GetSafeString(row.Cells("Status").Value)
            If Not String.IsNullOrEmpty(status) Then
                ' Find and select the status in the combo box
                For i As Integer = 0 To cboStatus.Items.Count - 1
                    If cboStatus.Items(i).ToString().Equals(status, StringComparison.OrdinalIgnoreCase) Then
                        cboStatus.SelectedIndex = i
                        Exit For
                    End If
                Next
            End If

            ' Load date and time
            dtpDate.Value = GetSafeDate(row.Cells("AppointmentDate").Value)

            ' Parse time slot and set time picker
            Dim timeSlot = GetSafeString(row.Cells("TimeSlot").Value)
            If Not String.IsNullOrEmpty(timeSlot) Then
                Try
                    Dim timeValue = DateTime.ParseExact(timeSlot, "hh:mm tt", Nothing)
                    dtpTime.Value = dtpDate.Value.Date.Add(timeValue.TimeOfDay)
                Catch
                    ' If parsing fails, use default time
                    dtpTime.Value = dtpDate.Value.Date.AddHours(9)
                End Try
            End If

            ' Load deposit status
            chkDepositPaid.Checked = GetSafeBoolean(row.Cells("DepositPaid").Value)

            lblSt.Text = $"Editing appointment: {GetSafeString(row.Cells("BookingReference").Value)} - Status: {status}"

        Catch ex As Exception
            MessageBox.Show($"Error loading appointment details: {ex.Message}", "Error",
                      MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SafeSetComboValue(combo As ComboBox, value As Integer)
        If value > 0 Then
            For i As Integer = 0 To combo.Items.Count - 1
                combo.SelectedIndex = i
                If GetSelectedComboValue(combo) = value Then
                    Exit Sub
                End If
            Next
        End If
        combo.SelectedIndex = -1
    End Sub

    ' SAFE HELPER METHODS
    Private Function GetSafeString(value As Object) As String
        If value Is Nothing OrElse Convert.IsDBNull(value) Then
            Return String.Empty
        End If

        ' Handle DataGridViewCell by getting its Value property
        If TypeOf value Is DataGridViewCell Then
            Dim cell As DataGridViewCell = CType(value, DataGridViewCell)
            Return If(cell.Value Is Nothing OrElse Convert.IsDBNull(cell.Value), String.Empty, cell.Value.ToString())
        End If

        Return value.ToString()
    End Function

    Private Function GetSafeInteger(value As Object) As Integer
        If value Is Nothing OrElse Convert.IsDBNull(value) Then
            Return 0
        End If

        ' Handle DataGridViewCell by getting its Value property
        If TypeOf value Is DataGridViewCell Then
            Dim cell As DataGridViewCell = CType(value, DataGridViewCell)
            If cell.Value Is Nothing OrElse Convert.IsDBNull(cell.Value) Then
                Return 0
            End If
            Dim cellValue = cell.Value
            Dim result As Integer
            If Integer.TryParse(cellValue.ToString(), result) Then
                Return result
            Else
                Return 0
            End If
        End If

        ' Direct value conversion
        Dim result2 As Integer
        If Integer.TryParse(value.ToString(), result2) Then
            Return result2
        Else
            Return 0
        End If
    End Function

    Private Function GetSafeDate(value As Object) As Date
        If value Is Nothing OrElse Convert.IsDBNull(value) Then
            Return DateTime.Today
        End If

        ' Handle DataGridViewCell by getting its Value property
        If TypeOf value Is DataGridViewCell Then
            Dim cell As DataGridViewCell = CType(value, DataGridViewCell)
            If cell.Value Is Nothing OrElse Convert.IsDBNull(cell.Value) Then
                Return DateTime.Today
            End If
            Dim cellValue = cell.Value
            Dim result As Date
            If Date.TryParse(cellValue.ToString(), result) Then
                Return result
            Else
                Return DateTime.Today
            End If
        End If

        ' Direct value conversion
        Dim result2 As Date
        If Date.TryParse(value.ToString(), result2) Then
            Return result2
        Else
            Return DateTime.Today
        End If
    End Function

    Private Function GetSafeBoolean(value As Object) As Boolean
        If value Is Nothing OrElse Convert.IsDBNull(value) Then
            Return False
        End If

        ' Handle DataGridViewCell by getting its Value property
        If TypeOf value Is DataGridViewCell Then
            Dim cell As DataGridViewCell = CType(value, DataGridViewCell)
            If cell.Value Is Nothing OrElse Convert.IsDBNull(cell.Value) Then
                Return False
            End If
            Dim cellValue = cell.Value
            Dim result As Boolean
            If Boolean.TryParse(cellValue.ToString(), result) Then
                Return result
            Else
                ' Also try to convert from integer (1/0) or string ("True"/"False")
                If cellValue.ToString() = "1" OrElse cellValue.ToString().ToLower() = "true" Then
                    Return True
                Else
                    Return False
                End If
            End If
        End If

        ' Direct value conversion
        Dim result2 As Boolean
        If Boolean.TryParse(value.ToString(), result2) Then
            Return result2
        Else
            ' Also try to convert from integer (1/0) or string ("True"/"False")
            If value.ToString() = "1" OrElse value.ToString().ToLower() = "true" Then
                Return True
            Else
                Return False
            End If
        End If
    End Function

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadAppointments()
        ClearForm()
        MessageBox.Show("Appointments list refreshed.", "Refresh",
                      MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' Service selection change - show price
    Private Sub cboService_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboService.SelectedIndexChanged
        If cboService.SelectedItem IsNot Nothing Then
            Dim serviceId = GetSelectedComboValue(cboService)
            If serviceId > 0 Then
                Dim price = GetServicePrice(serviceId)
                lblServicePrice.Text = FormatAmount(price)
            Else
                lblServicePrice.Text = "R 0.00"
            End If
        Else
            lblServicePrice.Text = "R 0.00"
        End If
    End Sub

    Private Function GetSelectedComboValue(combo As ComboBox) As Integer
        If combo.SelectedItem Is Nothing OrElse combo.SelectedValue Is Nothing Then
            Return 0
        End If

        ' If it's already an integer, return it
        If TypeOf combo.SelectedValue Is Integer Then
            Return CInt(combo.SelectedValue)
        End If

        ' If it's a DataRowView, get the value from the row
        If TypeOf combo.SelectedValue Is DataRowView Then
            Dim drv As DataRowView = CType(combo.SelectedValue, DataRowView)
            If combo.ValueMember IsNot Nothing AndAlso drv.Row.Table.Columns.Contains(combo.ValueMember) Then
                Dim value = drv.Row(combo.ValueMember)
                If value IsNot Nothing AndAlso Not Convert.IsDBNull(value) Then
                    Return Convert.ToInt32(value)
                End If
            End If
        End If

        ' Try direct conversion as fallback
        Try
            Return Convert.ToInt32(combo.SelectedValue)
        Catch
            Return 0
        End Try
    End Function

    Private Function FormatAmount(amount As Decimal) As String
        Return String.Format("R {0:#,##0.00}", amount)
    End Function

    ' Status change event - update availability checking logic
    Private Sub cboStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStatus.SelectedIndexChanged
        Dim selectedStatus = cboStatus.SelectedItem?.ToString()

        If selectedStatus = "Cancelled" OrElse selectedStatus = "Completed" OrElse selectedStatus = "No-Show" Then
            lblSt.Text = $"Status: {selectedStatus} - Time slot availability check skipped"
        Else
            lblSt.Text = $"Status: {selectedStatus} - Time slot will be checked for availability"
        End If
    End Sub
End Class