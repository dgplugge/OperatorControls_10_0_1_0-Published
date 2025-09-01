<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReservedRuns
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
        Me.lstReserved = New System.Windows.Forms.ListBox()
        Me.cmdScanReserved = New System.Windows.Forms.Button()
        Me.cmdFcsRuns = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lstReserved
        '
        Me.lstReserved.FormattingEnabled = True
        Me.lstReserved.Location = New System.Drawing.Point(9, 102)
        Me.lstReserved.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.lstReserved.Name = "lstReserved"
        Me.lstReserved.Size = New System.Drawing.Size(583, 251)
        Me.lstReserved.TabIndex = 0
        '
        'cmdScanReserved
        '
        Me.cmdScanReserved.Location = New System.Drawing.Point(9, 10)
        Me.cmdScanReserved.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cmdScanReserved.Name = "cmdScanReserved"
        Me.cmdScanReserved.Size = New System.Drawing.Size(118, 19)
        Me.cmdScanReserved.TabIndex = 1
        Me.cmdScanReserved.Text = "Scan Reserved"
        Me.cmdScanReserved.UseVisualStyleBackColor = True
        '
        'cmdFcsRuns
        '
        Me.cmdFcsRuns.Location = New System.Drawing.Point(159, 11)
        Me.cmdFcsRuns.Margin = New System.Windows.Forms.Padding(2)
        Me.cmdFcsRuns.Name = "cmdFcsRuns"
        Me.cmdFcsRuns.Size = New System.Drawing.Size(118, 19)
        Me.cmdFcsRuns.TabIndex = 2
        Me.cmdFcsRuns.Text = "Scan All Fcs"
        Me.cmdFcsRuns.UseVisualStyleBackColor = True
        '
        'frmReservedRuns
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(600, 366)
        Me.Controls.Add(Me.cmdFcsRuns)
        Me.Controls.Add(Me.cmdScanReserved)
        Me.Controls.Add(Me.lstReserved)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "frmReservedRuns"
        Me.Text = "Reserved Runs"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lstReserved As ListBox
    Friend WithEvents cmdScanReserved As Button
    Friend WithEvents cmdFcsRuns As Button
End Class
