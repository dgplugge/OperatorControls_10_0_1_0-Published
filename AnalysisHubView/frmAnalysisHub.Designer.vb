<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAnalysisHub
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
        Me.cmdCropper = New System.Windows.Forms.Button()
        Me.cmdProtocolEditor = New System.Windows.Forms.Button()
        Me.cmdFlowControl = New System.Windows.Forms.Button()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdDataDownload = New System.Windows.Forms.Button()
        Me.cmdDataSync = New System.Windows.Forms.Button()
        Me.cmdWorkSync = New System.Windows.Forms.Button()
        Me.cmdEnvironment = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdCropper)
        Me.GroupBox1.Controls.Add(Me.cmdProtocolEditor)
        Me.GroupBox1.Controls.Add(Me.cmdFlowControl)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 8)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox1.Size = New System.Drawing.Size(141, 125)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Applications"
        '
        'cmdCropper
        '
        Me.cmdCropper.Enabled = False
        Me.cmdCropper.Location = New System.Drawing.Point(4, 91)
        Me.cmdCropper.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cmdCropper.Name = "cmdCropper"
        Me.cmdCropper.Size = New System.Drawing.Size(131, 26)
        Me.cmdCropper.TabIndex = 4
        Me.cmdCropper.Text = "Cropper"
        Me.cmdCropper.UseVisualStyleBackColor = True
        '
        'cmdProtocolEditor
        '
        Me.cmdProtocolEditor.Location = New System.Drawing.Point(4, 53)
        Me.cmdProtocolEditor.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cmdProtocolEditor.Name = "cmdProtocolEditor"
        Me.cmdProtocolEditor.Size = New System.Drawing.Size(131, 26)
        Me.cmdProtocolEditor.TabIndex = 3
        Me.cmdProtocolEditor.Text = "Protocol Editor"
        Me.cmdProtocolEditor.UseVisualStyleBackColor = True
        '
        'cmdFlowControl
        '
        Me.cmdFlowControl.Enabled = False
        Me.cmdFlowControl.Location = New System.Drawing.Point(4, 16)
        Me.cmdFlowControl.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cmdFlowControl.Name = "cmdFlowControl"
        Me.cmdFlowControl.Size = New System.Drawing.Size(131, 26)
        Me.cmdFlowControl.TabIndex = 2
        Me.cmdFlowControl.Text = "Flow Control"
        Me.cmdFlowControl.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(205, 210)
        Me.cmdClose.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(93, 26)
        Me.cmdClose.TabIndex = 3
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmdDataDownload)
        Me.GroupBox2.Controls.Add(Me.cmdDataSync)
        Me.GroupBox2.Controls.Add(Me.cmdWorkSync)
        Me.GroupBox2.Controls.Add(Me.cmdEnvironment)
        Me.GroupBox2.Location = New System.Drawing.Point(163, 8)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.GroupBox2.Size = New System.Drawing.Size(141, 163)
        Me.GroupBox2.TabIndex = 5
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Controls"
        '
        'cmdDataDownload
        '
        Me.cmdDataDownload.Enabled = False
        Me.cmdDataDownload.Location = New System.Drawing.Point(4, 128)
        Me.cmdDataDownload.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cmdDataDownload.Name = "cmdDataDownload"
        Me.cmdDataDownload.Size = New System.Drawing.Size(131, 26)
        Me.cmdDataDownload.TabIndex = 5
        Me.cmdDataDownload.Text = "Data Download"
        Me.cmdDataDownload.UseVisualStyleBackColor = True
        '
        'cmdDataSync
        '
        Me.cmdDataSync.Enabled = False
        Me.cmdDataSync.Location = New System.Drawing.Point(4, 91)
        Me.cmdDataSync.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cmdDataSync.Name = "cmdDataSync"
        Me.cmdDataSync.Size = New System.Drawing.Size(131, 26)
        Me.cmdDataSync.TabIndex = 4
        Me.cmdDataSync.Text = "Data Sync"
        Me.cmdDataSync.UseVisualStyleBackColor = True
        '
        'cmdWorkSync
        '
        Me.cmdWorkSync.Enabled = False
        Me.cmdWorkSync.Location = New System.Drawing.Point(4, 53)
        Me.cmdWorkSync.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cmdWorkSync.Name = "cmdWorkSync"
        Me.cmdWorkSync.Size = New System.Drawing.Size(131, 26)
        Me.cmdWorkSync.TabIndex = 3
        Me.cmdWorkSync.Text = "Work Sync"
        Me.cmdWorkSync.UseVisualStyleBackColor = True
        '
        'cmdEnvironment
        '
        Me.cmdEnvironment.Enabled = False
        Me.cmdEnvironment.Location = New System.Drawing.Point(4, 16)
        Me.cmdEnvironment.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cmdEnvironment.Name = "cmdEnvironment"
        Me.cmdEnvironment.Size = New System.Drawing.Size(131, 26)
        Me.cmdEnvironment.TabIndex = 2
        Me.cmdEnvironment.Text = "Environment"
        Me.cmdEnvironment.UseVisualStyleBackColor = True
        '
        'frmAnalysisHub
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(316, 245)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cmdClose)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "frmAnalysisHub"
        Me.Text = "Form1"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmdCropper As Button
    Friend WithEvents cmdProtocolEditor As Button
    Friend WithEvents cmdFlowControl As Button
    Friend WithEvents cmdClose As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cmdDataSync As Button
    Friend WithEvents cmdWorkSync As Button
    Friend WithEvents cmdEnvironment As Button
    Friend WithEvents cmdDataDownload As Button
End Class
