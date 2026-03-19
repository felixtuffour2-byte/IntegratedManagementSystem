Public Class Form1
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = "admin"
        Dim password As String = "level300"

        If txtUsername.Text = username And txtPassword.Text = password Then

            Dashboard.Show()
            Me.Hide()

        Else

            MessageBox.Show("Invalid Login Credentials")

        End If
    End Sub
End Class
