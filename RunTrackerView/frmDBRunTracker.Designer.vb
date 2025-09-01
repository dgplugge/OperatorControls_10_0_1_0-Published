<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDBRunTracker
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lstNCIUsers = New System.Windows.Forms.ComboBox()
        Me.grpNew = New System.Windows.Forms.GroupBox()
        Me.grpReserve = New System.Windows.Forms.GroupBox()
        Me.txtLoc = New System.Windows.Forms.TextBox()
        Me.txtDesc = New System.Windows.Forms.TextBox()
        Me.txtSerial = New System.Windows.Forms.TextBox()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.lstUnlogged = New System.Windows.Forms.ListBox()
        Me.lstMachine = New System.Windows.Forms.ListBox()
        Me.cmdRemoveReserve = New System.Windows.Forms.Button()
        Me.lstReserveDates = New System.Windows.Forms.ListBox()
        Me.lstReserved = New System.Windows.Forms.ListBox()
        Me.txtLockedRxxxxx = New System.Windows.Forms.Label()
        Me.lblLock = New System.Windows.Forms.Label()
        Me.lstMachines = New System.Windows.Forms.ComboBox()
        Me.cmdReserve = New System.Windows.Forms.Button()
        Me.txtNextRxxxxx = New System.Windows.Forms.TextBox()
        Me.lstRealUserRuns = New System.Windows.Forms.ListBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.cmdRecordAll = New System.Windows.Forms.Button()
        Me.cmdScanFcsUser = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtLastRunName = New System.Windows.Forms.TextBox()
        Me.txtLastRxxxxx = New System.Windows.Forms.TextBox()
        Me.lstAllRxxxxx = New System.Windows.Forms.ComboBox()
        Me.cmdManagement = New System.Windows.Forms.Button()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.GroupBox2.SuspendLayout()
        Me.grpNew.SuspendLayout()
        Me.grpReserve.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstNCIUsers)
        Me.GroupBox2.Location = New System.Drawing.Point(10, 11)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(222, 50)
        Me.GroupBox2.TabIndex = 17
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "NCI Users"
        '
        'lstNCIUsers
        '
        Me.lstNCIUsers.FormattingEnabled = True
        Me.lstNCIUsers.Location = New System.Drawing.Point(6, 19)
        Me.lstNCIUsers.Name = "lstNCIUsers"
        Me.lstNCIUsers.Size = New System.Drawing.Size(210, 21)
        Me.lstNCIUsers.TabIndex = 2
        '
        'grpNew
        '
        Me.grpNew.Controls.Add(Me.grpReserve)
        Me.grpNew.Controls.Add(Me.lstRealUserRuns)
        Me.grpNew.Controls.Add(Me.GroupBox5)
        Me.grpNew.Location = New System.Drawing.Point(10, 67)
        Me.grpNew.Name = "grpNew"
        Me.grpNew.Size = New System.Drawing.Size(423, 554)
        Me.grpNew.TabIndex = 21
        Me.grpNew.TabStop = False
        Me.grpNew.Text = "Database"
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
        Me.grpReserve.Controls.Add(Me.txtLockedRxxxxx)
        Me.grpReserve.Controls.Add(Me.lblLock)
        Me.grpReserve.Controls.Add(Me.lstMachines)
        Me.grpReserve.Controls.Add(Me.cmdReserve)
        Me.grpReserve.Controls.Add(Me.txtNextRxxxxx)
        Me.grpReserve.Location = New System.Drawing.Point(6, 121)
        Me.grpReserve.Name = "grpReserve"
        Me.grpReserve.Size = New System.Drawing.Size(406, 322)
        Me.grpReserve.TabIndex = 25
        Me.grpReserve.TabStop = False
        Me.grpReserve.Text = "Reserver"
        '
        'txtLoc
        '
        Me.txtLoc.Location = New System.Drawing.Point(263, 48)
        Me.txtLoc.Name = "txtLoc"
        Me.txtLoc.Size = New System.Drawing.Size(121, 20)
        Me.txtLoc.TabIndex = 29
        '
        'txtDesc
        '
        Me.txtDesc.Location = New System.Drawing.Point(136, 48)
        Me.txtDesc.Name = "txtDesc"
        Me.txtDesc.Size = New System.Drawing.Size(121, 20)
        Me.txtDesc.TabIndex = 28
        '
        'txtSerial
        '
        Me.txtSerial.Location = New System.Drawing.Point(9, 48)
        Me.txtSerial.Name = "txtSerial"
        Me.txtSerial.Size = New System.Drawing.Size(121, 20)
        Me.txtSerial.TabIndex = 27
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(9, 291)
        Me.txtStatus.Margin = New System.Windows.Forms.Padding(2)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(392, 20)
        Me.txtStatus.TabIndex = 23
        '
        'lstUnlogged
        '
        Me.lstUnlogged.FormattingEnabled = True
        Me.lstUnlogged.Location = New System.Drawing.Point(9, 231)
        Me.lstUnlogged.Name = "lstUnlogged"
        Me.lstUnlogged.Size = New System.Drawing.Size(106, 56)
        Me.lstUnlogged.TabIndex = 22
        '
        'lstMachine
        '
        Me.lstMachine.FormattingEnabled = True
        Me.lstMachine.Location = New System.Drawing.Point(122, 104)
        Me.lstMachine.Name = "lstMachine"
        Me.lstMachine.Size = New System.Drawing.Size(145, 121)
        Me.lstMachine.TabIndex = 21
        '
        'cmdRemoveReserve
        '
        Me.cmdRemoveReserve.Location = New System.Drawing.Point(9, 77)
        Me.cmdRemoveReserve.Name = "cmdRemoveReserve"
        Me.cmdRemoveReserve.Size = New System.Drawing.Size(122, 23)
        Me.cmdRemoveReserve.TabIndex = 20
        Me.cmdRemoveReserve.Text = "Remove Reserve"
        Me.cmdRemoveReserve.UseVisualStyleBackColor = True
        '
        'lstReserveDates
        '
        Me.lstReserveDates.FormattingEnabled = True
        Me.lstReserveDates.Location = New System.Drawing.Point(272, 104)
        Me.lstReserveDates.Name = "lstReserveDates"
        Me.lstReserveDates.Size = New System.Drawing.Size(116, 121)
        Me.lstReserveDates.TabIndex = 19
        '
        'lstReserved
        '
        Me.lstReserved.FormattingEnabled = True
        Me.lstReserved.Location = New System.Drawing.Point(9, 104)
        Me.lstReserved.Name = "lstReserved"
        Me.lstReserved.Size = New System.Drawing.Size(106, 121)
        Me.lstReserved.TabIndex = 18
        '
        'txtLockedRxxxxx
        '
        Me.txtLockedRxxxxx.AutoSize = True
        Me.txtLockedRxxxxx.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLockedRxxxxx.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txtLockedRxxxxx.Location = New System.Drawing.Point(297, 23)
        Me.txtLockedRxxxxx.Name = "txtLockedRxxxxx"
        Me.txtLockedRxxxxx.Size = New System.Drawing.Size(64, 17)
        Me.txtLockedRxxxxx.TabIndex = 17
        Me.txtLockedRxxxxx.Text = "R00000"
        '
        'lblLock
        '
        Me.lblLock.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblLock.Location = New System.Drawing.Point(272, 77)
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
        Me.cmdReserve.Location = New System.Drawing.Point(142, 77)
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
        'lstRealUserRuns
        '
        Me.lstRealUserRuns.FormattingEnabled = True
        Me.lstRealUserRuns.Location = New System.Drawing.Point(15, 449)
        Me.lstRealUserRuns.Name = "lstRealUserRuns"
        Me.lstRealUserRuns.Size = New System.Drawing.Size(392, 95)
        Me.lstRealUserRuns.TabIndex = 22
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.cmdRecordAll)
        Me.GroupBox5.Controls.Add(Me.cmdScanFcsUser)
        Me.GroupBox5.Controls.Add(Me.Label4)
        Me.GroupBox5.Controls.Add(Me.txtLastRunName)
        Me.GroupBox5.Controls.Add(Me.txtLastRxxxxx)
        Me.GroupBox5.Controls.Add(Me.lstAllRxxxxx)
        Me.GroupBox5.Location = New System.Drawing.Point(8, 19)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(409, 96)
        Me.GroupBox5.TabIndex = 24
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Fcs Watch Log"
        '
        'cmdRecordAll
        '
        Me.cmdRecordAll.Location = New System.Drawing.Point(138, 67)
        Me.cmdRecordAll.Name = "cmdRecordAll"
        Me.cmdRecordAll.Size = New System.Drawing.Size(118, 23)
        Me.cmdRecordAll.TabIndex = 22
        Me.cmdRecordAll.Text = "Record All"
        Me.cmdRecordAll.UseVisualStyleBackColor = True
        '
        'cmdScanFcsUser
        '
        Me.cmdScanFcsUser.Location = New System.Drawing.Point(8, 67)
        Me.cmdScanFcsUser.Name = "cmdScanFcsUser"
        Me.cmdScanFcsUser.Size = New System.Drawing.Size(124, 23)
        Me.cmdScanFcsUser.TabIndex = 21
        Me.cmdScanFcsUser.Text = "Scan Fcs User"
        Me.cmdScanFcsUser.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.Location = New System.Drawing.Point(16, 16)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(65, 21)
        Me.Label4.TabIndex = 20
        Me.Label4.Text = "Last Run"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtLastRunName
        '
        Me.txtLastRunName.Location = New System.Drawing.Point(86, 42)
        Me.txtLastRunName.Name = "txtLastRunName"
        Me.txtLastRunName.Size = New System.Drawing.Size(314, 20)
        Me.txtLastRunName.TabIndex = 20
        '
        'txtLastRxxxxx
        '
        Me.txtLastRxxxxx.Location = New System.Drawing.Point(86, 17)
        Me.txtLastRxxxxx.Name = "txtLastRxxxxx"
        Me.txtLastRxxxxx.Size = New System.Drawing.Size(100, 20)
        Me.txtLastRxxxxx.TabIndex = 10
        '
        'lstAllRxxxxx
        '
        Me.lstAllRxxxxx.FormattingEnabled = True
        Me.lstAllRxxxxx.Location = New System.Drawing.Point(8, 42)
        Me.lstAllRxxxxx.Name = "lstAllRxxxxx"
        Me.lstAllRxxxxx.Size = New System.Drawing.Size(73, 21)
        Me.lstAllRxxxxx.TabIndex = 13
        '
        'cmdManagement
        '
        Me.cmdManagement.Location = New System.Drawing.Point(243, 30)
        Me.cmdManagement.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdManagement.Name = "cmdManagement"
        Me.cmdManagement.Size = New System.Drawing.Size(174, 19)
        Me.cmdManagement.TabIndex = 22
        Me.cmdManagement.Text = "Settings"
        Me.cmdManagement.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(361, 626)
        Me.cmdClose.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(56, 19)
        Me.cmdClose.TabIndex = 22
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'frmDBRunTracker
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.SkyBlue
        Me.ClientSize = New System.Drawing.Size(441, 650)
        Me.Controls.Add(Me.cmdManagement)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.grpNew)
        Me.Controls.Add(Me.GroupBox2)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "frmDBRunTracker"
        Me.Text = "DB Run Tracker"
        Me.GroupBox2.ResumeLayout(False)
        Me.grpNew.ResumeLayout(False)
        Me.grpReserve.ResumeLayout(False)
        Me.grpReserve.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lstNCIUsers As ComboBox
    Friend WithEvents grpNew As GroupBox
    Friend WithEvents cmdManagement As Button
    Friend WithEvents cmdClose As Button
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents cmdScanFcsUser As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents txtLastRunName As TextBox
    Friend WithEvents txtLastRxxxxx As TextBox
    Friend WithEvents lstAllRxxxxx As ComboBox
    Friend WithEvents lstRealUserRuns As ListBox
    Friend WithEvents cmdRecordAll As Button
    Friend WithEvents grpReserve As GroupBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents lstUnlogged As ListBox
    Friend WithEvents lstMachine As ListBox
    Friend WithEvents cmdRemoveReserve As Button
    Friend WithEvents lstReserveDates As ListBox
    Friend WithEvents lstReserved As ListBox
    Friend WithEvents txtLockedRxxxxx As Label
    Friend WithEvents lblLock As Label
    Friend WithEvents lstMachines As ComboBox
    Friend WithEvents cmdReserve As Button
    Friend WithEvents txtNextRxxxxx As TextBox
    Friend WithEvents txtLoc As TextBox
    Friend WithEvents txtDesc As TextBox
    Friend WithEvents txtSerial As TextBox
End Class
