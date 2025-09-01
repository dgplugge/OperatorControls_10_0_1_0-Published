<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmNotify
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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lstAppointments = New System.Windows.Forms.ListBox()
        Me.lstNciUsers = New System.Windows.Forms.ListBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdEmailSingle = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdEmailAll = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.numWeeks = New System.Windows.Forms.NumericUpDown()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.numWeeks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lstAppointments)
        Me.GroupBox1.Controls.Add(Me.lstNciUsers)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(812, 312)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Schedule"
        '
        'lstAppointments
        '
        Me.lstAppointments.FormattingEnabled = True
        Me.lstAppointments.Location = New System.Drawing.Point(151, 20)
        Me.lstAppointments.Name = "lstAppointments"
        Me.lstAppointments.Size = New System.Drawing.Size(655, 277)
        Me.lstAppointments.TabIndex = 1
        '
        'lstNciUsers
        '
        Me.lstNciUsers.FormattingEnabled = True
        Me.lstNciUsers.Location = New System.Drawing.Point(6, 20)
        Me.lstNciUsers.Name = "lstNciUsers"
        Me.lstNciUsers.Size = New System.Drawing.Size(139, 277)
        Me.lstNciUsers.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(749, 362)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 1
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdEmailSingle
        '
        Me.cmdEmailSingle.Location = New System.Drawing.Point(6, 19)
        Me.cmdEmailSingle.Name = "cmdEmailSingle"
        Me.cmdEmailSingle.Size = New System.Drawing.Size(101, 23)
        Me.cmdEmailSingle.TabIndex = 2
        Me.cmdEmailSingle.Text = "Current"
        Me.cmdEmailSingle.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmdEmailAll)
        Me.GroupBox2.Controls.Add(Me.cmdEmailSingle)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 330)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(223, 50)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Email Schedule"
        '
        'cmdEmailAll
        '
        Me.cmdEmailAll.Location = New System.Drawing.Point(113, 19)
        Me.cmdEmailAll.Name = "cmdEmailAll"
        Me.cmdEmailAll.Size = New System.Drawing.Size(101, 23)
        Me.cmdEmailAll.TabIndex = 3
        Me.cmdEmailAll.Text = "Everyone"
        Me.cmdEmailAll.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.numWeeks)
        Me.GroupBox3.Location = New System.Drawing.Point(250, 330)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(84, 50)
        Me.GroupBox3.TabIndex = 4
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Weeks"
        '
        'numWeeks
        '
        Me.numWeeks.Location = New System.Drawing.Point(6, 19)
        Me.numWeeks.Name = "numWeeks"
        Me.numWeeks.Size = New System.Drawing.Size(67, 20)
        Me.numWeeks.TabIndex = 5
        '
        'txtStatus
        '
        Me.txtStatus.Enabled = False
        Me.txtStatus.Location = New System.Drawing.Point(340, 336)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(484, 20)
        Me.txtStatus.TabIndex = 5
        '
        'frmNotify
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.SandyBrown
        Me.ClientSize = New System.Drawing.Size(836, 392)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmNotify"
        Me.Text = "User Notify"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.numWeeks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lstNciUsers As ListBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents lstAppointments As ListBox
    Friend WithEvents cmdEmailSingle As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cmdEmailAll As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents numWeeks As NumericUpDown
    Friend WithEvents txtStatus As TextBox
End Class
