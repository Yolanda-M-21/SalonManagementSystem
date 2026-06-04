Imports System.Data.OleDb
Imports System.IO

Module DatabaseHelper
    Private _connectionString As String = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=|DataDirectory|\GlamHub.mdb"
    Private ReadOnly _defaultTimeout As Integer = 30

    Public Sub Init(Optional dbPath As String = "C:\Users\user\OneDrive\Documents\GlamHub.mdb")
        If String.IsNullOrWhiteSpace(dbPath) Then
            Throw New ArgumentException("Database path cannot be null or empty", NameOf(dbPath))
        End If

        If Not File.Exists(dbPath) Then
            Throw New FileNotFoundException("Database file not found", dbPath)
        End If

        _connectionString = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={dbPath};Persist Security Info=False;"

        ' Test connection
        If Not TestConnection() Then
            Throw New InvalidOperationException("Cannot establish database connection")
        End If
    End Sub

    Private Function CreateConnection() As OleDbConnection
        If String.IsNullOrEmpty(_connectionString) Then
            Throw New InvalidOperationException("DatabaseHelper.Init() must be called first")
        End If
        Return New OleDbConnection(_connectionString)
    End Function

    Public Function ExecuteNonQuery(query As String, Optional parameters As List(Of OleDbParameter) = Nothing) As Integer
        Using connection As OleDbConnection = CreateConnection()
            connection.Open()
            Using cmd As New OleDbCommand(query, connection)
                cmd.CommandTimeout = _defaultTimeout
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters.ToArray())
                End If
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Function GetDataTable(query As String, Optional parameters As List(Of OleDbParameter) = Nothing) As DataTable
        Dim dt As New DataTable()
        Using connection As OleDbConnection = CreateConnection()
            connection.Open()
            Using cmd As New OleDbCommand(query, connection)
                cmd.CommandTimeout = _defaultTimeout
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters.ToArray())
                End If
                Using da As New OleDbDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    Public Function ExecuteScalar(Of T)(query As String, Optional parameters As List(Of OleDbParameter) = Nothing,
                                       Optional defaultValue As T = Nothing) As T
        Using connection As OleDbConnection = CreateConnection()
            connection.Open()
            Using cmd As New OleDbCommand(query, connection)
                cmd.CommandTimeout = _defaultTimeout
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters.ToArray())
                End If
                Dim result = cmd.ExecuteScalar()
                If result Is Nothing OrElse Convert.IsDBNull(result) Then
                    Return defaultValue
                End If
                Return CType(result, T)
            End Using
        End Using
    End Function

    Public Function ExecuteTransaction(commands As List(Of Tuple(Of String, List(Of OleDbParameter))),
                                     Optional timeout As Integer = 60) As Boolean
        Using connection As OleDbConnection = CreateConnection()
            connection.Open()
            Using tx As OleDbTransaction = connection.BeginTransaction()
                Try
                    For Each cmdTuple In commands
                        Using cmd As New OleDbCommand(cmdTuple.Item1, connection, tx)
                            cmd.CommandTimeout = timeout
                            If cmdTuple.Item2 IsNot Nothing Then
                                cmd.Parameters.AddRange(cmdTuple.Item2.ToArray())
                            End If
                            cmd.ExecuteNonQuery()
                        End Using
                    Next
                    tx.Commit()
                    Return True
                Catch ex As Exception
                    tx.Rollback()
                    LogError("Transaction failed", ex)
                    Return False
                End Try
            End Using
        End Using
    End Function

    Public Function TestConnection() As Boolean
        Try
            Using connection As OleDbConnection = CreateConnection()
                connection.Open()
                Return True
            End Using
        Catch ex As Exception
            LogError("Connection test failed", ex)
            Return False
        End Try
    End Function

    ' Helper method for creating parameters
    Public Function CreateParam(name As String, value As Object, Optional dbType As OleDbType = OleDbType.Variant) As OleDbParameter
        Return New OleDbParameter(If(name.StartsWith("@"), name, "@" & name), value) With {.OleDbType = dbType}
    End Function

    Private Sub LogError(context As String, ex As Exception)
        Try
            Dim logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {context} - {ex}{Environment.NewLine}"
            File.AppendAllText("db_errors.log", logMessage)
        Catch
            ' Ignore logging errors
        End Try
    End Sub
End Module
