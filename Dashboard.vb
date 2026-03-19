Public Class Dashboard
    Private Sub btnHospital_Click(sender As Object, e As EventArgs) Handles btnHospital.Click
        HospitalBillingForm.Show()
        Me.Hide()
    End Sub

    Private Sub btnLoan_Click(sender As Object, e As EventArgs) Handles btnLoan.Click
        Student_Loan_Module.Show()
        Me.Hide()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Form1.Show()
        Me.Hide()
    End Sub
End Class