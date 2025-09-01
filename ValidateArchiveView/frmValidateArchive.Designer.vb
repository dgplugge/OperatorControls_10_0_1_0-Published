<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmValidateArchive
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
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.cmdSync = New System.Windows.Forms.Button()
        Me.txtIsilonServer = New System.Windows.Forms.TextBox()
        Me.txtFlowServer = New System.Windows.Forms.TextBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lstDates = New System.Windows.Forms.ComboBox()
        Me.lstRuns = New System.Windows.Forms.ComboBox()
        Me.lstNIHUsers = New System.Windows.Forms.ComboBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.lstReporting = New System.Windows.Forms.ListBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtStatus)
        Me.GroupBox1.Controls.Add(Me.cmdSync)
        Me.GroupBox1.Controls.Add(Me.txtIsilonServer)
        Me.GroupBox1.Controls.Add(Me.txtFlowServer)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 110)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Server Location"
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(116, 73)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(654, 20)
        Me.txtStatus.TabIndex = 6
        '
        'cmdSync
        '
        Me.cmdSync.Location = New System.Drawing.Point(6, 71)
        Me.cmdSync.Name = "cmdSync"
        Me.cmdSync.Size = New System.Drawing.Size(104, 23)
        Me.cmdSync.TabIndex = 5
        Me.cmdSync.Text = "Synch"
        Me.cmdSync.UseVisualStyleBackColor = True
        '
        'txtIsilonServer
        '
        Me.txtIsilonServer.Location = New System.Drawing.Point(6, 45)
        Me.txtIsilonServer.Name = "txtIsilonServer"
        Me.txtIsilonServer.Size = New System.Drawing.Size(764, 20)
        Me.txtIsilonServer.TabIndex = 4
        '
        'txtFlowServer
        '
        Me.txtFlowServer.Location = New System.Drawing.Point(6, 19)
        Me.txtFlowServer.Name = "txtFlowServer"
        Me.txtFlowServer.Size = New System.Drawing.Size(764, 20)
        Me.txtFlowServer.TabIndex = 3
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(707, 160)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 1
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstDates)
        Me.GroupBox2.Controls.Add(Me.lstRuns)
        Me.GroupBox2.Controls.Add(Me.lstNIHUsers)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 128)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(398, 55)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Experiment"
        '
        'lstDates
        '
        Me.lstDates.FormattingEnabled = True
        Me.lstDates.Location = New System.Drawing.Point(270, 19)
        Me.lstDates.Name = "lstDates"
        Me.lstDates.Size = New System.Drawing.Size(121, 21)
        Me.lstDates.TabIndex = 2
        '
        'lstRuns
        '
        Me.lstRuns.FormattingEnabled = True
        Me.lstRuns.Location = New System.Drawing.Point(143, 19)
        Me.lstRuns.Name = "lstRuns"
        Me.lstRuns.Size = New System.Drawing.Size(121, 21)
        Me.lstRuns.TabIndex = 1
        '
        'lstNIHUsers
        '
        Me.lstNIHUsers.FormattingEnabled = True
        Me.lstNIHUsers.Location = New System.Drawing.Point(6, 19)
        Me.lstNIHUsers.Name = "lstNIHUsers"
        Me.lstNIHUsers.Size = New System.Drawing.Size(131, 21)
        Me.lstNIHUsers.TabIndex = 0
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.lstReporting)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 189)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(776, 109)
        Me.GroupBox3.TabIndex = 3
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Reporting"
        '
        'lstReporting
        '
        Me.lstReporting.FormattingEnabled = True
        Me.lstReporting.Location = New System.Drawing.Point(6, 19)
        Me.lstReporting.Name = "lstReporting"
        Me.lstReporting.Size = New System.Drawing.Size(764, 82)
        Me.lstReporting.TabIndex = 4
        '
        'frmValidateArchive
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PapayaWhip
        Me.ClientSize = New System.Drawing.Size(800, 307)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmValidateArchive"
        Me.Text = "Validate Archive"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lstDates As ComboBox
    Friend WithEvents lstRuns As ComboBox
    Friend WithEvents lstNIHUsers As ComboBox
    Friend WithEvents cmdSync As Button
    Friend WithEvents txtIsilonServer As TextBox
    Friend WithEvents txtFlowServer As TextBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents lstReporting As ListBox
End Class
