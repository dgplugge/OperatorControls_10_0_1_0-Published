<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDayLeave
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
        Me.tlpTimeSlots = New System.Windows.Forms.TableLayoutPanel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.gbInOut = New System.Windows.Forms.GroupBox()
        Me.HourCount = New System.Windows.Forms.NumericUpDown()
        Me.lstTimeOut = New System.Windows.Forms.ComboBox()
        Me.lstTimeIn = New System.Windows.Forms.ComboBox()
        Me.cmdUpdate = New System.Windows.Forms.Button()
        Me.cmdRemove = New System.Windows.Forms.Button()
        Me.cmdInsert = New System.Windows.Forms.Button()
        Me.gbVacationSpan = New System.Windows.Forms.GroupBox()
        Me.txtFirstDay = New System.Windows.Forms.TextBox()
        Me.DayCount = New System.Windows.Forms.NumericUpDown()
        Me.togAllDay = New System.Windows.Forms.CheckBox()
        Me.togMultDay = New System.Windows.Forms.CheckBox()
        Me.lstOperator = New System.Windows.Forms.ComboBox()
        Me.cmdClose = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        Me.gbInOut.SuspendLayout()
        CType(Me.HourCount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbVacationSpan.SuspendLayout()
        CType(Me.DayCount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'tlpTimeSlots
        '
        Me.tlpTimeSlots.ColumnCount = 1
        Me.tlpTimeSlots.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpTimeSlots.Location = New System.Drawing.Point(12, 12)
        Me.tlpTimeSlots.Name = "tlpTimeSlots"
        Me.tlpTimeSlots.RowCount = 2
        Me.tlpTimeSlots.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpTimeSlots.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpTimeSlots.Size = New System.Drawing.Size(211, 524)
        Me.tlpTimeSlots.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.gbInOut)
        Me.GroupBox1.Controls.Add(Me.cmdUpdate)
        Me.GroupBox1.Controls.Add(Me.cmdRemove)
        Me.GroupBox1.Controls.Add(Me.cmdInsert)
        Me.GroupBox1.Controls.Add(Me.gbVacationSpan)
        Me.GroupBox1.Controls.Add(Me.togAllDay)
        Me.GroupBox1.Controls.Add(Me.togMultDay)
        Me.GroupBox1.Controls.Add(Me.lstOperator)
        Me.GroupBox1.Location = New System.Drawing.Point(229, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(141, 524)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Take Leave"
        '
        'gbInOut
        '
        Me.gbInOut.Controls.Add(Me.HourCount)
        Me.gbInOut.Controls.Add(Me.lstTimeOut)
        Me.gbInOut.Controls.Add(Me.lstTimeIn)
        Me.gbInOut.Location = New System.Drawing.Point(6, 69)
        Me.gbInOut.Name = "gbInOut"
        Me.gbInOut.Size = New System.Drawing.Size(129, 119)
        Me.gbInOut.TabIndex = 6
        Me.gbInOut.TabStop = False
        Me.gbInOut.Text = "In/Out Time"
        '
        'HourCount
        '
        Me.HourCount.Location = New System.Drawing.Point(5, 84)
        Me.HourCount.Name = "HourCount"
        Me.HourCount.Size = New System.Drawing.Size(119, 20)
        Me.HourCount.TabIndex = 5
        '
        'lstTimeOut
        '
        Me.lstTimeOut.FormattingEnabled = True
        Me.lstTimeOut.Location = New System.Drawing.Point(5, 57)
        Me.lstTimeOut.Name = "lstTimeOut"
        Me.lstTimeOut.Size = New System.Drawing.Size(119, 21)
        Me.lstTimeOut.TabIndex = 1
        '
        'lstTimeIn
        '
        Me.lstTimeIn.FormattingEnabled = True
        Me.lstTimeIn.Location = New System.Drawing.Point(5, 30)
        Me.lstTimeIn.Name = "lstTimeIn"
        Me.lstTimeIn.Size = New System.Drawing.Size(119, 21)
        Me.lstTimeIn.TabIndex = 0
        '
        'cmdUpdate
        '
        Me.cmdUpdate.Location = New System.Drawing.Point(14, 445)
        Me.cmdUpdate.Name = "cmdUpdate"
        Me.cmdUpdate.Size = New System.Drawing.Size(114, 23)
        Me.cmdUpdate.TabIndex = 5
        Me.cmdUpdate.Text = "Update"
        Me.cmdUpdate.UseVisualStyleBackColor = True
        '
        'cmdRemove
        '
        Me.cmdRemove.Location = New System.Drawing.Point(14, 474)
        Me.cmdRemove.Name = "cmdRemove"
        Me.cmdRemove.Size = New System.Drawing.Size(114, 23)
        Me.cmdRemove.TabIndex = 4
        Me.cmdRemove.Text = "Remove"
        Me.cmdRemove.UseVisualStyleBackColor = True
        '
        'cmdInsert
        '
        Me.cmdInsert.Location = New System.Drawing.Point(15, 416)
        Me.cmdInsert.Name = "cmdInsert"
        Me.cmdInsert.Size = New System.Drawing.Size(114, 23)
        Me.cmdInsert.TabIndex = 3
        Me.cmdInsert.Text = "Record"
        Me.cmdInsert.UseVisualStyleBackColor = True
        '
        'gbVacationSpan
        '
        Me.gbVacationSpan.Controls.Add(Me.txtFirstDay)
        Me.gbVacationSpan.Controls.Add(Me.DayCount)
        Me.gbVacationSpan.Location = New System.Drawing.Point(6, 233)
        Me.gbVacationSpan.Name = "gbVacationSpan"
        Me.gbVacationSpan.Size = New System.Drawing.Size(129, 77)
        Me.gbVacationSpan.TabIndex = 3
        Me.gbVacationSpan.TabStop = False
        Me.gbVacationSpan.Text = "Vacation Span"
        '
        'txtFirstDay
        '
        Me.txtFirstDay.Enabled = False
        Me.txtFirstDay.Location = New System.Drawing.Point(9, 19)
        Me.txtFirstDay.Name = "txtFirstDay"
        Me.txtFirstDay.Size = New System.Drawing.Size(113, 20)
        Me.txtFirstDay.TabIndex = 5
        '
        'DayCount
        '
        Me.DayCount.Location = New System.Drawing.Point(8, 45)
        Me.DayCount.Name = "DayCount"
        Me.DayCount.Size = New System.Drawing.Size(114, 20)
        Me.DayCount.TabIndex = 4
        '
        'togAllDay
        '
        Me.togAllDay.AutoSize = True
        Me.togAllDay.Location = New System.Drawing.Point(14, 46)
        Me.togAllDay.Name = "togAllDay"
        Me.togAllDay.Size = New System.Drawing.Size(59, 17)
        Me.togAllDay.TabIndex = 1
        Me.togAllDay.Text = "All Day"
        Me.togAllDay.UseVisualStyleBackColor = True
        '
        'togMultDay
        '
        Me.togMultDay.AutoSize = True
        Me.togMultDay.Location = New System.Drawing.Point(14, 210)
        Me.togMultDay.Name = "togMultDay"
        Me.togMultDay.Size = New System.Drawing.Size(89, 17)
        Me.togMultDay.TabIndex = 2
        Me.togMultDay.Text = "Multiple Days"
        Me.togMultDay.UseVisualStyleBackColor = True
        '
        'lstOperator
        '
        Me.lstOperator.FormattingEnabled = True
        Me.lstOperator.Location = New System.Drawing.Point(14, 19)
        Me.lstOperator.Name = "lstOperator"
        Me.lstOperator.Size = New System.Drawing.Size(121, 21)
        Me.lstOperator.TabIndex = 0
        '
        'cmdClose
        '
        Me.cmdClose.Location = New System.Drawing.Point(295, 568)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(75, 23)
        Me.cmdClose.TabIndex = 2
        Me.cmdClose.Text = "Close"
        Me.cmdClose.UseVisualStyleBackColor = True
        '
        'txtStatus
        '
        Me.txtStatus.Enabled = False
        Me.txtStatus.Location = New System.Drawing.Point(12, 542)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(358, 20)
        Me.txtStatus.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtDescription)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 316)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(129, 94)
        Me.GroupBox2.TabIndex = 6
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Description"
        '
        'txtDescription
        '
        Me.txtDescription.Location = New System.Drawing.Point(5, 19)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(117, 69)
        Me.txtDescription.TabIndex = 0
        '
        'frmDayLeave
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(381, 603)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.tlpTimeSlots)
        Me.Name = "frmDayLeave"
        Me.Text = "Day Leave"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.gbInOut.ResumeLayout(False)
        CType(Me.HourCount, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbVacationSpan.ResumeLayout(False)
        Me.gbVacationSpan.PerformLayout()
        CType(Me.DayCount, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tlpTimeSlots As TableLayoutPanel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmdClose As Button
    Friend WithEvents gbInOut As GroupBox
    Friend WithEvents HourCount As NumericUpDown
    Friend WithEvents lstTimeOut As ComboBox
    Friend WithEvents lstTimeIn As ComboBox
    Friend WithEvents cmdUpdate As Button
    Friend WithEvents cmdRemove As Button
    Friend WithEvents cmdInsert As Button
    Friend WithEvents gbVacationSpan As GroupBox
    Friend WithEvents DayCount As NumericUpDown
    Friend WithEvents togAllDay As CheckBox
    Friend WithEvents togMultDay As CheckBox
    Friend WithEvents lstOperator As ComboBox
    Friend WithEvents txtFirstDay As TextBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtDescription As TextBox
End Class
