<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManageAppointment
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Time = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpAptDate = New System.Windows.Forms.DateTimePicker()
        Me.txtComment = New System.Windows.Forms.TextBox()
        Me.cmdSave = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lstUsers = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lstCytometers = New System.Windows.Forms.ComboBox()
        Me.lstTimes = New System.Windows.Forms.ComboBox()
        Me.lstLengths = New System.Windows.Forms.ComboBox()
        Me.lstOperators = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.cmdDelete = New System.Windows.Forms.Button()
        Me.lstFirstname = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cmdCancel = New System.Windows.Forms.Button()
        Me.togSterile = New System.Windows.Forms.CheckBox()
        Me.togOffline = New System.Windows.Forms.CheckBox()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(45, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(30, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Date"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(45, 63)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(54, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Cytometer"
        '
        'Time
        '
        Me.Time.AutoSize = True
        Me.Time.Location = New System.Drawing.Point(47, 208)
        Me.Time.Name = "Time"
        Me.Time.Size = New System.Drawing.Size(40, 13)
        Me.Time.TabIndex = 2
        Me.Time.Text = "Length"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(45, 238)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(60, 13)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Description"
        '
        'dtpAptDate
        '
        Me.dtpAptDate.Location = New System.Drawing.Point(158, 31)
        Me.dtpAptDate.Name = "dtpAptDate"
        Me.dtpAptDate.Size = New System.Drawing.Size(200, 20)
        Me.dtpAptDate.TabIndex = 4
        '
        'txtComment
        '
        Me.txtComment.Location = New System.Drawing.Point(158, 235)
        Me.txtComment.Multiline = True
        Me.txtComment.Name = "txtComment"
        Me.txtComment.Size = New System.Drawing.Size(200, 48)
        Me.txtComment.TabIndex = 7
        '
        'cmdSave
        '
        Me.cmdSave.Location = New System.Drawing.Point(192, 320)
        Me.cmdSave.Name = "cmdSave"
        Me.cmdSave.Size = New System.Drawing.Size(75, 23)
        Me.cmdSave.TabIndex = 8
        Me.cmdSave.Text = "Save"
        Me.cmdSave.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(283, 320)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(75, 23)
        Me.btnClose.TabIndex = 9
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(47, 91)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(55, 13)
        Me.Label3.TabIndex = 11
        Me.Label3.Text = "Username"
        '
        'lstUsers
        '
        Me.lstUsers.FormattingEnabled = True
        Me.lstUsers.Location = New System.Drawing.Point(158, 88)
        Me.lstUsers.Name = "lstUsers"
        Me.lstUsers.Size = New System.Drawing.Size(200, 21)
        Me.lstUsers.TabIndex = 12
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(46, 181)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(30, 13)
        Me.Label5.TabIndex = 13
        Me.Label5.Text = "Time"
        '
        'lstCytometers
        '
        Me.lstCytometers.FormattingEnabled = True
        Me.lstCytometers.Location = New System.Drawing.Point(158, 60)
        Me.lstCytometers.Name = "lstCytometers"
        Me.lstCytometers.Size = New System.Drawing.Size(200, 21)
        Me.lstCytometers.TabIndex = 15
        '
        'lstTimes
        '
        Me.lstTimes.FormattingEnabled = True
        Me.lstTimes.Location = New System.Drawing.Point(158, 178)
        Me.lstTimes.Name = "lstTimes"
        Me.lstTimes.Size = New System.Drawing.Size(200, 21)
        Me.lstTimes.TabIndex = 16
        '
        'lstLengths
        '
        Me.lstLengths.FormattingEnabled = True
        Me.lstLengths.Location = New System.Drawing.Point(158, 205)
        Me.lstLengths.Name = "lstLengths"
        Me.lstLengths.Size = New System.Drawing.Size(200, 21)
        Me.lstLengths.TabIndex = 17
        '
        'lstOperators
        '
        Me.lstOperators.FormattingEnabled = True
        Me.lstOperators.Location = New System.Drawing.Point(158, 148)
        Me.lstOperators.Name = "lstOperators"
        Me.lstOperators.Size = New System.Drawing.Size(200, 21)
        Me.lstOperators.TabIndex = 19
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(47, 151)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(48, 13)
        Me.Label6.TabIndex = 18
        Me.Label6.Text = "Operator"
        '
        'cmdDelete
        '
        Me.cmdDelete.Location = New System.Drawing.Point(12, 320)
        Me.cmdDelete.Name = "cmdDelete"
        Me.cmdDelete.Size = New System.Drawing.Size(75, 23)
        Me.cmdDelete.TabIndex = 20
        Me.cmdDelete.Text = "Delete"
        Me.cmdDelete.UseVisualStyleBackColor = True
        '
        'lstFirstname
        '
        Me.lstFirstname.FormattingEnabled = True
        Me.lstFirstname.Location = New System.Drawing.Point(158, 118)
        Me.lstFirstname.Name = "lstFirstname"
        Me.lstFirstname.Size = New System.Drawing.Size(200, 21)
        Me.lstFirstname.TabIndex = 22
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(47, 121)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(26, 13)
        Me.Label7.TabIndex = 21
        Me.Label7.Text = "First"
        '
        'cmdCancel
        '
        Me.cmdCancel.Location = New System.Drawing.Point(93, 320)
        Me.cmdCancel.Name = "cmdCancel"
        Me.cmdCancel.Size = New System.Drawing.Size(93, 23)
        Me.cmdCancel.TabIndex = 23
        Me.cmdCancel.Text = "Mark Cancel"
        Me.cmdCancel.UseVisualStyleBackColor = True
        '
        'togSterile
        '
        Me.togSterile.AutoSize = True
        Me.togSterile.Location = New System.Drawing.Point(48, 266)
        Me.togSterile.Name = "togSterile"
        Me.togSterile.Size = New System.Drawing.Size(55, 17)
        Me.togSterile.TabIndex = 24
        Me.togSterile.Text = "Sterile"
        Me.togSterile.UseVisualStyleBackColor = True
        '
        'togOffline
        '
        Me.togOffline.AutoSize = True
        Me.togOffline.Location = New System.Drawing.Point(158, 289)
        Me.togOffline.Name = "togOffline"
        Me.togOffline.Size = New System.Drawing.Size(106, 17)
        Me.togOffline.TabIndex = 25
        Me.togOffline.Text = "Cytometer Offline"
        Me.togOffline.UseVisualStyleBackColor = True
        '
        'frmManageAppointment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSkyBlue
        Me.ClientSize = New System.Drawing.Size(373, 352)
        Me.Controls.Add(Me.togOffline)
        Me.Controls.Add(Me.togSterile)
        Me.Controls.Add(Me.cmdCancel)
        Me.Controls.Add(Me.lstFirstname)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.cmdDelete)
        Me.Controls.Add(Me.lstOperators)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.lstLengths)
        Me.Controls.Add(Me.lstTimes)
        Me.Controls.Add(Me.lstCytometers)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.lstUsers)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.cmdSave)
        Me.Controls.Add(Me.txtComment)
        Me.Controls.Add(Me.dtpAptDate)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Time)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmManageAppointment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Manage Appointment"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Time As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents dtpAptDate As DateTimePicker
    Friend WithEvents txtComment As TextBox
    Friend WithEvents cmdSave As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents lstUsers As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents lstCytometers As ComboBox
    Friend WithEvents lstTimes As ComboBox
    Friend WithEvents lstLengths As ComboBox
    Friend WithEvents lstOperators As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents cmdDelete As Button
    Friend WithEvents lstFirstname As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents cmdCancel As Button
    Friend WithEvents togSterile As CheckBox
    Friend WithEvents togOffline As CheckBox
End Class
