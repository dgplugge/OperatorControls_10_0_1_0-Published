<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmServerShareManage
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
        Me.cmdDeleteLocal = New System.Windows.Forms.Button()
        Me.cmdOpenLocal = New System.Windows.Forms.Button()
        Me.lstLocalConfig = New System.Windows.Forms.ComboBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmdServerDelete = New System.Windows.Forms.Button()
        Me.cmdServerOpen = New System.Windows.Forms.Button()
        Me.lstServerConfigList = New System.Windows.Forms.ComboBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdDeleteLocal)
        Me.GroupBox1.Controls.Add(Me.cmdOpenLocal)
        Me.GroupBox1.Controls.Add(Me.lstLocalConfig)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(453, 415)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Local Config"
        '
        'cmdDeleteLocal
        '
        Me.cmdDeleteLocal.Location = New System.Drawing.Point(112, 78)
        Me.cmdDeleteLocal.Name = "cmdDeleteLocal"
        Me.cmdDeleteLocal.Size = New System.Drawing.Size(90, 37)
        Me.cmdDeleteLocal.TabIndex = 2
        Me.cmdDeleteLocal.Text = "Delete"
        Me.cmdDeleteLocal.UseVisualStyleBackColor = True
        '
        'cmdOpenLocal
        '
        Me.cmdOpenLocal.Location = New System.Drawing.Point(16, 78)
        Me.cmdOpenLocal.Name = "cmdOpenLocal"
        Me.cmdOpenLocal.Size = New System.Drawing.Size(90, 37)
        Me.cmdOpenLocal.TabIndex = 1
        Me.cmdOpenLocal.Text = "Open"
        Me.cmdOpenLocal.UseVisualStyleBackColor = True
        '
        'lstLocalConfig
        '
        Me.lstLocalConfig.FormattingEnabled = True
        Me.lstLocalConfig.Location = New System.Drawing.Point(16, 35)
        Me.lstLocalConfig.Name = "lstLocalConfig"
        Me.lstLocalConfig.Size = New System.Drawing.Size(423, 28)
        Me.lstLocalConfig.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmdServerDelete)
        Me.GroupBox2.Controls.Add(Me.cmdServerOpen)
        Me.GroupBox2.Controls.Add(Me.lstServerConfigList)
        Me.GroupBox2.Location = New System.Drawing.Point(480, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(453, 415)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Server Config"
        '
        'cmdServerDelete
        '
        Me.cmdServerDelete.Location = New System.Drawing.Point(112, 78)
        Me.cmdServerDelete.Name = "cmdServerDelete"
        Me.cmdServerDelete.Size = New System.Drawing.Size(90, 37)
        Me.cmdServerDelete.TabIndex = 2
        Me.cmdServerDelete.Text = "Delete"
        Me.cmdServerDelete.UseVisualStyleBackColor = True
        '
        'cmdServerOpen
        '
        Me.cmdServerOpen.Location = New System.Drawing.Point(16, 78)
        Me.cmdServerOpen.Name = "cmdServerOpen"
        Me.cmdServerOpen.Size = New System.Drawing.Size(90, 37)
        Me.cmdServerOpen.TabIndex = 1
        Me.cmdServerOpen.Text = "Open"
        Me.cmdServerOpen.UseVisualStyleBackColor = True
        '
        'lstServerConfigList
        '
        Me.lstServerConfigList.FormattingEnabled = True
        Me.lstServerConfigList.Location = New System.Drawing.Point(16, 35)
        Me.lstServerConfigList.Name = "lstServerConfigList"
        Me.lstServerConfigList.Size = New System.Drawing.Size(423, 28)
        Me.lstServerConfigList.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(830, 433)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(89, 32)
        Me.cmdClose.TabIndex = 4
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'frmServerShareManage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(947, 471)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmServerShareManage"
        Me.Text = "Server Share Manage"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As Windows.Forms.GroupBox
    Friend WithEvents cmdDeleteLocal As Windows.Forms.Button
    Friend WithEvents cmdOpenLocal As Windows.Forms.Button
    Friend WithEvents lstLocalConfig As Windows.Forms.ComboBox
    Friend WithEvents GroupBox2 As Windows.Forms.GroupBox
    Friend WithEvents cmdServerDelete As Windows.Forms.Button
    Friend WithEvents cmdServerOpen As Windows.Forms.Button
    Friend WithEvents lstServerConfigList As Windows.Forms.ComboBox
    Friend WithEvents cmdClose As Windows.Forms.Button
End Class
