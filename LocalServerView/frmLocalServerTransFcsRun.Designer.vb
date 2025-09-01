<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLocalServerTransFcsRun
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
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lstRemoteServer = New System.Windows.Forms.ComboBox()
        Me.lstNIHUsers = New System.Windows.Forms.ComboBox()
        Me.NudBlockSize = New System.Windows.Forms.NumericUpDown()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.lstRemoteRoot = New System.Windows.Forms.ComboBox()
        Me.lstTransfer = New System.Windows.Forms.ComboBox()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.NudBlockSize, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lstTransfer)
        Me.GroupBox1.Controls.Add(Me.NudBlockSize)
        Me.GroupBox1.Controls.Add(Me.lstNIHUsers)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 100)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Local Data"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lstRemoteRoot)
        Me.GroupBox2.Controls.Add(Me.lstRemoteServer)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 168)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(776, 100)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Remote Server Location"
        '
        'lstRemoteServer
        '
        Me.lstRemoteServer.FormattingEnabled = True
        Me.lstRemoteServer.Location = New System.Drawing.Point(6, 19)
        Me.lstRemoteServer.Name = "lstRemoteServer"
        Me.lstRemoteServer.Size = New System.Drawing.Size(281, 21)
        Me.lstRemoteServer.TabIndex = 0
        '
        'lstNIHUsers
        '
        Me.lstNIHUsers.FormattingEnabled = True
        Me.lstNIHUsers.Location = New System.Drawing.Point(6, 19)
        Me.lstNIHUsers.Name = "lstNIHUsers"
        Me.lstNIHUsers.Size = New System.Drawing.Size(172, 21)
        Me.lstNIHUsers.TabIndex = 1
        '
        'NudBlockSize
        '
        Me.NudBlockSize.Location = New System.Drawing.Point(184, 19)
        Me.NudBlockSize.Name = "NudBlockSize"
        Me.NudBlockSize.Size = New System.Drawing.Size(120, 20)
        Me.NudBlockSize.TabIndex = 2
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(713, 303)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 2
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'lstRemoteRoot
        '
        Me.lstRemoteRoot.FormattingEnabled = True
        Me.lstRemoteRoot.Location = New System.Drawing.Point(6, 46)
        Me.lstRemoteRoot.Name = "lstRemoteRoot"
        Me.lstRemoteRoot.Size = New System.Drawing.Size(281, 21)
        Me.lstRemoteRoot.TabIndex = 1
        '
        'lstTransfer
        '
        Me.lstTransfer.FormattingEnabled = True
        Me.lstTransfer.Location = New System.Drawing.Point(6, 46)
        Me.lstTransfer.Name = "lstTransfer"
        Me.lstTransfer.Size = New System.Drawing.Size(764, 21)
        Me.lstTransfer.TabIndex = 3
        '
        'frmLocalServerTransFcsRun
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.MistyRose
        Me.ClientSize = New System.Drawing.Size(800, 338)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmLocalServerTransFcsRun"
        Me.Text = "Local Server Transfer Fcs Run"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.NudBlockSize, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lstTransfer As ComboBox
    Friend WithEvents NudBlockSize As NumericUpDown
    Friend WithEvents lstNIHUsers As ComboBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lstRemoteRoot As ComboBox
    Friend WithEvents lstRemoteServer As ComboBox
    Friend WithEvents cmdClose As Button
End Class
