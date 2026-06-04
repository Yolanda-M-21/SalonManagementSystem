Imports System.Data.OleDb

Public Class frmViewAndManageAppointments
    Private clientID As Integer
    Public Sub New(loggedInClientID As Integer)
        InitializeComponent()
        Me.clientID = loggedInClientID
    End Sub

    Private Sub frmViewAndManageAppointments_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If clientID <= 0 Then
            MessageBox.Show("Invalid client ID. Please log in again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
            Return
        End If

        InitializeDatabase()
        LoadAppointments() ' REMOVED parameter since we're using class-level clientID
        ConfigureButtons()
    End Sub

    Private Sub InitializeDatabase()
        Try
            Dim dbPath As String = "C:\Users\user\OneDrive\Documents\GlamHub.mdb"
            DatabaseHelper.Init(dbPath)
        Catch ex As Exception
            MessageBox.Show($"Database initialization failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadAppointments()
        Try

            Dim sql As String = "SELECT a.AppointID, a.BookingReference, " &
                               "a.AppointDate, a.TimeSlot, s.ServiceName, " &
                               "s.Price, a.Status, a.DepositPaid, a.TotalAmount " &
                               "FROM Appointments a " &
                               "INNER JOIN Services s ON a.ServiceID = s.ServiceID " &
                               "WHERE a.CustomerID = @ClientID " &  ' REMOVED status filter to show all appointments
                               "ORDER BY a.AppointDate DESC"

            Dim parameters As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@ClientID", clientID, OleDbType.Integer)
            }

            Dim dt = DatabaseHelper.GetDataTable(sql, parameters)
            dgvAppointments.DataSource = dt

            ' DEBUGGING HERE: to check what we got from database
            Console.WriteLine($"Found {dt.Rows.Count} appointments for client {clientID}")

            If dt.Rows.Count = 0 Then
                cboAppointment.DataSource = Nothing
                cboAppointment.Items.Clear()
                cboAppointment.Items.Add("No appointments found")
                cboAppointment.SelectedIndex = 0
                MessageBox.Show("No appointments found for your account.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            If dt.Rows.Count > 0 Then
                dgvAppointments.Columns("BookingReference").HeaderText = "Booking Ref"
                dgvAppointments.Columns("AppointID").HeaderText = "Appointment ID"
                dgvAppointments.Columns("ServiceName").HeaderText = "Service"
                dgvAppointments.Columns("TotalAmount").HeaderText = "Amount"
                ' dgvAppointments.Columns("PayDate").HeaderText = "Payment Date"
                dgvAppointments.Columns("AppointDate").HeaderText = "Appointment Date"
                dgvAppointments.Columns("TimeSlot").HeaderText = "Time Slot"
            End If

            Dim displayDt As New DataTable()
            displayDt.Columns.Add("AppointID", GetType(Integer))
            displayDt.Columns.Add("DisplayText", GetType(String))
            displayDt.Columns.Add("OriginalData", GetType(DataRow))

            For Each row As DataRow In dt.Rows
                Dim appointDate = SafeToDate(row("AppointDate"))
                Dim timeSlot = SafeToString(row("TimeSlot"))
                Dim serviceName = SafeToString(row("ServiceName"))
                Dim price = SafeToDecimal(row("Price"))
                Dim status = SafeToString(row("Status"))
                Dim bookingRef = SafeToString(row("BookingReference"))

                ' Create display text
                Dim displayText = $"{appointDate:yyyy-MM-dd} {timeSlot} - {serviceName} (R{price:F2}) - {status}"

                ' Add to display table
                Dim newRow As DataRow = displayDt.NewRow()
                newRow("AppointID") = row("AppointID")
                newRow("DisplayText") = displayText
                newRow("OriginalData") = row
                displayDt.Rows.Add(newRow)
            Next

            ' Bind to combobox
            cboAppointment.DataSource = displayDt
            cboAppointment.DisplayMember = "DisplayText"
            cboAppointment.ValueMember = "AppointID"
            cboAppointment.DropDownStyle = ComboBoxStyle.DropDownList

            ' Show success message
            MessageBox.Show($"Loaded {dt.Rows.Count} appointments", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show($"Error loading appointments: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Debug information
            Console.WriteLine($"LoadAppointments Error - ClientID: {clientID}, Message: {ex.Message}")
        End Try
    End Sub

    Private Sub cboAppointment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboAppointment.SelectedIndexChanged
        Try
            If cboAppointment.SelectedIndex >= 0 AndAlso cboAppointment.SelectedValue IsNot Nothing Then
                Dim selectedAppointID As Integer = CInt(cboAppointment.SelectedValue)
                MessageBox.Show($"Selected appointment ID: {selectedAppointID}", "Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' You can add more logic here to display appointment details
            End If
        Catch ex As Exception
            ' Ignore errors during selection change
            Console.WriteLine($"Appointment selection error: {ex.Message}")
        End Try
    End Sub

    Private Sub ConfigureButtons()
        ' CORRECTED: Added null checks for all buttons
        If btnEdit IsNot Nothing Then btnEdit.Enabled = True
        If btnCancel IsNot Nothing Then btnCancel.Enabled = True
        If btnComplete IsNot Nothing Then btnComplete.Enabled = True
    End Sub

    ' ... REST OF YOUR METHODS (SafeToString, SafeToDecimal, etc.) remain the same ...

    Private Function SafeToString(value As Object) As String
        Return If(value Is Nothing OrElse Convert.IsDBNull(value), String.Empty, value.ToString())
    End Function

    Private Function SafeToDecimal(value As Object) As Decimal
        If value Is Nothing OrElse Convert.IsDBNull(value) Then Return 0D
        Dim result As Decimal
        Return If(Decimal.TryParse(value.ToString(), result), result, 0D)
    End Function

    Private Function SafeToBoolean(value As Object) As Boolean
        If value Is Nothing OrElse Convert.IsDBNull(value) Then Return False
        Return Convert.ToBoolean(value)
    End Function

    Private Function SafeToDate(value As Object) As DateTime
        If value Is Nothing OrElse Convert.IsDBNull(value) Then Return DateTime.MinValue
        Dim result As DateTime
        Return If(DateTime.TryParse(value.ToString(), result), result, DateTime.MinValue)
    End Function

    ' ... REST OF YOUR BUTTON HANDLERS (btnEdit_Click, btnCancel_Click, etc.) ...

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If cboAppointment.SelectedIndex < 0 OrElse cboAppointment.SelectedValue Is Nothing Then
            MessageBox.Show("Please select an appointment to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim appointID As Integer = CInt(cboAppointment.SelectedValue)
            MessageBox.Show($"Edit functionality for appointment {appointID} would go here.", "Edit Appointment", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LogAppointmentActivity(appointID, "Edited", "Appointment edit was requested")

        Catch ex As Exception
            MessageBox.Show("Error editing appointment: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If cboAppointment.SelectedIndex < 0 OrElse cboAppointment.SelectedValue Is Nothing Then
            MessageBox.Show("Please select an appointment to cancel.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim result = MessageBox.Show("Are you sure you want to cancel this appointment? This action cannot be undone.",
                                   "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            Try
                Dim appointID As Integer = CInt(cboAppointment.SelectedValue)

                ' Update appointment status to Cancelled
                Dim query As String = "UPDATE Appointments SET Status = 'Cancelled' WHERE AppointID = @AppointID"
                Dim parameters As New List(Of OleDbParameter) From {
                    DatabaseHelper.CreateParam("@AppointID", appointID, OleDbType.Integer)
                }

                Dim rowsAffected As Integer = DatabaseHelper.ExecuteNonQuery(query, parameters)

                If rowsAffected > 0 Then
                    MessageBox.Show("Appointment cancelled successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LoadAppointments() ' Refresh the list
                    LogAppointmentActivity(appointID, "Cancelled", "Appointment was cancelled by client")
                Else
                    MessageBox.Show("Failed to cancel appointment.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            Catch ex As Exception
                MessageBox.Show("Error cancelling appointment: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadAppointments()
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub

    Private Sub LogAppointmentActivity(appointID As Integer, action As String, description As String)
        Try
            Dim logQuery As String = "INSERT INTO AppointmentLog (AppointID, Action, ActionDate, Description, UserID) " &
                                   "VALUES (@AppointID, @Action, @ActionDate, @Description, @UserID)"

            Dim logParams As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@AppointID", appointID, OleDbType.Integer),
                DatabaseHelper.CreateParam("@Action", action, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@ActionDate", DateTime.Now, OleDbType.Date),
                DatabaseHelper.CreateParam("@Description", description, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@UserID", clientID, OleDbType.Integer)
            }

            DatabaseHelper.ExecuteNonQuery(logQuery, logParams)
        Catch ex As Exception
            ' Silent fail for logging - table might not exist
            Console.WriteLine("Logging error: " & ex.Message)
        End Try
    End Sub
End Class