Imports System.Threading

Module SessionManager
    Private ReadOnly _sessionLock As New ReaderWriterLockSlim()
    Private _currentSession As UserSession = Nothing
    Private _sessionCreated As DateTime? = Nothing
    Private ReadOnly SessionTimeout As TimeSpan = TimeSpan.FromHours(2)

    Public ReadOnly Property CurrentSession As UserSession
        Get
            _sessionLock.EnterReadLock()
            Try
                CheckSessionExpiration()
                Return _currentSession
            Finally
                _sessionLock.ExitReadLock()
            End Try
        End Get
    End Property

    Public Sub CreateSession(personId As Integer, username As String, role As String,
                           Optional displayName As String = "", Optional email As String = "")
        _sessionLock.EnterWriteLock()
        Try
            _currentSession = New UserSession With {
                .PersonId = personId,
                .Username = username,
                .Role = role,
                .DisplayName = displayName,
                .Email = email,
                .SessionId = Guid.NewGuid().ToString()
            }
            _sessionCreated = DateTime.Now
        Finally
            _sessionLock.ExitWriteLock()
        End Try
    End Sub

    Public Sub ClearSession()
        _sessionLock.EnterWriteLock()
        Try
            _currentSession = Nothing
            _sessionCreated = Nothing
        Finally
            _sessionLock.ExitWriteLock()
        End Try
    End Sub

    Public Function IsLoggedIn() As Boolean
        _sessionLock.EnterReadLock()
        Try
            CheckSessionExpiration()
            Return _currentSession IsNot Nothing
        Finally
            _sessionLock.ExitReadLock()
        End Try
    End Function

    Public Function IsInRole(roleName As String) As Boolean
        _sessionLock.EnterReadLock()
        Try
            CheckSessionExpiration()
            Return _currentSession IsNot Nothing AndAlso
                   String.Equals(_currentSession.Role, roleName, StringComparison.OrdinalIgnoreCase)
        Finally
            _sessionLock.ExitReadLock()
        End Try
    End Function

    Public Function GetRemainingSessionTime() As TimeSpan?
        _sessionLock.EnterReadLock()
        Try
            If _sessionCreated Is Nothing Then Return Nothing
            Dim elapsed = DateTime.Now - _sessionCreated.Value
            Return If(elapsed < SessionTimeout, SessionTimeout - elapsed, TimeSpan.Zero)
        Finally
            _sessionLock.ExitReadLock()
        End Try
    End Function

    Private Sub CheckSessionExpiration()
        If _sessionCreated IsNot Nothing AndAlso
           (DateTime.Now - _sessionCreated.Value) > SessionTimeout Then
            ClearSession()
        End If
    End Sub
End Module

Public Class UserSession
    Public Property PersonId As Integer
    Public Property Username As String
    Public Property Role As String
    Public Property DisplayName As String
    Public Property Email As String
    Public Property SessionId As String

End Class