Imports System.Data.OleDb

Public Class frmOurServices

    Private Sub frmOurServices_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize database connection using your DatabaseHelper
        Try
            DatabaseHelper.Init()
            LoadServices()
        Catch ex As Exception
            MessageBox.Show($"Failed to initialize database: {ex.Message}", "Database Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadServices()
        Try
            Dim query As String = "SELECT ServiceID, ServiceName, Price, Duration FROM Services ORDER BY ServiceName"

            ' Use your DatabaseHelper to get the data
            Dim dt As DataTable = DatabaseHelper.GetDataTable(query)

            ' Bind to DataGridView
            dgvServices.DataSource = dt

            ' Configure DataGridView appearance
            With dgvServices
                .ReadOnly = True
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect
                .AllowUserToAddRows = False
                .AllowUserToDeleteRows = False
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                .AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray
            End With

            ' Set column headers and formatting
            If dgvServices.Columns.Count > 0 Then
                dgvServices.Columns("ServiceID").HeaderText = "ID"
                dgvServices.Columns("ServiceID").Width = 60

                dgvServices.Columns("ServiceName").HeaderText = "Service Name"
                dgvServices.Columns("ServiceName").Width = 200

                dgvServices.Columns("Price").HeaderText = "Price (R)"
                dgvServices.Columns("Price").DefaultCellStyle.Format = "N2"
                dgvServices.Columns("Price").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgvServices.Columns("Price").Width = 100

                dgvServices.Columns("Duration").HeaderText = "Duration (mins)"
                dgvServices.Columns("Duration").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgvServices.Columns("Duration").Width = 100
            End If

        Catch ex As Exception
            MessageBox.Show($"Failed to load services: {ex.Message}", "Loading Error",
                          MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Form3.Show()
        Me.Hide()
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        FilterServices(txtSearch.Text.Trim())
    End Sub

    Private Sub FilterServices(searchText As String)
        If dgvServices.DataSource IsNot Nothing Then
            Dim dt As DataTable = DirectCast(dgvServices.DataSource, DataTable)

            If String.IsNullOrWhiteSpace(searchText) Then
                dt.DefaultView.RowFilter = ""
            Else
                ' Search in ServiceName column
                dt.DefaultView.RowFilter = $"ServiceName LIKE '%{searchText.Replace("'", "''")}%'"
            End If
        End If
    End Sub
End Class