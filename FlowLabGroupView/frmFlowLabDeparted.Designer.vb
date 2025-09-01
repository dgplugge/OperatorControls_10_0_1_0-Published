<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFlowLabDeparted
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
        Me.txtNewUser = New System.Windows.Forms.TextBox()
        Me.cmdSaveDeparted = New System.Windows.Forms.Button()
        Me.lstAssignedPI = New System.Windows.Forms.ListBox()
        Me.txtPILast = New System.Windows.Forms.TextBox()
        Me.txtPIFirst = New System.Windows.Forms.TextBox()
        Me.lstPrimaryList = New System.Windows.Forms.ComboBox()
        Me.TxtLastname = New System.Windows.Forms.TextBox()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.lstUsers = New System.Windows.Forms.ListBox()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.cmdUpdateDatabase = New System.Windows.Forms.Button()
        Me.cmdDeleteDeparted = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtNewUser
        '
        Me.txtNewUser.Location = New System.Drawing.Point(12, 37)
        Me.txtNewUser.Name = "txtNewUser"
        Me.txtNewUser.Size = New System.Drawing.Size(230, 20)
        Me.txtNewUser.TabIndex = 22
        '
        'cmdSaveDeparted
        '
        Me.cmdSaveDeparted.Location = New System.Drawing.Point(296, 413)
        Me.cmdSaveDeparted.Name = "cmdSaveDeparted"
        Me.cmdSaveDeparted.Size = New System.Drawing.Size(101, 23)
        Me.cmdSaveDeparted.TabIndex = 21
        Me.cmdSaveDeparted.Text = "Save Departed"
        Me.cmdSaveDeparted.UseVisualStyleBackColor = True
        '
        'lstAssignedPI
        '
        Me.lstAssignedPI.FormattingEnabled = True
        Me.lstAssignedPI.Location = New System.Drawing.Point(248, 65)
        Me.lstAssignedPI.Name = "lstAssignedPI"
        Me.lstAssignedPI.Size = New System.Drawing.Size(230, 316)
        Me.lstAssignedPI.TabIndex = 20
        '
        'txtPILast
        '
        Me.txtPILast.Location = New System.Drawing.Point(367, 10)
        Me.txtPILast.Name = "txtPILast"
        Me.txtPILast.Size = New System.Drawing.Size(111, 20)
        Me.txtPILast.TabIndex = 19
        '
        'txtPIFirst
        '
        Me.txtPIFirst.Location = New System.Drawing.Point(248, 10)
        Me.txtPIFirst.Name = "txtPIFirst"
        Me.txtPIFirst.Size = New System.Drawing.Size(113, 20)
        Me.txtPIFirst.TabIndex = 18
        '
        'lstPrimaryList
        '
        Me.lstPrimaryList.FormattingEnabled = True
        Me.lstPrimaryList.Location = New System.Drawing.Point(248, 36)
        Me.lstPrimaryList.Name = "lstPrimaryList"
        Me.lstPrimaryList.Size = New System.Drawing.Size(230, 21)
        Me.lstPrimaryList.TabIndex = 17
        '
        'TxtLastname
        '
        Me.TxtLastname.Location = New System.Drawing.Point(131, 11)
        Me.TxtLastname.Name = "TxtLastname"
        Me.TxtLastname.Size = New System.Drawing.Size(111, 20)
        Me.TxtLastname.TabIndex = 16
        '
        'txtFirstName
        '
        Me.txtFirstName.Location = New System.Drawing.Point(12, 11)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(113, 20)
        Me.txtFirstName.TabIndex = 15
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(403, 413)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 13
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'lstUsers
        '
        Me.lstUsers.FormattingEnabled = True
        Me.lstUsers.Location = New System.Drawing.Point(12, 65)
        Me.lstUsers.Name = "lstUsers"
        Me.lstUsers.Size = New System.Drawing.Size(230, 316)
        Me.lstUsers.TabIndex = 12
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(12, 387)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(466, 20)
        Me.txtStatus.TabIndex = 23
        '
        'cmdUpdateDatabase
        '
        Me.cmdUpdateDatabase.Location = New System.Drawing.Point(189, 413)
        Me.cmdUpdateDatabase.Name = "cmdUpdateDatabase"
        Me.cmdUpdateDatabase.Size = New System.Drawing.Size(101, 23)
        Me.cmdUpdateDatabase.TabIndex = 24
        Me.cmdUpdateDatabase.Text = "Update Database"
        Me.cmdUpdateDatabase.UseVisualStyleBackColor = True
        '
        'cmdDeleteDeparted
        '
        Me.cmdDeleteDeparted.Location = New System.Drawing.Point(82, 413)
        Me.cmdDeleteDeparted.Name = "cmdDeleteDeparted"
        Me.cmdDeleteDeparted.Size = New System.Drawing.Size(101, 23)
        Me.cmdDeleteDeparted.TabIndex = 25
        Me.cmdDeleteDeparted.Text = "Delete Departed"
        Me.cmdDeleteDeparted.UseVisualStyleBackColor = True
        '
        'frmFlowLabDeparted
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightYellow
        Me.ClientSize = New System.Drawing.Size(490, 448)
        Me.Controls.Add(Me.cmdDeleteDeparted)
        Me.Controls.Add(Me.cmdUpdateDatabase)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.txtNewUser)
        Me.Controls.Add(Me.cmdSaveDeparted)
        Me.Controls.Add(Me.lstAssignedPI)
        Me.Controls.Add(Me.txtPILast)
        Me.Controls.Add(Me.txtPIFirst)
        Me.Controls.Add(Me.lstPrimaryList)
        Me.Controls.Add(Me.TxtLastname)
        Me.Controls.Add(Me.txtFirstName)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.lstUsers)
        Me.Name = "frmFlowLabDeparted"
        Me.Text = "Flow Lab Departed"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtNewUser As TextBox
    Friend WithEvents cmdSaveDeparted As Button
    Friend WithEvents lstAssignedPI As ListBox
    Friend WithEvents txtPILast As TextBox
    Friend WithEvents txtPIFirst As TextBox
    Friend WithEvents lstPrimaryList As ComboBox
    Friend WithEvents TxtLastname As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents lstUsers As ListBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents cmdUpdateDatabase As Button
    Friend WithEvents cmdDeleteDeparted As Button
End Class
