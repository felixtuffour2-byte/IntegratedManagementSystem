<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dashboard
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
        btnHospital = New Button()
        btnLoan = New Button()
        btnLogout = New Button()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(68, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(439, 30)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Integrated Management System Dashboard"
        ' 
        ' btnHospital
        ' 
        btnHospital.BackColor = Color.SteelBlue
        btnHospital.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnHospital.ForeColor = Color.White
        btnHospital.Location = New Point(184, 73)
        btnHospital.Name = "btnHospital"
        btnHospital.Size = New Size(200, 50)
        btnHospital.TabIndex = 1
        btnHospital.Text = "Hospital Billing"
        btnHospital.UseVisualStyleBackColor = False
        ' 
        ' btnLoan
        ' 
        btnLoan.BackColor = Color.SteelBlue
        btnLoan.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLoan.ForeColor = Color.White
        btnLoan.Location = New Point(184, 162)
        btnLoan.Name = "btnLoan"
        btnLoan.Size = New Size(200, 50)
        btnLoan.TabIndex = 2
        btnLoan.Text = "Student Loan"
        btnLoan.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.IndianRed
        btnLogout.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(184, 252)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(200, 50)
        btnLogout.TabIndex = 3
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' Dashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(584, 361)
        Controls.Add(btnLogout)
        Controls.Add(btnLoan)
        Controls.Add(btnHospital)
        Controls.Add(lblTitle)
        Name = "Dashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "System Dashboard"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents btnHospital As Button
    Friend WithEvents btnLoan As Button
    Friend WithEvents btnLogout As Button
End Class
