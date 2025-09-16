Public Class Form1
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            Dim username As String = TextBox1.Text.Trim()
            Dim password As String = TextBox2.Text.Trim()


            If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
                MessageBox.Show("Please enter both username and password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim users(,) As String = {
                {"Lansxz", "12345678"},
                {"admin", "admin1234"},
                {"user1", "password"}
            }

            Dim isValid As Boolean = False

            For i As Integer = 0 To users.GetLength(0) - 1
                If String.Equals(users(i, 0), username) AndAlso
                   String.Equals(users(i, 1), password) Then
                    isValid = True
                    Exit For
                End If
            Next

            If isValid Then
                lblResult.Text = "Login successful!"
            Else
                lblResult.Text = "Login Failed, Try Again!"
            End If

        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
