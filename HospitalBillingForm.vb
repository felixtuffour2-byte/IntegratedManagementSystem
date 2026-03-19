Public Class HospitalBillingForm
    Private Sub HospitalBillingForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbWard.Items.Add("General Ward")
        cmbWard.Items.Add("Semi-Private")
        cmbWard.Items.Add("Private")
    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim wardRate As Integer
        Dim days As Integer
        Dim treatmentCost As Integer = 0

        days = Val(txtDays.Text)

        If cmbWard.Text = "General Ward" Then
            wardRate = 200
        ElseIf cmbWard.Text = "Semi-Private" Then
            wardRate = 350
        ElseIf cmbWard.Text = "Private" Then
            wardRate = 500
        End If

        If chkLab.Checked Then
            treatmentCost = treatmentCost + 150
        End If

        If chkXray.Checked Then
            treatmentCost = treatmentCost + 100
        End If

        If chkSurgery.Checked Then
            treatmentCost = treatmentCost + 1000
        End If

        Dim wardCharges As Double
        wardCharges = wardRate * days

        Dim subtotal As Double
        subtotal = wardCharges + treatmentCost

        Dim vat As Double
        vat = subtotal * 0.12

        Dim finalBill As Double
        finalBill = subtotal + vat

        lblFinalBill.Text = "Final Bill: " & finalBill

        If finalBill > 5000 Then
            MessageBox.Show("Premium Billing Category")
        End If
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Dashboard.Show()
        Me.Hide()
    End Sub
End Class