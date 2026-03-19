Public Class Student_Loan_Module
    Private Sub btnCheckEligibility_Click(sender As Object, e As EventArgs) Handles btnCheckEligibility.Click

        Dim gpa As Double
        Dim income As Double

        'Convert textbox values to numbers
        gpa = Val(txtGPA.Text)
        income = Val(txtIncome.Text)

        'Check if fields are empty
        If txtGPA.Text = "" Or txtIncome.Text = "" Then
            MessageBox.Show("Please enter GPA and Income.", "Input Error")
            Exit Sub
        End If

        'Eligibility rule
        If gpa >= 2.5 And income <= 50000 Then
            MessageBox.Show("Student is eligible for the loan.", "Eligibility Result")
        Else
            MessageBox.Show("Student is NOT eligible for the loan.", "Eligibility Result")
        End If

    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click

        Dim P As Double
        Dim r As Double
        Dim n As Integer
        Dim M As Double
        Dim total As Double

        'Loan amount
        P = Val(txtLoan.Text)

        'Annual interest rate = 8%
        r = 0.08 / 12

        'Loan duration = 5 years
        n = 5 * 12

        'Amortization formula
        M = (P * r * (1 + r) ^ n) / ((1 + r) ^ n - 1)

        total = M * n

        'Display results
        lblMonthly.Text = "Monthly Repayment: " & M.ToString("0.00")
        lblTotal.Text = "Total Repayment: " & total.ToString("0.00")

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Dashboard.Show()
        Me.Hide()
    End Sub
End Class