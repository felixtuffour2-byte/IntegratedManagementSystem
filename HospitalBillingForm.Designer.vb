<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HospitalBillingForm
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
        txtWardType = New Label()
        Label3 = New Label()
        txtPatientName = New TextBox()
        txtDays = New TextBox()
        cmbWard = New ComboBox()
        Label1 = New Label()
        lblFinalBill = New Label()
        lblTreatment = New Label()
        chkLab = New CheckBox()
        chkXray = New CheckBox()
        chkSurgery = New CheckBox()
        btnCalculate = New Button()
        btnBack = New Button()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(183, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(239, 30)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Hospital Billing System"
        ' 
        ' txtWardType
        ' 
        txtWardType.AutoSize = True
        txtWardType.Location = New Point(12, 91)
        txtWardType.Name = "txtWardType"
        txtWardType.Size = New Size(63, 15)
        txtWardType.TabIndex = 1
        txtWardType.Text = "Ward Type"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(12, 61)
        Label3.Name = "Label3"
        Label3.Size = New Size(79, 15)
        Label3.TabIndex = 2
        Label3.Text = "Patient Name"
        ' 
        ' txtPatientName
        ' 
        txtPatientName.Location = New Point(111, 53)
        txtPatientName.Name = "txtPatientName"
        txtPatientName.Size = New Size(200, 23)
        txtPatientName.TabIndex = 3
        ' 
        ' txtDays
        ' 
        txtDays.Location = New Point(111, 112)
        txtDays.Name = "txtDays"
        txtDays.Size = New Size(200, 23)
        txtDays.TabIndex = 4
        ' 
        ' cmbWard
        ' 
        cmbWard.FormattingEnabled = True
        cmbWard.Location = New Point(111, 83)
        cmbWard.Name = "cmbWard"
        cmbWard.Size = New Size(200, 23)
        cmbWard.TabIndex = 5
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 118)
        Label1.Name = "Label1"
        Label1.Size = New Size(93, 15)
        Label1.TabIndex = 6
        Label1.Text = "Number of Days"
        ' 
        ' lblFinalBill
        ' 
        lblFinalBill.AutoSize = True
        lblFinalBill.Location = New Point(12, 323)
        lblFinalBill.Name = "lblFinalBill"
        lblFinalBill.Size = New Size(54, 15)
        lblFinalBill.TabIndex = 7
        lblFinalBill.Text = "Final Bill:"
        ' 
        ' lblTreatment
        ' 
        lblTreatment.AutoSize = True
        lblTreatment.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTreatment.Location = New Point(12, 151)
        lblTreatment.Name = "lblTreatment"
        lblTreatment.Size = New Size(121, 15)
        lblTreatment.TabIndex = 8
        lblTreatment.Text = "Optional Treatments"
        ' 
        ' chkLab
        ' 
        chkLab.AutoSize = True
        chkLab.Location = New Point(12, 179)
        chkLab.Name = "chkLab"
        chkLab.Size = New Size(136, 19)
        chkLab.TabIndex = 11
        chkLab.Text = "Laboratory Test (150)"
        chkLab.UseVisualStyleBackColor = True
        ' 
        ' chkXray
        ' 
        chkXray.AutoSize = True
        chkXray.Location = New Point(12, 204)
        chkXray.Name = "chkXray"
        chkXray.Size = New Size(86, 19)
        chkXray.TabIndex = 12
        chkXray.Text = "X-Ray (100)"
        chkXray.UseVisualStyleBackColor = True
        ' 
        ' chkSurgery
        ' 
        chkSurgery.AutoSize = True
        chkSurgery.Location = New Point(12, 229)
        chkSurgery.Name = "chkSurgery"
        chkSurgery.Size = New Size(101, 19)
        chkSurgery.TabIndex = 13
        chkSurgery.Text = "Surgery (1000)"
        chkSurgery.UseVisualStyleBackColor = True
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Location = New Point(12, 263)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(150, 23)
        btnCalculate.TabIndex = 14
        btnCalculate.Text = "Calculate Bill"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' btnBack
        ' 
        btnBack.Location = New Point(12, 367)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(149, 23)
        btnBack.TabIndex = 15
        btnBack.Text = "Back to Dashboard"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' HospitalBillingForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(634, 411)
        Controls.Add(btnBack)
        Controls.Add(btnCalculate)
        Controls.Add(chkSurgery)
        Controls.Add(chkXray)
        Controls.Add(chkLab)
        Controls.Add(lblTreatment)
        Controls.Add(lblFinalBill)
        Controls.Add(Label1)
        Controls.Add(cmbWard)
        Controls.Add(txtDays)
        Controls.Add(txtPatientName)
        Controls.Add(Label3)
        Controls.Add(txtWardType)
        Controls.Add(lblTitle)
        Name = "HospitalBillingForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Hospital Billing Module"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend Protected WithEvents txtWardType As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtPatientName As TextBox
    Friend WithEvents txtDays As TextBox
    Friend WithEvents cmbWard As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lblFinalBill As Label
    Friend WithEvents lblTreatment As Label
    Friend WithEvents chkLab As CheckBox
    Friend WithEvents chkXray As CheckBox
    Friend WithEvents chkSurgery As CheckBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnBack As Button
End Class
