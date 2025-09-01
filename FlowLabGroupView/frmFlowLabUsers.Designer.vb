<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFlowLabUsers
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
        Me.lstUsers = New System.Windows.Forms.ListBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdUpdate = New System.Windows.Forms.Button()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.TxtLastname = New System.Windows.Forms.TextBox()
        Me.lstPrimaryList = New System.Windows.Forms.ComboBox()
        Me.txtPILast = New System.Windows.Forms.TextBox()
        Me.txtPIFirst = New System.Windows.Forms.TextBox()
        Me.lstAssignedPI = New System.Windows.Forms.ListBox()
        Me.cmdSavePeeEye = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'lstUsers
        '
        Me.lstUsers.FormattingEnabled = True
        Me.lstUsers.Location = New System.Drawing.Point(12, 66)
        Me.lstUsers.Name = "lstUsers"
        Me.lstUsers.Size = New System.Drawing.Size(230, 316)
        Me.lstUsers.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(403, 388)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 1
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdUpdate
        '
        Me.cmdUpdate.Location = New System.Drawing.Point(167, 388)
        Me.cmdUpdate.Name = "cmdUpdate"
        Me.cmdUpdate.Size = New System.Drawing.Size(75, 23)
        Me.cmdUpdate.TabIndex = 2
        Me.cmdUpdate.Text = "Update"
        Me.cmdUpdate.UseVisualStyleBackColor = True
        '
        'txtFirstName
        '
        Me.txtFirstName.Location = New System.Drawing.Point(12, 12)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(113, 20)
        Me.txtFirstName.TabIndex = 3
        '
        'TxtLastname
        '
        Me.TxtLastname.Location = New System.Drawing.Point(131, 12)
        Me.TxtLastname.Name = "TxtLastname"
        Me.TxtLastname.Size = New System.Drawing.Size(111, 20)
        Me.TxtLastname.TabIndex = 4
        '
        'lstPrimaryList
        '
        Me.lstPrimaryList.FormattingEnabled = True
        Me.lstPrimaryList.Location = New System.Drawing.Point(248, 37)
        Me.lstPrimaryList.Name = "lstPrimaryList"
        Me.lstPrimaryList.Size = New System.Drawing.Size(230, 21)
        Me.lstPrimaryList.TabIndex = 6
        '
        'txtPILast
        '
        Me.txtPILast.Location = New System.Drawing.Point(367, 11)
        Me.txtPILast.Name = "txtPILast"
        Me.txtPILast.Size = New System.Drawing.Size(111, 20)
        Me.txtPILast.TabIndex = 8
        '
        'txtPIFirst
        '
        Me.txtPIFirst.Location = New System.Drawing.Point(248, 11)
        Me.txtPIFirst.Name = "txtPIFirst"
        Me.txtPIFirst.Size = New System.Drawing.Size(113, 20)
        Me.txtPIFirst.TabIndex = 7
        '
        'lstAssignedPI
        '
        Me.lstAssignedPI.FormattingEnabled = True
        Me.lstAssignedPI.Location = New System.Drawing.Point(248, 66)
        Me.lstAssignedPI.Name = "lstAssignedPI"
        Me.lstAssignedPI.Size = New System.Drawing.Size(230, 316)
        Me.lstAssignedPI.TabIndex = 9
        '
        'cmdSavePeeEye
        '
        Me.cmdSavePeeEye.Location = New System.Drawing.Point(296, 388)
        Me.cmdSavePeeEye.Name = "cmdSavePeeEye"
        Me.cmdSavePeeEye.Size = New System.Drawing.Size(101, 23)
        Me.cmdSavePeeEye.TabIndex = 10
        Me.cmdSavePeeEye.Text = "Save Primary"
        Me.cmdSavePeeEye.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(12, 38)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(230, 20)
        Me.txtStatus.TabIndex = 11
        '
        'frmFlowLabUsers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.AliceBlue
        Me.ClientSize = New System.Drawing.Size(487, 420)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.cmdSavePeeEye)
        Me.Controls.Add(Me.lstAssignedPI)
        Me.Controls.Add(Me.txtPILast)
        Me.Controls.Add(Me.txtPIFirst)
        Me.Controls.Add(Me.lstPrimaryList)
        Me.Controls.Add(Me.TxtLastname)
        Me.Controls.Add(Me.txtFirstName)
        Me.Controls.Add(Me.cmdUpdate)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.lstUsers)
        Me.Name = "frmFlowLabUsers"
        Me.Text = "Flow Lab Users"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lstUsers As ListBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents cmdUpdate As Button
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents TxtLastname As TextBox
    Friend WithEvents lstPrimaryList As ComboBox
    Friend WithEvents txtPILast As TextBox
    Friend WithEvents txtPIFirst As TextBox
    Friend WithEvents lstAssignedPI As ListBox
    Friend WithEvents cmdSavePeeEye As Button
    Friend WithEvents txtStatus As TextBox
End Class
