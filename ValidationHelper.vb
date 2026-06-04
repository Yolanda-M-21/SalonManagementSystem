Imports System.Text.RegularExpressions

Module ValidationHelper
    ' More permissive but still secure password requirements
    Public Function IsStrongPassword(password As String) As Boolean
        If String.IsNullOrWhiteSpace(password) OrElse password.Length < 8 Then
            Return False
        End If

        ' Check for at least 3 of the 4 character types
        Dim score As Integer = 0
        If Regex.IsMatch(password, "[A-Z]") Then score += 1
        If Regex.IsMatch(password, "[a-z]") Then score += 1
        If Regex.IsMatch(password, "\d") Then score += 1
        If Regex.IsMatch(password, "[^a-zA-Z0-9]") Then score += 1

        Return score >= 3 AndAlso password.Length >= 8
    End Function

    Public Function IsRequired(value As String, Optional minLength As Integer = 1) As Boolean
        Return Not String.IsNullOrWhiteSpace(value) AndAlso value.Trim().Length >= minLength
    End Function

    Public Function IsEmail(email As String) As Boolean
        If String.IsNullOrWhiteSpace(email) Then Return False

        Try
            ' More comprehensive email validation
            Dim pattern As String = "^(?!\.)(""([^""\r\\]|\\[""\r\\])*""|([-a-z0-9!#$%&'*+/=?^_`{|}~]|(?<!\.)\.)*)(?<!\.)@[a-z0-9][\w\.-]*[a-z0-9]\.[a-z][a-z\.]*[a-z]$"
            Return Regex.IsMatch(email.Trim(), pattern, RegexOptions.IgnoreCase)
        Catch
            Return False
        End Try
    End Function

    Public Function IsPhone(phone As String) As Boolean
        If String.IsNullOrWhiteSpace(phone) Then Return False

        ' Remove common formatting characters
        Dim cleanPhone = Regex.Replace(phone, "[\s\-\(\)\.]", "")

        ' Validate South African 10-digit format starting with 0
        Dim pattern As String = "^(0[1-9]\d{8})$"
        Return Regex.IsMatch(cleanPhone, pattern)
    End Function

    Public Function IsValidUsername(username As String) As Boolean
        If String.IsNullOrWhiteSpace(username) OrElse username.Length < 3 OrElse username.Length > 20 Then
            Return False
        End If

        ' Alphanumeric, underscores, hyphens
        Return Regex.IsMatch(username, "^[a-zA-Z0-9_-]{3,20}$")
    End Function

    Public Function GetPasswordStrengthFeedback(password As String) As String
        If String.IsNullOrEmpty(password) Then Return "Password cannot be empty"

        If password.Length < 8 Then Return "Password must be at least 8 characters long"

        Dim feedback As New List(Of String)
        If Not Regex.IsMatch(password, "[A-Z]") Then feedback.Add("uppercase letter")
        If Not Regex.IsMatch(password, "[a-z]") Then feedback.Add("lowercase letter")
        If Not Regex.IsMatch(password, "\d") Then feedback.Add("number")
        If Not Regex.IsMatch(password, "[^a-zA-Z0-9]") Then feedback.Add("special character")

        If feedback.Count = 0 Then Return "Strong password"

        Return "Add at least one: " & String.Join(", ", feedback)
    End Function
End Module