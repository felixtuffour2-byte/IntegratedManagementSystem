<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Student_Loan_Module
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        lblTitle = New Label()
        Label1 = New Label()
        txtStudentName = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtGPA = New TextBox()
        txtIncome = New TextBox()
        txtLoan = New TextBox()
        btnCheckEligibility = New Button()
        btnCalculate = New Button()
        lblMonthly = New Label()
        lblTotal = New Label()
        btnBack = New Button()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(137, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(346, 30)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Student Loan Management Sytem"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(20, 69)
        Label1.Name = "Label1"
        Label1.Size = New Size(83, 15)
        Label1.TabIndex = 1
        Label1.Text = "Student Name"
        ' 
        ' txtStudentName
        ' 
        txtStudentName.Location = New Point(158, 61)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.Size = New Size(100, 23)
        txtStudentName.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(20, 98)
        Label2.Name = "Label2"
        Label2.Size = New Size(29, 15)
        Label2.TabIndex = 3
        Label2.Text = "GPA"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(20, 127)
        Label3.Name = "Label3"
        Label3.Size = New Size(126, 15)
        Label3.TabIndex = 5
        Label3.Text = "Family Annual Income"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(20, 159)
        Label4.Name = "Label4"
        Label4.Size = New Size(131, 15)
        Label4.TabIndex = 6
        Label4.Text = "Loan Amout Requested"
        ' 
        ' txtGPA
        ' 
        txtGPA.Location = New Point(158, 90)
        txtGPA.Name = "txtGPA"
        txtGPA.Size = New Size(100, 23)
        txtGPA.TabIndex = 4
        ' 
        ' txtIncome
        ' 
        txtIncome.Location = New Point(158, 119)
        txtIncome.Name = "txtIncome"
        txtIncome.Size = New Size(100, 23)
        txtIncome.TabIndex = 7
        ' 
        ' txtLoan
        ' 
        txtLoan.Location = New Point(158, 151)
        txtLoan.Name = "txtLoan"
        txtLoan.Size = New Size(100, 23)
        txtLoan.TabIndex = 8
        ' 
        ' btnCheckEligibility
        ' 
        btnCheckEligibility.Enabled = False
        btnCheckEligibility.Location = New Point(20, 201)
        btnCheckEligibility.Name = "btnCheckEligibility"
        btnCheckEligibility.Size = New Size(83, 23)
        btnCheckEligibility.TabIndex = 9
        btnCheckEligibility.Text = "Check"
        btnCheckEligibility.UseVisualStyleBackColor = True
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Enabled = False
        btnCalculate.Location = New Point(137, 201)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(131, 23)
        btnCalculate.TabIndex = 10
        btnCalculate.Text = "Calculate Repayment"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' lblMonthly
        ' 
        lblMonthly.AutoSize = True
        lblMonthly.Location = New Point(20, 252)
        lblMonthly.Name = "lblMonthly"
        lblMonthly.Size = New Size(118, 15)
        lblMonthly.TabIndex = 11
        lblMonthly.Text = "Monthly Repayment:"
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Location = New Point(20, 284)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(99, 15)
        lblTotal.TabIndex = 12
        lblTotal.Text = "Total Repayment:"
        ' 
        ' btnBack
        ' 
        btnBack.Location = New Point(20, 318)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(131, 23)
        btnBack.TabIndex = 13
        btnBack.Text = "Back to Dashboard"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' Student_Loan_Module
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(634, 411)
        Controls.Add(btnBack)
        Controls.Add(lblTotal)
        Controls.Add(lblMonthly)
        Controls.Add(btnCalculate)
        Controls.Add(btnCheckEligibility)
        Controls.Add(txtLoan)
        Controls.Add(txtIncome)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(txtGPA)
        Controls.Add(Label2)
        Controls.Add(txtStudentName)
        Controls.Add(Label1)
        Controls.Add(lblTitle)
        Name = "Student_Loan_Module"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Student Loan Module"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtGPA As TextBox
    Friend WithEvents txtIncome As TextBox
    Friend WithEvents txtLoan As TextBox
    Friend WithEvents btnCheckEligibility As Button
    Friend WithEvents btnCalculate As Button
    Friend WithEvents lblMonthly As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents btnBack As Button
End Class
