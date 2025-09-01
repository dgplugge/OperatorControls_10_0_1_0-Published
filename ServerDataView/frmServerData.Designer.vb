<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmServerData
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
        Me.lstSourceList = New System.Windows.Forms.ListBox()
        Me.cmdScanRoot = New System.Windows.Forms.Button()
        Me.txtSource = New System.Windows.Forms.TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdScanServer = New System.Windows.Forms.Button()
        Me.txtDivaSource = New System.Windows.Forms.TextBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.txtSubPath = New System.Windows.Forms.TextBox()
        Me.lstEmpty = New System.Windows.Forms.ListBox()
        Me.lstExisting = New System.Windows.Forms.ListBox()
        Me.cmdVerify = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lstSourceList)
        Me.GroupBox1.Controls.Add(Me.cmdScanRoot)
        Me.GroupBox1.Controls.Add(Me.txtSource)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 243)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Source Experiments"
        '
        'lstSourceList
        '
        Me.lstSourceList.FormattingEnabled = True
        Me.lstSourceList.Location = New System.Drawing.Point(6, 74)
        Me.lstSourceList.Name = "lstSourceList"
        Me.lstSourceList.Size = New System.Drawing.Size(765, 147)
        Me.lstSourceList.TabIndex = 4
        '
        'cmdScanRoot
        '
        Me.cmdScanRoot.Location = New System.Drawing.Point(6, 45)
        Me.cmdScanRoot.Name = "cmdScanRoot"
        Me.cmdScanRoot.Size = New System.Drawing.Size(75, 23)
        Me.cmdScanRoot.TabIndex = 3
        Me.cmdScanRoot.Text = "Scan"
        Me.cmdScanRoot.UseVisualStyleBackColor = True
        '
        'txtSource
        '
        Me.txtSource.Location = New System.Drawing.Point(6, 19)
        Me.txtSource.Name = "txtSource"
        Me.txtSource.Size = New System.Drawing.Size(765, 20)
        Me.txtSource.TabIndex = 3
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmdVerify)
        Me.GroupBox2.Controls.Add(Me.lstExisting)
        Me.GroupBox2.Controls.Add(Me.lstEmpty)
        Me.GroupBox2.Controls.Add(Me.txtSubPath)
        Me.GroupBox2.Controls.Add(Me.cmdScanServer)
        Me.GroupBox2.Controls.Add(Me.txtDivaSource)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 270)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(776, 243)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Server Experiments"
        '
        'cmdScanServer
        '
        Me.cmdScanServer.Location = New System.Drawing.Point(5, 71)
        Me.cmdScanServer.Name = "cmdScanServer"
        Me.cmdScanServer.Size = New System.Drawing.Size(75, 23)
        Me.cmdScanServer.TabIndex = 3
        Me.cmdScanServer.Text = "Scan"
        Me.cmdScanServer.UseVisualStyleBackColor = True
        '
        'txtDivaSource
        '
        Me.txtDivaSource.Location = New System.Drawing.Point(6, 19)
        Me.txtDivaSource.Name = "txtDivaSource"
        Me.txtDivaSource.Size = New System.Drawing.Size(765, 20)
        Me.txtDivaSource.TabIndex = 4
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(713, 517)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 2
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'txtSubPath
        '
        Me.txtSubPath.Location = New System.Drawing.Point(5, 45)
        Me.txtSubPath.Name = "txtSubPath"
        Me.txtSubPath.Size = New System.Drawing.Size(765, 20)
        Me.txtSubPath.TabIndex = 5
        '
        'lstEmpty
        '
        Me.lstEmpty.FormattingEnabled = True
        Me.lstEmpty.Location = New System.Drawing.Point(6, 100)
        Me.lstEmpty.Name = "lstEmpty"
        Me.lstEmpty.Size = New System.Drawing.Size(764, 56)
        Me.lstEmpty.TabIndex = 6
        '
        'lstExisting
        '
        Me.lstExisting.FormattingEnabled = True
        Me.lstExisting.Location = New System.Drawing.Point(7, 171)
        Me.lstExisting.Name = "lstExisting"
        Me.lstExisting.Size = New System.Drawing.Size(764, 56)
        Me.lstExisting.TabIndex = 7
        '
        'cmdVerify
        '
        Me.cmdVerify.Location = New System.Drawing.Point(86, 71)
        Me.cmdVerify.Name = "cmdVerify"
        Me.cmdVerify.Size = New System.Drawing.Size(75, 23)
        Me.cmdVerify.TabIndex = 8
        Me.cmdVerify.Text = "Verify"
        Me.cmdVerify.UseVisualStyleBackColor = True
        '
        'frmServerData
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(800, 540)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmServerData"
        Me.Text = "Server Data"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents txtSource As TextBox
    Friend WithEvents cmdScanRoot As Button
    Friend WithEvents lstSourceList As ListBox
    Friend WithEvents txtDivaSource As TextBox
    Friend WithEvents cmdScanServer As Button
    Friend WithEvents txtSubPath As TextBox
    Friend WithEvents lstExisting As ListBox
    Friend WithEvents lstEmpty As ListBox
    Friend WithEvents cmdVerify As Button
End Class
