<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRunTracker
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
        Me.txtLastRunName = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtLastRunNumber = New System.Windows.Forms.TextBox()
        Me.grpNew = New System.Windows.Forms.GroupBox()
        Me.lstAllRxxxxx = New System.Windows.Forms.ComboBox()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.lstUnlogged = New System.Windows.Forms.ListBox()
        Me.lstMachine = New System.Windows.Forms.ListBox()
        Me.cmdRemoveReserve = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.SPBusy = New DivaArchiveView.SpinningProgress()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.lstReserveDates = New System.Windows.Forms.ListBox()
        Me.lstReserved = New System.Windows.Forms.ListBox()
        Me.txtLockedRun = New System.Windows.Forms.Label()
        Me.lblLock = New System.Windows.Forms.Label()
        Me.lstMachines = New System.Windows.Forms.ComboBox()
        Me.cmdReserve = New System.Windows.Forms.Button()
        Me.txtNextRxxxxx = New System.Windows.Forms.TextBox()
        Me.cmdManagement = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdNCIUsers = New System.Windows.Forms.Button()
        Me.lstNCIUsers = New System.Windows.Forms.ComboBox()
        Me.grpReserve = New System.Windows.Forms.GroupBox()
        Me.txtLoc = New System.Windows.Forms.TextBox()
        Me.txtDesc = New System.Windows.Forms.TextBox()
        Me.txtSerial = New System.Windows.Forms.TextBox()
        Me.grpNew.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.grpReserve.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtLastRunName
        '
        Me.txtLastRunName.Location = New System.Drawing.Point(9, 49)
        Me.txtLastRunName.Name = "txtLastRunName"
        Me.txtLastRunName.Size = New System.Drawing.Size(392, 20)
        Me.txtLastRunName.TabIndex = 20
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(14, 21)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(65, 21)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "Last Run"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtLastRunNumber
        '
        Me.txtLastRunNumber.Location = New System.Drawing.Point(84, 22)
        Me.txtLastRunNumber.Name = "txtLastRunNumber"
        Me.txtLastRunNumber.Size = New System.Drawing.Size(100, 20)
        Me.txtLastRunNumber.TabIndex = 10
        '
        'grpNew
        '
        Me.grpNew.Controls.Add(Me.txtLastRunName)
        Me.grpNew.Controls.Add(Me.Label1)
        Me.grpNew.Controls.Add(Me.lstAllRxxxxx)
        Me.grpNew.Controls.Add(Me.txtLastRunNumber)
        Me.grpNew.Location = New System.Drawing.Point(9, 57)
        Me.grpNew.Name = "grpNew"
        Me.grpNew.Size = New System.Drawing.Size(406, 80)
        Me.grpNew.TabIndex = 20
        Me.grpNew.TabStop = False
        Me.grpNew.Text = "Server"
        '
        'lstAllRxxxxx
        '
        Me.lstAllRxxxxx.FormattingEnabled = True
        Me.lstAllRxxxxx.Location = New System.Drawing.Point(190, 22)
        Me.lstAllRxxxxx.Name = "lstAllRxxxxx"
        Me.lstAllRxxxxx.Size = New System.Drawing.Size(121, 21)
        Me.lstAllRxxxxx.TabIndex = 13
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(11, 292)
        Me.txtStatus.Margin = New System.Windows.Forms.Padding(2)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(392, 20)
        Me.txtStatus.TabIndex = 23
        '
        'lstUnlogged
        '
        Me.lstUnlogged.FormattingEnabled = True
        Me.lstUnlogged.Location = New System.Drawing.Point(11, 232)
        Me.lstUnlogged.Name = "lstUnlogged"
        Me.lstUnlogged.Size = New System.Drawing.Size(106, 56)
        Me.lstUnlogged.TabIndex = 22
        '
        'lstMachine
        '
        Me.lstMachine.FormattingEnabled = True
        Me.lstMachine.Location = New System.Drawing.Point(124, 105)
        Me.lstMachine.Name = "lstMachine"
        Me.lstMachine.Size = New System.Drawing.Size(145, 121)
        Me.lstMachine.TabIndex = 21
        '
        'cmdRemoveReserve
        '
        Me.cmdRemoveReserve.Location = New System.Drawing.Point(11, 78)
        Me.cmdRemoveReserve.Name = "cmdRemoveReserve"
        Me.cmdRemoveReserve.Size = New System.Drawing.Size(122, 23)
        Me.cmdRemoveReserve.TabIndex = 20
        Me.cmdRemoveReserve.Text = "Remove Reserve"
        Me.cmdRemoveReserve.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.Location = New System.Drawing.Point(53, 19)
        Me.lblStatus.Multiline = True
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.lblStatus.Size = New System.Drawing.Size(348, 117)
        Me.lblStatus.TabIndex = 1
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.SPBusy)
        Me.GroupBox3.Controls.Add(Me.lblStatus)
        Me.GroupBox3.Location = New System.Drawing.Point(9, 468)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(406, 146)
        Me.GroupBox3.TabIndex = 18
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Status"
        '
        'SPBusy
        '
        Me.SPBusy.Location = New System.Drawing.Point(10, 27)
        Me.SPBusy.Name = "SPBusy"
        Me.SPBusy.Size = New System.Drawing.Size(30, 30)
        Me.SPBusy.TabIndex = 2
        Me.SPBusy.TransistionSegment = 2
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(335, 620)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 17
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'lstReserveDates
        '
        Me.lstReserveDates.FormattingEnabled = True
        Me.lstReserveDates.Location = New System.Drawing.Point(274, 105)
        Me.lstReserveDates.Name = "lstReserveDates"
        Me.lstReserveDates.Size = New System.Drawing.Size(116, 121)
        Me.lstReserveDates.TabIndex = 19
        '
        'lstReserved
        '
        Me.lstReserved.FormattingEnabled = True
        Me.lstReserved.Location = New System.Drawing.Point(11, 105)
        Me.lstReserved.Name = "lstReserved"
        Me.lstReserved.Size = New System.Drawing.Size(106, 121)
        Me.lstReserved.TabIndex = 18
        '
        'txtLockedRun
        '
        Me.txtLockedRun.AutoSize = True
        Me.txtLockedRun.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLockedRun.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtLockedRun.Location = New System.Drawing.Point(297, 23)
        Me.txtLockedRun.Name = "txtLockedRun"
        Me.txtLockedRun.Size = New System.Drawing.Size(64, 17)
        Me.txtLockedRun.TabIndex = 17
        Me.txtLockedRun.Text = "R00000"
        '
        'lblLock
        '
        Me.lblLock.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblLock.Location = New System.Drawing.Point(274, 78)
        Me.lblLock.Name = "lblLock"
        Me.lblLock.Size = New System.Drawing.Size(115, 20)
        Me.lblLock.TabIndex = 15
        '
        'lstMachines
        '
        Me.lstMachines.FormattingEnabled = True
        Me.lstMachines.Location = New System.Drawing.Point(10, 21)
        Me.lstMachines.Name = "lstMachines"
        Me.lstMachines.Size = New System.Drawing.Size(186, 21)
        Me.lstMachines.TabIndex = 14
        '
        'cmdReserve
        '
        Me.cmdReserve.Location = New System.Drawing.Point(144, 78)
        Me.cmdReserve.Name = "cmdReserve"
        Me.cmdReserve.Size = New System.Drawing.Size(102, 23)
        Me.cmdReserve.TabIndex = 13
        Me.cmdReserve.Text = "Reserve"
        Me.cmdReserve.UseVisualStyleBackColor = True
        '
        'txtNextRxxxxx
        '
        Me.txtNextRxxxxx.Location = New System.Drawing.Point(202, 22)
        Me.txtNextRxxxxx.Name = "txtNextRxxxxx"
        Me.txtNextRxxxxx.Size = New System.Drawing.Size(88, 20)
        Me.txtNextRxxxxx.TabIndex = 12
        '
        'cmdManagement
        '
        Me.cmdManagement.Location = New System.Drawing.Point(319, 19)
        Me.cmdManagement.Name = "cmdManagement"
        Me.cmdManagement.Size = New System.Drawing.Size(81, 23)
        Me.cmdManagement.TabIndex = 3
        Me.cmdManagement.Text = "Manage"
        Me.cmdManagement.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmdManagement)
        Me.GroupBox2.Controls.Add(Me.cmdNCIUsers)
        Me.GroupBox2.Controls.Add(Me.lstNCIUsers)
        Me.GroupBox2.Location = New System.Drawing.Point(9, 7)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(406, 50)
        Me.GroupBox2.TabIndex = 16
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "NCI Users"
        '
        'cmdNCIUsers
        '
        Me.cmdNCIUsers.Location = New System.Drawing.Point(9, 19)
        Me.cmdNCIUsers.Name = "cmdNCIUsers"
        Me.cmdNCIUsers.Size = New System.Drawing.Size(81, 23)
        Me.cmdNCIUsers.TabIndex = 1
        Me.cmdNCIUsers.Text = "NCI Users"
        Me.cmdNCIUsers.UseVisualStyleBackColor = True
        '
        'lstNCIUsers
        '
        Me.lstNCIUsers.FormattingEnabled = True
        Me.lstNCIUsers.Location = New System.Drawing.Point(96, 19)
        Me.lstNCIUsers.Name = "lstNCIUsers"
        Me.lstNCIUsers.Size = New System.Drawing.Size(210, 21)
        Me.lstNCIUsers.TabIndex = 2
        '
        'grpReserve
        '
        Me.grpReserve.Controls.Add(Me.txtLoc)
        Me.grpReserve.Controls.Add(Me.txtDesc)
        Me.grpReserve.Controls.Add(Me.txtSerial)
        Me.grpReserve.Controls.Add(Me.txtStatus)
        Me.grpReserve.Controls.Add(Me.lstUnlogged)
        Me.grpReserve.Controls.Add(Me.lstMachine)
        Me.grpReserve.Controls.Add(Me.cmdRemoveReserve)
        Me.grpReserve.Controls.Add(Me.lstReserveDates)
        Me.grpReserve.Controls.Add(Me.lstReserved)
        Me.grpReserve.Controls.Add(Me.txtLockedRun)
        Me.grpReserve.Controls.Add(Me.lblLock)
        Me.grpReserve.Controls.Add(Me.lstMachines)
        Me.grpReserve.Controls.Add(Me.cmdReserve)
        Me.grpReserve.Controls.Add(Me.txtNextRxxxxx)
        Me.grpReserve.Location = New System.Drawing.Point(9, 141)
        Me.grpReserve.Name = "grpReserve"
        Me.grpReserve.Size = New System.Drawing.Size(406, 321)
        Me.grpReserve.TabIndex = 19
        Me.grpReserve.TabStop = False
        Me.grpReserve.Text = "Reserver"
        '
        'txtLoc
        '
        Me.txtLoc.Location = New System.Drawing.Point(264, 48)
        Me.txtLoc.Name = "txtLoc"
        Me.txtLoc.Size = New System.Drawing.Size(121, 20)
        Me.txtLoc.TabIndex = 26
        '
        'txtDesc
        '
        Me.txtDesc.Location = New System.Drawing.Point(137, 48)
        Me.txtDesc.Name = "txtDesc"
        Me.txtDesc.Size = New System.Drawing.Size(121, 20)
        Me.txtDesc.TabIndex = 25
        '
        'txtSerial
        '
        Me.txtSerial.Location = New System.Drawing.Point(10, 48)
        Me.txtSerial.Name = "txtSerial"
        Me.txtSerial.Size = New System.Drawing.Size(121, 20)
        Me.txtSerial.TabIndex = 24
        '
        'frmRunTracker
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PaleTurquoise
        Me.ClientSize = New System.Drawing.Size(425, 653)
        Me.Controls.Add(Me.grpNew)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.grpReserve)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "frmRunTracker"
        Me.Text = "Run Tracker"
        Me.grpNew.ResumeLayout(False)
        Me.grpNew.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.grpReserve.ResumeLayout(False)
        Me.grpReserve.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents txtLastRunName As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtLastRunNumber As TextBox
    Friend WithEvents grpNew As GroupBox
    Friend WithEvents lstAllRxxxxx As ComboBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents lstUnlogged As ListBox
    Friend WithEvents lstMachine As ListBox
    Friend WithEvents cmdRemoveReserve As Button
    Friend WithEvents lblStatus As TextBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents lstReserveDates As ListBox
    Friend WithEvents lstReserved As ListBox
    Friend WithEvents txtLockedRun As Label
    Friend WithEvents lblLock As Label
    Friend WithEvents lstMachines As ComboBox
    Friend WithEvents cmdReserve As Button
    Friend WithEvents txtNextRxxxxx As TextBox
    Friend WithEvents cmdManagement As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cmdNCIUsers As Button
    Friend WithEvents lstNCIUsers As ComboBox
    Friend WithEvents grpReserve As GroupBox
    Friend WithEvents SPBusy As DivaArchiveView.SpinningProgress
    Friend WithEvents txtLoc As TextBox
    Friend WithEvents txtDesc As TextBox
    Friend WithEvents txtSerial As TextBox
End Class
