<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTransfer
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
        Me.cmdUpload = New System.Windows.Forms.Button()
        Me.cmdStore = New System.Windows.Forms.Button()
        Me.cmdClear = New System.Windows.Forms.Button()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.lstReserved = New System.Windows.Forms.ComboBox()
        Me.cmdExplore = New System.Windows.Forms.Button()
        Me.progUpload = New System.Windows.Forms.ProgressBar()
        Me.progOverall = New System.Windows.Forms.ProgressBar()
        Me.SuspendLayout()
        '
        'cmdUpload
        '
        Me.cmdUpload.Location = New System.Drawing.Point(12, 64)
        Me.cmdUpload.Name = "cmdUpload"
        Me.cmdUpload.Size = New System.Drawing.Size(65, 32)
        Me.cmdUpload.TabIndex = 2
        Me.cmdUpload.Text = "Upload"
        Me.cmdUpload.UseVisualStyleBackColor = True
        '
        'cmdStore
        '
        Me.cmdStore.Location = New System.Drawing.Point(97, 64)
        Me.cmdStore.Name = "cmdStore"
        Me.cmdStore.Size = New System.Drawing.Size(65, 32)
        Me.cmdStore.TabIndex = 4
        Me.cmdStore.Text = "Store"
        Me.cmdStore.UseVisualStyleBackColor = True
        '
        'cmdClear
        '
        Me.cmdClear.Location = New System.Drawing.Point(178, 64)
        Me.cmdClear.Name = "cmdClear"
        Me.cmdClear.Size = New System.Drawing.Size(65, 32)
        Me.cmdClear.TabIndex = 23
        Me.cmdClear.Text = "Clear"
        Me.cmdClear.UseVisualStyleBackColor = True
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(178, 176)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(65, 32)
        Me.cmdClose.TabIndex = 24
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'lblUser
        '
        Me.lblUser.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblUser.Location = New System.Drawing.Point(12, 9)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(116, 23)
        Me.lblUser.TabIndex = 25
        Me.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lstReserved
        '
        Me.lstReserved.FormattingEnabled = True
        Me.lstReserved.Location = New System.Drawing.Point(12, 37)
        Me.lstReserved.Name = "lstReserved"
        Me.lstReserved.Size = New System.Drawing.Size(231, 21)
        Me.lstReserved.TabIndex = 26
        '
        'cmdExplore
        '
        Me.cmdExplore.Location = New System.Drawing.Point(12, 176)
        Me.cmdExplore.Name = "cmdExplore"
        Me.cmdExplore.Size = New System.Drawing.Size(65, 32)
        Me.cmdExplore.TabIndex = 27
        Me.cmdExplore.Text = "Explorer"
        Me.cmdExplore.UseVisualStyleBackColor = True
        '
        'progUpload
        '
        Me.progUpload.Location = New System.Drawing.Point(12, 102)
        Me.progUpload.Name = "progUpload"
        Me.progUpload.Size = New System.Drawing.Size(230, 23)
        Me.progUpload.TabIndex = 29
        '
        'progOverall
        '
        Me.progOverall.Location = New System.Drawing.Point(12, 135)
        Me.progOverall.Name = "progOverall"
        Me.progOverall.Size = New System.Drawing.Size(230, 23)
        Me.progOverall.TabIndex = 30
        '
        'frmTransfer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LemonChiffon
        Me.ClientSize = New System.Drawing.Size(254, 219)
        Me.Controls.Add(Me.progOverall)
        Me.Controls.Add(Me.progUpload)
        Me.Controls.Add(Me.cmdExplore)
        Me.Controls.Add(Me.lstReserved)
        Me.Controls.Add(Me.lblUser)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdClear)
        Me.Controls.Add(Me.cmdStore)
        Me.Controls.Add(Me.cmdUpload)
        Me.Name = "frmTransfer"
        Me.Text = "Transfer"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cmdUpload As System.Windows.Forms.Button
    Friend WithEvents cmdStore As System.Windows.Forms.Button
    Friend WithEvents cmdClear As System.Windows.Forms.Button
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents lstReserved As System.Windows.Forms.ComboBox
    Friend WithEvents cmdExplore As System.Windows.Forms.Button
    Friend WithEvents progUpload As System.Windows.Forms.ProgressBar
    Friend WithEvents progOverall As System.Windows.Forms.ProgressBar
End Class
