Imports System.Data.OleDb

Public Class frmPaymentProcessing
    Private adminID As Integer
    Private clientID As Integer

    ' Pass logged-in admin ID when opening the form
    Public Sub New(loggedInAdminID As Integer)
        InitializeComponent()
        adminID = loggedInAdminID
    End Sub

    Private Sub frmPaymentProcessing_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Initialize database connection - FIXED PATH
            Dim databasePath = "C:\Users\user\OneDrive\Documents\GlamHub.mdb"

            ' Check if file exists first
            If Not System.IO.File.Exists(databasePath) Then
                MessageBox.Show($"Database file not found: {databasePath}", "File Not Found",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            DatabaseHelper.Init(databasePath)

            If Not DatabaseHelper.TestConnection() Then
                MessageBox.Show("Cannot connect to database. Please check the database file and connection.",
                              "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            ' Check if user is logged in and has appropriate permissions
            If Not SessionManager.IsLoggedIn() OrElse Not SessionManager.IsInRole("Admin") Then
                MessageBox.Show("Admin access required to process payments.", "Access Denied",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.Close()
                Return
            End If

            ' Setup form
            InitializeForm()
            LoadClients()
            LoadPaymentMethods()
            LoadPayments()
            ConfigureDataGridView()

            lblStatus.Text = "Form loaded successfully"

        Catch ex As Exception
            MessageBox.Show($"Initialization failed: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub

    Private Sub InitializeForm()
        ' Set default date to today
        dtpPayDate.Value = DateTime.Now

        ' Set form title with admin info
        If SessionManager.CurrentSession IsNot Nothing Then
            Me.Text = $"Payment Processing - {SessionManager.CurrentSession.DisplayName}"
        End If

        lblStatus.Text = "Ready to process payments"
    End Sub

    Private Sub ConfigureDataGridView()
        dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPayments.MultiSelect = False
        dgvPayments.ReadOnly = True
        dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPayments.AllowUserToAddRows = False
        dgvPayments.AllowUserToDeleteRows = False
    End Sub

    Private Sub LoadPaymentMethods()
        cboPayMethod.Items.Clear()
        cboPayMethod.Items.AddRange(New String() {"Cash", "Credit Card", "Debit Card", "EFT", "Mobile Payment"})
        cboPayMethod.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    ' Load clients
    Private Sub LoadClients()
        Try
            Dim sql As String = "SELECT PersonID, FName + ' ' + LName AS FullName, Cellphone " &
                               "FROM Persons WHERE Role='Client' ORDER BY FName, LName"

            Dim dt = DatabaseHelper.GetDataTable(sql)
            cboClient.DataSource = dt
            cboClient.DisplayMember = "FullName"
            cboClient.ValueMember = "PersonID"
            cboClient.DropDownStyle = ComboBoxStyle.DropDownList

        Catch ex As Exception
            MessageBox.Show($"Error loading clients: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cboClient_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboClient.SelectedIndexChanged
        If cboClient.SelectedIndex = -1 Then
            ClearAppointmentInfo()
            Return
        End If

        Try
            Dim clientID As Integer = Convert.ToInt32(cboClient.SelectedValue)
            LoadAppointments(clientID)
        Catch ex As Exception
            ' Ignore errors during selection change
        End Try
    End Sub

    Private Sub LoadAppointments(clientID As Integer)
        Try
            ' SIMPLIFIED SQL QUERY - Remove complex string concatenation
            Dim sql As String = "SELECT a.AppointID, a.BookingReference, " &
                               "a.AppointDate, a.TimeSlot, s.ServiceName, " &
                               "s.Price, a.Status, a.DepositPaid, a.TotalAmount " &
                               "FROM Appointments a " &
                               "INNER JOIN Services s ON a.ServiceID = s.ServiceID " &
                               "WHERE a.CustomerID = @ClientID AND a.Status IN ('Confirmed', 'Completed') " &
                               "ORDER BY a.AppointDate DESC"

            Dim parameters As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@ClientID", clientID, OleDbType.Integer)
            }

            Dim dt = DatabaseHelper.GetDataTable(sql, parameters)

            If dt.Rows.Count = 0 Then
                cboAppointment.DataSource = Nothing
                cboAppointment.Items.Clear()
                cboAppointment.Items.Add("No appointments found")
                cboAppointment.SelectedIndex = 0
                ClearAppointmentInfo()
                Exit Sub
            End If

            ' Create formatted display text
            For Each row As DataRow In dt.Rows
                Dim appointDate = SafeToDate(row("AppointDate"))
                Dim timeSlot = SafeToString(row("TimeSlot"))
                Dim serviceName = SafeToString(row("ServiceName"))
                Dim price = SafeToDecimal(row("Price"))
                Dim displayText = $"{appointDate:yyyy-MM-dd} - {timeSlot} - {serviceName} (R {price:F2})"
                row("BookingReference") = displayText
            Next

            cboAppointment.DataSource = dt
            cboAppointment.DisplayMember = "BookingReference"
            cboAppointment.ValueMember = "AppointID"
            cboAppointment.DropDownStyle = ComboBoxStyle.DropDownList

            ' Clear amount when loading new appointments
            txtTotalAmt.Clear()

        Catch ex As Exception
            MessageBox.Show($"Error loading appointments: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Debug information
            Console.WriteLine($"LoadAppointments Error - ClientID: {clientID}, Message: {ex.Message}")
        End Try
    End Sub

    Private Sub cboAppointment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboAppointment.SelectedIndexChanged
        If cboAppointment.SelectedIndex = -1 OrElse cboAppointment.Items.Count = 0 Then
            ClearAppointmentInfo()
            Return
        End If

        Try
            ' Get the selected appointment's data table
            Dim dt As DataTable = TryCast(cboAppointment.DataSource, DataTable)
            If dt IsNot Nothing AndAlso cboAppointment.SelectedIndex >= 0 Then
                Dim selectedRow = dt.Rows(cboAppointment.SelectedIndex)

                ' Display service price and set as default amount
                Dim servicePrice = SafeToDecimal(selectedRow("Price"))
                txtTotalAmt.Text = servicePrice.ToString("F2")

                ' Show appointment status
                Dim status = SafeToString(selectedRow("Status"))
                Dim depositPaid = SafeToBoolean(selectedRow("DepositPaid"))

                lblAppointmentStatus.Text = $"Status: {status} | Deposit Paid: {If(depositPaid, "Yes", "No")}"

                ' Update status label
                lblStatus.Text = "Ready to process payment"
            End If

        Catch ex As Exception
            ' Ignore errors during selection change
            Console.WriteLine($"Appointment selection error: {ex.Message}")
        End Try
    End Sub

    ' Load payments with search and filter options
    Private Sub LoadPayments(Optional searchTerm As String = "")
        Try
            Dim sql As String = "SELECT p.PaymentID, p.BookingReference, " &
                   "c.FName + ' ' + c.LName AS ClientName, " &
                   "s.ServiceName, p.TotalAmount, p.PayMethod, " &
                   "p.PayDate, p.Status, p.AdminID " &
                   "FROM (Payments p " &
                   "LEFT JOIN Persons c ON p.CustomerID = c.PersonID) " &
                   "LEFT JOIN (Appointments a " &
                   "LEFT JOIN Services s ON a.ServiceID = s.ServiceID) ON p.AppointID = a.AppointID " &
                   "WHERE 1=1"

            Dim parameters As New List(Of OleDbParameter)

            If Not String.IsNullOrWhiteSpace(searchTerm) Then
                sql &= " AND (c.FName LIKE @Search OR c.LName LIKE @Search OR p.BookingReference LIKE @Search)"
                parameters.Add(DatabaseHelper.CreateParam("@Search", "%" & searchTerm & "%", OleDbType.VarChar))
            End If

            ' Filter by date range if specified
            If chkFilterDate.Checked Then
                sql &= " AND p.PayDate BETWEEN @StartDate AND @EndDate"
                parameters.Add(DatabaseHelper.CreateParam("@StartDate", dtpStartDate.Value.Date, OleDbType.Date))
                parameters.Add(DatabaseHelper.CreateParam("@EndDate", dtpEndDate.Value.Date, OleDbType.Date))
            End If

            sql &= " ORDER BY p.PayDate DESC, p.PaymentID DESC"

            Dim dt = DatabaseHelper.GetDataTable(sql, parameters)
            dgvPayments.DataSource = dt

            ' Format the DataGridView
            FormatPaymentsGrid()

            ' Update summary
            UpdatePaymentSummary(dt)

        Catch ex As Exception
            MessageBox.Show($"Error loading payments: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatPaymentsGrid()
        If dgvPayments.Columns.Count > 0 Then
            ' Format amount column
            If dgvPayments.Columns.Contains("TotalAmount") Then
                dgvPayments.Columns("TotalAmount").DefaultCellStyle.Format = "R #,##0.00"
            End If

            ' Format date column
            If dgvPayments.Columns.Contains("PayDate") Then
                dgvPayments.Columns("PayDate").DefaultCellStyle.Format = "dd MMM yyyy"
            End If

            ' Color code by status
            For Each row As DataGridViewRow In dgvPayments.Rows
                If row.Cells("Status").Value IsNot Nothing Then
                    Dim status = row.Cells("Status").Value.ToString().ToLower()
                    Select Case status
                        Case "completed"
                            row.DefaultCellStyle.BackColor = Color.LightGreen
                        Case "pending"
                            row.DefaultCellStyle.BackColor = Color.LightYellow
                        Case "failed", "cancelled"
                            row.DefaultCellStyle.BackColor = Color.LightCoral
                        Case "refunded"
                            row.DefaultCellStyle.BackColor = Color.LightBlue
                    End Select
                End If
            Next

            ' Hide ID column
            If dgvPayments.Columns.Contains("PaymentID") Then
                dgvPayments.Columns("PaymentID").Visible = False
            End If
        End If
    End Sub

    Private Sub UpdatePaymentSummary(dt As DataTable)
        Dim totalAmount As Decimal = 0
        Dim paymentCount As Integer = dt.Rows.Count

        For Each row As DataRow In dt.Rows
            totalAmount += SafeToDecimal(row("TotalAmount"))
        Next

        lblSummary.Text = $"Total: {paymentCount} payments | Amount: {FormatAmount(totalAmount)}"
    End Sub

    ' FIXED btnAdd_Click method
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If Not ValidateInputs() Then Exit Sub

        Try
            Dim clientID As Integer = Convert.ToInt32(cboClient.SelectedValue)

            ' FIXED: Get appointment ID correctly
            Dim appointmentID As Integer
            If cboAppointment.SelectedValue IsNot Nothing Then
                appointmentID = Convert.ToInt32(cboAppointment.SelectedValue)
            Else
                MessageBox.Show("Please select a valid appointment.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Dim amount As Decimal = Decimal.Parse(txtTotalAmt.Text.Trim())
            Dim method As String = cboPayMethod.SelectedItem.ToString()
            Dim paymentDate As Date = dtpPayDate.Value.Date

            ' Get booking reference from appointment
            Dim bookingRef = GetAppointmentBookingReference(appointmentID)
            If String.IsNullOrEmpty(bookingRef) Then
                MessageBox.Show("Could not retrieve booking reference.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Insert payment
            Dim sql As String = "INSERT INTO Payments (BookingReference, CustomerID, AppointID, " &
                               "TotalAmount, PayMethod, PayDate, Status, AdminID, CreatedDate) " &
                               "VALUES (@BookingRef, @ClientID, @AppointmentID, @Amount, @Method, " &
                               "@PaymentDate, @Status, @AdminID, @CreatedDate)"

            Dim parameters As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@BookingRef", bookingRef, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@ClientID", clientID, OleDbType.Integer),
                DatabaseHelper.CreateParam("@AppointmentID", appointmentID, OleDbType.Integer),
                DatabaseHelper.CreateParam("@Amount", amount, OleDbType.Decimal),
                DatabaseHelper.CreateParam("@Method", method, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@PaymentDate", paymentDate, OleDbType.Date),
                DatabaseHelper.CreateParam("@Status", "Completed", OleDbType.VarChar),
                DatabaseHelper.CreateParam("@AdminID", adminID, OleDbType.Integer), ' Use adminID from form
                DatabaseHelper.CreateParam("@CreatedDate", DateTime.Now, OleDbType.Date)
            }

            ' Update appointment status and mark deposit as paid
            Dim updateAppointmentSql = "UPDATE Appointments SET Status = 'Completed', DepositPaid = True WHERE AppointID = @AppointmentID"

            ' Execute as transaction
            Dim commands As New List(Of Tuple(Of String, List(Of OleDbParameter))) From {
                Tuple.Create(sql, parameters),
                Tuple.Create(updateAppointmentSql, New List(Of OleDbParameter) From {
                    DatabaseHelper.CreateParam("@AppointmentID", appointmentID, OleDbType.Integer)
                })
            }

            If DatabaseHelper.ExecuteTransaction(commands) Then
                LogPaymentActivity(bookingRef, $"Payment processed - {FormatAmount(amount)} via {method}")
                MessageBox.Show("Payment processed successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadPayments()
                ClearForm()
            Else
                MessageBox.Show("Failed to process payment. Please try again.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error processing payment: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If dgvPayments.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a payment to update.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not ValidateInputs() Then Exit Sub

        Try
            Dim paymentID As Integer = Convert.ToInt32(dgvPayments.CurrentRow.Cells("PaymentID").Value)
            Dim amount As Decimal = Decimal.Parse(txtTotalAmt.Text.Trim())
            Dim method As String = cboPayMethod.SelectedItem.ToString()
            Dim paymentDate As Date = dtpPayDate.Value.Date
            Dim bookingRef = dgvPayments.CurrentRow.Cells("BookingReference").Value.ToString()

            Dim sql As String = "UPDATE Payments SET " &
                               "TotalAmount = @Amount, PayMethod = @Method, " &
                               "PayDate = @PaymentDate, " &
                               "LastUpdated = @LastUpdated " &
                               "WHERE PaymentID = @PaymentID"

            Dim parameters As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@Amount", amount, OleDbType.Decimal),
                DatabaseHelper.CreateParam("@Method", method, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@PaymentDate", paymentDate, OleDbType.Date),
                DatabaseHelper.CreateParam("@LastUpdated", DateTime.Now, OleDbType.Date),
                DatabaseHelper.CreateParam("@PaymentID", paymentID, OleDbType.Integer)
            }

            Dim rowsAffected = DatabaseHelper.ExecuteNonQuery(sql, parameters)

            If rowsAffected > 0 Then
                LogPaymentActivity(bookingRef, $"Payment updated - New amount: {FormatAmount(amount)}")
                MessageBox.Show("Payment updated successfully!", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadPayments()
                ClearForm()
            Else
                MessageBox.Show("Failed to update payment. Please try again.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error updating payment: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvPayments.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a payment to delete.", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim paymentID As Integer = Convert.ToInt32(dgvPayments.CurrentRow.Cells("PaymentID").Value)
        Dim bookingRef = dgvPayments.CurrentRow.Cells("BookingReference").Value.ToString()
        Dim clientName = dgvPayments.CurrentRow.Cells("ClientName").Value.ToString()
        Dim amount = SafeToDecimal(dgvPayments.CurrentRow.Cells("TotalAmount").Value)

        Dim message = $"Are you sure you want to delete this payment?" & vbCrLf & vbCrLf &
                     $"Client: {clientName}" & vbCrLf &
                     $"Amount: {FormatAmount(amount)}" & vbCrLf &
                     $"Reference: {bookingRef}" & vbCrLf & vbCrLf &
                     "This action cannot be undone."

        If MessageBox.Show(message, "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            Try
                Dim sql As String = "DELETE FROM Payments WHERE PaymentID = @PaymentID"
                Dim parameters As New List(Of OleDbParameter) From {
                    DatabaseHelper.CreateParam("@PaymentID", paymentID, OleDbType.Integer)
                }

                Dim rowsAffected = DatabaseHelper.ExecuteNonQuery(sql, parameters)

                If rowsAffected > 0 Then
                    LogPaymentActivity(bookingRef, "Payment deleted")
                    MessageBox.Show("Payment deleted successfully.", "Deleted",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LoadPayments()
                    ClearForm()
                Else
                    MessageBox.Show("Failed to delete payment. Please try again.", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            Catch ex As Exception
                MessageBox.Show($"Error deleting payment: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    Private Sub ClearForm()
        cboClient.SelectedIndex = -1
        cboAppointment.DataSource = Nothing
        txtTotalAmt.Clear()
        cboPayMethod.SelectedIndex = -1
        dtpPayDate.Value = DateTime.Now
        dgvPayments.ClearSelection()
        ClearAppointmentInfo()
        lblStatus.Text = "Form cleared - ready for new payment"
    End Sub

    Private Sub ClearAppointmentInfo()
        lblAppointmentStatus.Text = "Select an appointment to view details"
        txtTotalAmt.Clear()
    End Sub

    Private Function ValidateInputs() As Boolean
        If cboClient.SelectedIndex = -1 Then
            MessageBox.Show("Please select a client.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboClient.Focus()
            Return False
        End If

        If cboAppointment.SelectedIndex = -1 Then
            MessageBox.Show("Please select an appointment.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboAppointment.Focus()
            Return False
        End If

        ' Amount validation
        Dim amount As Decimal
        If Not Decimal.TryParse(txtTotalAmt.Text.Trim(), amount) OrElse amount <= 0 Then
            MessageBox.Show("Please enter a valid amount greater than 0.",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTotalAmt.Focus()
            Return False
        End If

        If amount > 100000 Then
            MessageBox.Show("Amount cannot exceed R 100,000.00",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTotalAmt.Focus()
            Return False
        End If

        If cboPayMethod.SelectedIndex = -1 Then
            MessageBox.Show("Please select a payment method.", "Validation Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboPayMethod.Focus()
            Return False
        End If

        ' Date validation
        If dtpPayDate.Value > DateTime.Now.AddDays(1) Then
            MessageBox.Show("Payment date cannot be in the future.",
                          "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpPayDate.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub dgvPayments_SelectionChanged(sender As Object, e As EventArgs) Handles dgvPayments.SelectionChanged
        If dgvPayments.CurrentRow IsNot Nothing AndAlso dgvPayments.CurrentRow.Index >= 0 Then
            LoadSelectedPayment()
        End If
    End Sub

    Private Sub LoadSelectedPayment()
        Try
            Dim row = dgvPayments.CurrentRow

            ' Note: We can't directly load client and appointment due to data structure
            ' but we can load other payment details
            txtTotalAmt.Text = SafeToDecimal(row.Cells("TotalAmount").Value).ToString("F2")
            cboPayMethod.SelectedItem = SafeToString(row.Cells("PayMethod").Value)

            If IsDate(row.Cells("PayDate").Value) Then
                dtpPayDate.Value = Convert.ToDateTime(row.Cells("PayDate").Value)
            End If

            lblStatus.Text = $"Editing payment: {row.Cells("BookingReference").Value}"

        Catch ex As Exception
            MessageBox.Show($"Error loading payment details: {ex.Message}", "Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Helper methods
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

    Private Function IsDate(value As Object) As Boolean
        Return value IsNot Nothing AndAlso Not Convert.IsDBNull(value) AndAlso TypeOf value Is DateTime
    End Function

    Private Function FormatAmount(amount As Decimal) As String
        Return String.Format("R {0:#,##0.00}", amount)
    End Function

    Private Function GetAppointmentBookingReference(appointmentID As Integer) As String
        Try
            Dim sql = "SELECT BookingReference FROM Appointments WHERE AppointID = @AppointmentID"
            Dim parameters As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@AppointmentID", appointmentID, OleDbType.Integer)
            }
            Return DatabaseHelper.ExecuteScalar(Of String)(sql, parameters, "")
        Catch ex As Exception
            Return ""
        End Try
    End Function

    Private Sub LogPaymentActivity(bookingRef As String, action As String)
        Try
            Dim currentUser = SessionManager.CurrentSession.Username
            Dim activity = $"{action} - Booking Ref: {bookingRef}"

            Dim logSql = "INSERT INTO ActivityLog (Username, Activity, ActivityDate) VALUES (@Username, @Activity, @ActivityDate)"
            Dim logParams As New List(Of OleDbParameter) From {
                DatabaseHelper.CreateParam("@Username", currentUser, OleDbType.VarChar),
                DatabaseHelper.CreateParam("@Activity", $"Payment Processing: {activity}", OleDbType.VarChar),
                DatabaseHelper.CreateParam("@ActivityDate", DateTime.Now, OleDbType.Date)
            }

            DatabaseHelper.ExecuteNonQuery(logSql, logParams)

        Catch
            ' Silent fail for logging
        End Try
    End Sub

    ' Search and filter functionality
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadPayments(txtSearch.Text.Trim())
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSearch.PerformClick()
        End If
    End Sub

    Private Sub chkFilterDate_CheckedChanged(sender As Object, e As EventArgs) Handles chkFilterDate.CheckedChanged
        dtpStartDate.Enabled = chkFilterDate.Checked
        dtpEndDate.Enabled = chkFilterDate.Checked
        If chkFilterDate.Checked Then
            LoadPayments(txtSearch.Text.Trim())
        End If
    End Sub

    Private Sub dtpStartDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpStartDate.ValueChanged, dtpEndDate.ValueChanged
        If chkFilterDate.Checked Then
            LoadPayments(txtSearch.Text.Trim())
        End If
    End Sub

    ' Input validation for amount field
    Private Sub txtTotalAmt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTotalAmt.KeyPress
        ' Allow numbers, decimal point, and control characters
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "." AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If

        ' Allow only one decimal point
        If e.KeyChar = "." AndAlso txtTotalAmt.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtTotalAmt_Leave(sender As Object, e As EventArgs) Handles txtTotalAmt.Leave
        If Not String.IsNullOrWhiteSpace(txtTotalAmt.Text) Then
            Dim amount As Decimal
            If Decimal.TryParse(txtTotalAmt.Text, amount) Then
                txtTotalAmt.Text = amount.ToString("F2")
            End If
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadPayments()
        ClearForm()
        MessageBox.Show("Payments list refreshed.", "Refresh",
                      MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' Generate receipt (placeholder for future implementation)
    Private Sub btnGenerateReceipt_Click(sender As Object, e As EventArgs) Handles btnGenerateReceipt.Click
        If dgvPayments.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a payment to generate receipt.", "Selection Required",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim bookingRef = dgvPayments.CurrentRow.Cells("BookingReference").Value.ToString()
        MessageBox.Show($"Receipt generation for {bookingRef} would be implemented here.",
                      "Generate Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class