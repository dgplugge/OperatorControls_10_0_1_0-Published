<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminHub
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
        Me.cmdServers = New System.Windows.Forms.Button()
        Me.cmdAppointments = New System.Windows.Forms.Button()
        Me.cmdUsers = New System.Windows.Forms.Button()
        Me.cmdIsilonRestore = New System.Windows.Forms.Button()
        Me.cmdIsilonArchive = New System.Windows.Forms.Button()
        Me.cmdDivaArchive = New System.Windows.Forms.Button()
        Me.cmdFcsUpload = New System.Windows.Forms.Button()
        Me.cmdRunTracker = New System.Windows.Forms.Button()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.cmdChecksums = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdChecksums)
        Me.GroupBox1.Controls.Add(Me.cmdServers)
        Me.GroupBox1.Controls.Add(Me.cmdAppointments)
        Me.GroupBox1.Controls.Add(Me.cmdUsers)
        Me.GroupBox1.Controls.Add(Me.cmdIsilonRestore)
        Me.GroupBox1.Controls.Add(Me.cmdIsilonArchive)
        Me.GroupBox1.Controls.Add(Me.cmdDivaArchive)
        Me.GroupBox1.Controls.Add(Me.cmdFcsUpload)
        Me.GroupBox1.Controls.Add(Me.cmdRunTracker)
        Me.GroupBox1.Location = New System.Drawing.Point(11, 11)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
        Me.GroupBox1.Size = New System.Drawing.Size(141, 331)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Controls"
        '
        'cmdServers
        '
        Me.cmdServers.Location = New System.Drawing.Point(6, 261)
        Me.cmdServers.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdServers.Name = "cmdServers"
        Me.cmdServers.Size = New System.Drawing.Size(131, 26)
        Me.cmdServers.TabIndex = 12
        Me.cmdServers.Text = "Servers"
        Me.cmdServers.UseVisualStyleBackColor = True
        '
        'cmdAppointments
        '
        Me.cmdAppointments.Location = New System.Drawing.Point(4, 121)
        Me.cmdAppointments.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdAppointments.Name = "cmdAppointments"
        Me.cmdAppointments.Size = New System.Drawing.Size(131, 26)
        Me.cmdAppointments.TabIndex = 11
        Me.cmdAppointments.Text = "Schedule"
        Me.cmdAppointments.UseVisualStyleBackColor = True
        '
        'cmdUsers
        '
        Me.cmdUsers.Location = New System.Drawing.Point(6, 226)
        Me.cmdUsers.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdUsers.Name = "cmdUsers"
        Me.cmdUsers.Size = New System.Drawing.Size(131, 26)
        Me.cmdUsers.TabIndex = 10
        Me.cmdUsers.Text = "Users"
        Me.cmdUsers.UseVisualStyleBackColor = True
        '
        'cmdIsilonRestore
        '
        Me.cmdIsilonRestore.Location = New System.Drawing.Point(4, 191)
        Me.cmdIsilonRestore.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdIsilonRestore.Name = "cmdIsilonRestore"
        Me.cmdIsilonRestore.Size = New System.Drawing.Size(131, 26)
        Me.cmdIsilonRestore.TabIndex = 9
        Me.cmdIsilonRestore.Text = "Database"
        Me.cmdIsilonRestore.UseVisualStyleBackColor = True
        '
        'cmdIsilonArchive
        '
        Me.cmdIsilonArchive.Location = New System.Drawing.Point(4, 156)
        Me.cmdIsilonArchive.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdIsilonArchive.Name = "cmdIsilonArchive"
        Me.cmdIsilonArchive.Size = New System.Drawing.Size(131, 26)
        Me.cmdIsilonArchive.TabIndex = 8
        Me.cmdIsilonArchive.Text = "Isilon"
        Me.cmdIsilonArchive.UseVisualStyleBackColor = True
        '
        'cmdDivaArchive
        '
        Me.cmdDivaArchive.Location = New System.Drawing.Point(4, 86)
        Me.cmdDivaArchive.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdDivaArchive.Name = "cmdDivaArchive"
        Me.cmdDivaArchive.Size = New System.Drawing.Size(131, 26)
        Me.cmdDivaArchive.TabIndex = 4
        Me.cmdDivaArchive.Text = "Diva Config"
        Me.cmdDivaArchive.UseVisualStyleBackColor = True
        '
        'cmdFcsUpload
        '
        Me.cmdFcsUpload.Location = New System.Drawing.Point(4, 51)
        Me.cmdFcsUpload.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdFcsUpload.Name = "cmdFcsUpload"
        Me.cmdFcsUpload.Size = New System.Drawing.Size(131, 26)
        Me.cmdFcsUpload.TabIndex = 3
        Me.cmdFcsUpload.Text = "FCS Config"
        Me.cmdFcsUpload.UseVisualStyleBackColor = True
        '
        'cmdRunTracker
        '
        Me.cmdRunTracker.Location = New System.Drawing.Point(4, 16)
        Me.cmdRunTracker.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdRunTracker.Name = "cmdRunTracker"
        Me.cmdRunTracker.Size = New System.Drawing.Size(131, 26)
        Me.cmdRunTracker.TabIndex = 2
        Me.cmdRunTracker.Text = "Tracker Config"
        Me.cmdRunTracker.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(53, 378)
        Me.cmdClose.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(93, 26)
        Me.cmdClose.TabIndex = 3
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'cmdChecksums
        '
        Me.cmdChecksums.Location = New System.Drawing.Point(6, 295)
        Me.cmdChecksums.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdChecksums.Name = "cmdChecksums"
        Me.cmdChecksums.Size = New System.Drawing.Size(131, 26)
        Me.cmdChecksums.TabIndex = 13
        Me.cmdChecksums.Text = "Checksums"
        Me.cmdChecksums.UseVisualStyleBackColor = True
        '
        'frmAdminHub
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PaleGreen
        Me.ClientSize = New System.Drawing.Size(167, 415)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cmdClose)
        Me.Name = "frmAdminHub"
        Me.Text = "Admin Hub"
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmdIsilonRestore As Button
    Friend WithEvents cmdIsilonArchive As Button
    Friend WithEvents cmdDivaArchive As Button
    Friend WithEvents cmdFcsUpload As Button
    Friend WithEvents cmdRunTracker As Button
    Friend WithEvents cmdClose As Button
    Friend WithEvents cmdUsers As Button
    Friend WithEvents cmdAppointments As Button
    Friend WithEvents cmdServers As Button
    Friend WithEvents cmdChecksums As Button
End Class
