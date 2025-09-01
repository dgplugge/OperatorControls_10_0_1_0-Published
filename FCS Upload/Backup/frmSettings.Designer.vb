<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSettings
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
        Me.fbdExper = New System.Windows.Forms.FolderBrowserDialog
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.cmdXExper = New System.Windows.Forms.Button
        Me.cmdExper = New System.Windows.Forms.Button
        Me.txtExper = New System.Windows.Forms.TextBox
        Me.cmdApply = New System.Windows.Forms.Button
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.cmdXFiles = New System.Windows.Forms.Button
        Me.cmdFiles = New System.Windows.Forms.Button
        Me.txtFiles = New System.Windows.Forms.TextBox
        Me.cmdCancel = New System.Windows.Forms.Button
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.cmdXStoreExper = New System.Windows.Forms.Button
        Me.cmdStoreExper = New System.Windows.Forms.Button
        Me.txtStoreExper = New System.Windows.Forms.TextBox
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.cmdXStoreFiles = New System.Windows.Forms.Button
        Me.cmdStoreFiles = New System.Windows.Forms.Button
        Me.txtStoreFiles = New System.Windows.Forms.TextBox
        Me.lblXML = New System.Windows.Forms.Label
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmdXExper)
        Me.GroupBox1.Controls.Add(Me.cmdExper)
        Me.GroupBox1.Controls.Add(Me.txtExper)
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(386, 74)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Experiment Location"
        '
        'cmdXExper
        '
        Me.cmdXExper.Location = New System.Drawing.Point(87, 45)
        Me.cmdXExper.Name = "cmdXExper"
        Me.cmdXExper.Size = New System.Drawing.Size(75, 23)
        Me.cmdXExper.TabIndex = 2
        Me.cmdXExper.Text = "Explore"
        Me.cmdXExper.UseVisualStyleBackColor = True
        '
        'cmdExper
        '
        Me.cmdExper.Location = New System.Drawing.Point(6, 45)
        Me.cmdExper.Name = "cmdExper"
        Me.cmdExper.Size = New System.Drawing.Size(75, 23)
        Me.cmdExper.TabIndex = 1
        Me.cmdExper.Text = "Browse"
        Me.cmdExper.UseVisualStyleBackColor = True
        '
        'txtExper
        '
        Me.txtExper.Location = New System.Drawing.Point(6, 19)
        Me.txtExper.Name = "txtExper"
        Me.txtExper.Size = New System.Drawing.Size(374, 20)
        Me.txtExper.TabIndex = 0
        '
        'cmdApply
        '
        Me.cmdApply.Location = New System.Drawing.Point(311, 351)
        Me.cmdApply.Name = "cmdApply"
        Me.cmdApply.Size = New System.Drawing.Size(75, 23)
        Me.cmdApply.TabIndex = 2
        Me.cmdApply.Text = "Apply"
        Me.cmdApply.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cmdXFiles)
        Me.GroupBox2.Controls.Add(Me.cmdFiles)
        Me.GroupBox2.Controls.Add(Me.txtFiles)
        Me.GroupBox2.Location = New System.Drawing.Point(0, 160)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(386, 74)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Files Location"
        '
        'cmdXFiles
        '
        Me.cmdXFiles.Location = New System.Drawing.Point(87, 45)
        Me.cmdXFiles.Name = "cmdXFiles"
        Me.cmdXFiles.Size = New System.Drawing.Size(75, 23)
        Me.cmdXFiles.TabIndex = 3
        Me.cmdXFiles.Text = "Explore"
        Me.cmdXFiles.UseVisualStyleBackColor = True
        '
        'cmdFiles
        '
        Me.cmdFiles.Location = New System.Drawing.Point(6, 45)
        Me.cmdFiles.Name = "cmdFiles"
        Me.cmdFiles.Size = New System.Drawing.Size(75, 23)
        Me.cmdFiles.TabIndex = 1
        Me.cmdFiles.Text = "Browse"
        Me.cmdFiles.UseVisualStyleBackColor = True
        '
        'txtFiles
        '
        Me.txtFiles.Location = New System.Drawing.Point(6, 19)
        Me.txtFiles.Name = "txtFiles"
        Me.txtFiles.Size = New System.Drawing.Size(374, 20)
        Me.txtFiles.TabIndex = 0
        '
        'cmdCancel
        '
        Me.cmdCancel.Location = New System.Drawing.Point(230, 351)
        Me.cmdCancel.Name = "cmdCancel"
        Me.cmdCancel.Size = New System.Drawing.Size(75, 23)
        Me.cmdCancel.TabIndex = 4
        Me.cmdCancel.Text = "Cancel"
        Me.cmdCancel.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.cmdXStoreExper)
        Me.GroupBox3.Controls.Add(Me.cmdStoreExper)
        Me.GroupBox3.Controls.Add(Me.txtStoreExper)
        Me.GroupBox3.Location = New System.Drawing.Point(0, 80)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(386, 74)
        Me.GroupBox3.TabIndex = 3
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Experiment Store"
        '
        'cmdXStoreExper
        '
        Me.cmdXStoreExper.Location = New System.Drawing.Point(87, 45)
        Me.cmdXStoreExper.Name = "cmdXStoreExper"
        Me.cmdXStoreExper.Size = New System.Drawing.Size(75, 23)
        Me.cmdXStoreExper.TabIndex = 2
        Me.cmdXStoreExper.Text = "Explore"
        Me.cmdXStoreExper.UseVisualStyleBackColor = True
        '
        'cmdStoreExper
        '
        Me.cmdStoreExper.Location = New System.Drawing.Point(6, 45)
        Me.cmdStoreExper.Name = "cmdStoreExper"
        Me.cmdStoreExper.Size = New System.Drawing.Size(75, 23)
        Me.cmdStoreExper.TabIndex = 1
        Me.cmdStoreExper.Text = "Browse"
        Me.cmdStoreExper.UseVisualStyleBackColor = True
        '
        'txtStoreExper
        '
        Me.txtStoreExper.Location = New System.Drawing.Point(6, 19)
        Me.txtStoreExper.Name = "txtStoreExper"
        Me.txtStoreExper.Size = New System.Drawing.Size(374, 20)
        Me.txtStoreExper.TabIndex = 0
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.cmdXStoreFiles)
        Me.GroupBox4.Controls.Add(Me.cmdStoreFiles)
        Me.GroupBox4.Controls.Add(Me.txtStoreFiles)
        Me.GroupBox4.Location = New System.Drawing.Point(0, 240)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(386, 74)
        Me.GroupBox4.TabIndex = 4
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Files Store"
        '
        'cmdXStoreFiles
        '
        Me.cmdXStoreFiles.Location = New System.Drawing.Point(87, 45)
        Me.cmdXStoreFiles.Name = "cmdXStoreFiles"
        Me.cmdXStoreFiles.Size = New System.Drawing.Size(75, 23)
        Me.cmdXStoreFiles.TabIndex = 3
        Me.cmdXStoreFiles.Text = "Explore"
        Me.cmdXStoreFiles.UseVisualStyleBackColor = True
        '
        'cmdStoreFiles
        '
        Me.cmdStoreFiles.Location = New System.Drawing.Point(6, 45)
        Me.cmdStoreFiles.Name = "cmdStoreFiles"
        Me.cmdStoreFiles.Size = New System.Drawing.Size(75, 23)
        Me.cmdStoreFiles.TabIndex = 1
        Me.cmdStoreFiles.Text = "Browse"
        Me.cmdStoreFiles.UseVisualStyleBackColor = True
        '
        'txtStoreFiles
        '
        Me.txtStoreFiles.Location = New System.Drawing.Point(6, 19)
        Me.txtStoreFiles.Name = "txtStoreFiles"
        Me.txtStoreFiles.Size = New System.Drawing.Size(374, 20)
        Me.txtStoreFiles.TabIndex = 0
        '
        'lblXML
        '
        Me.lblXML.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblXML.Location = New System.Drawing.Point(5, 322)
        Me.lblXML.Name = "lblXML"
        Me.lblXML.Size = New System.Drawing.Size(374, 23)
        Me.lblXML.TabIndex = 5
        Me.lblXML.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'frmSettings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(387, 386)
        Me.Controls.Add(Me.lblXML)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.cmdCancel)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.cmdApply)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmSettings"
        Me.Text = "Settings"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents fbdExper As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdExper As System.Windows.Forms.Button
    Friend WithEvents txtExper As System.Windows.Forms.TextBox
    Friend WithEvents cmdApply As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdFiles As System.Windows.Forms.Button
    Friend WithEvents txtFiles As System.Windows.Forms.TextBox
    Friend WithEvents cmdCancel As System.Windows.Forms.Button
    Friend WithEvents cmdXExper As System.Windows.Forms.Button
    Friend WithEvents cmdXFiles As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdXStoreExper As System.Windows.Forms.Button
    Friend WithEvents cmdStoreExper As System.Windows.Forms.Button
    Friend WithEvents txtStoreExper As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdXStoreFiles As System.Windows.Forms.Button
    Friend WithEvents cmdStoreFiles As System.Windows.Forms.Button
    Friend WithEvents txtStoreFiles As System.Windows.Forms.TextBox
    Friend WithEvents lblXML As System.Windows.Forms.Label
End Class
