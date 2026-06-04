Imports System.Security.Cryptography
Imports System.Text

Module SecurityHelper
    Private ReadOnly SaltSize As Integer = 16 ' 128 bits
    Private ReadOnly HashSize As Integer = 32 ' 256 bits
    Private ReadOnly Iterations As Integer = 100000

    ' Secure password hashing with PBKDF2
    Public Function ComputeHashPassword(password As String) As String
        ' Generate cryptographically strong random salt
        Dim salt As Byte() = GenerateRandomSalt(SaltSize)

        ' Create hash using PBKDF2
        Using pbkdf2 As New Rfc2898DeriveBytes(password, salt, Iterations)
            Dim hash As Byte() = pbkdf2.GetBytes(HashSize)

            ' Combine salt and hash for storage
            Dim hashBytes As Byte() = New Byte(SaltSize + HashSize - 1) {}
            Buffer.BlockCopy(salt, 0, hashBytes, 0, SaltSize)
            Buffer.BlockCopy(hash, 0, hashBytes, SaltSize, HashSize)

            Return Convert.ToBase64String(hashBytes)
        End Using
    End Function

    Public Function VerifyPassword(enteredPassword As String, storedHash As String) As Boolean
        Try
            Dim hashBytes As Byte() = Convert.FromBase64String(storedHash)

            ' Extract salt from stored hash
            Dim salt As Byte() = New Byte(SaltSize - 1) {}
            Buffer.BlockCopy(hashBytes, 0, salt, 0, SaltSize)

            ' Compute hash of entered password with same salt
            Using pbkdf2 As New Rfc2898DeriveBytes(enteredPassword, salt, Iterations)
                Dim enteredHash As Byte() = pbkdf2.GetBytes(HashSize)

                ' Compare the rest of the hash (after salt)
                For i As Integer = 0 To HashSize - 1
                    If enteredHash(i) <> hashBytes(SaltSize + i) Then
                        Return False
                    End If
                Next

                Return True
            End Using

        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Function GenerateRandomSalt(size As Integer) As Byte()
        Dim salt As Byte() = New Byte(size - 1) {}
        Using rng As New RNGCryptoServiceProvider()
            rng.GetBytes(salt)
        End Using
        Return salt
    End Function
End Module