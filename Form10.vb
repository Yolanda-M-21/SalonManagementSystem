Imports System.Data.OleDb

Public Class frmInventoryManagement

    Private connectionString As String = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=|DataDirectory|\GlamHub.mdb;"


    Private Sub frmInventoryManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpDateUpdated.Value = DateTime.Now
        LoadInventory()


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

    Private Sub LoadInventory(Optional nameSearch As String = "", Optional categoryFilter As String = "All")
        Using conn As New OleDbConnection(connectionString)
            conn.Open()
            Dim sql As String = "SELECT ProductID, ProductName, Category, Quantity, UnitPrice, Supplier, DateAdded FROM Inventory WHERE 1=1"
            If nameSearch <> "" Then sql &= " AND ProductName LIKE @nameSearch"
            If categoryFilter <> "" And categoryFilter.ToLower() <> "all" Then sql &= " AND Category=@category"

            Using cmd As New OleDbCommand(sql, conn)
                If nameSearch <> "" Then cmd.Parameters.AddWithValue("@nameSearch", "%" & nameSearch & "%")
                If categoryFilter <> "" And categoryFilter.ToLower() <> "all" Then cmd.Parameters.AddWithValue("@category", categoryFilter)
                Dim da As New OleDbDataAdapter(cmd)
                Dim dt As DataTable = DatabaseHelper.GetDataTable(sql)
                da.Fill(dt)
                dgvInventory.DataSource = dt
            End Using
        End Using

    End Sub



    'Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
    '   txtItemName.Clear()
    '    numQuantity.Value = 0
    '    txtUnitPrice.Clear()
    '    txtSupplier.Clear()
    '    dtpDateAdded.Value = DateTime.Now
    '    dgvInventory.ClearSelection()
    ' End Sub
End Class