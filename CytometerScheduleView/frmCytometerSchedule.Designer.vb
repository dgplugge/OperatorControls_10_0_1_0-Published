<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCytometerSchedule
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
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CalendarTable = New System.Windows.Forms.TableLayoutPanel()
        Me.lstCytometers = New System.Windows.Forms.ComboBox()
        Me.txtCytometerPC = New System.Windows.Forms.TextBox()
        Me.txtCytoName = New System.Windows.Forms.TextBox()
        Me.txtCytoRoom = New System.Windows.Forms.TextBox()
        Me.lstDates = New System.Windows.Forms.ComboBox()
        Me.cmdExport = New System.Windows.Forms.Button()
        Me.fbdExportPath = New System.Windows.Forms.FolderBrowserDialog()
        Me.togLocal = New System.Windows.Forms.CheckBox()
        Me.togPastDates = New System.Windows.Forms.CheckBox()
        Me.cmdPastDates = New System.Windows.Forms.Button()
        Me.dtpPastDate = New System.Windows.Forms.DateTimePicker()
        Me.CalendarTable.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(802, 1)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(128, 30)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Saturday"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(669, 1)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(126, 30)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Friday"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label7
        '
        Me.Label7.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(536, 1)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(126, 30)
        Me.Label7.TabIndex = 4
        Me.Label7.Text = "Thursday"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(403, 1)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(125, 30)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Wednesday"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(270, 1)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(126, 30)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Tuesday"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(137, 1)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(126, 30)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Monday"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(4, 1)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(126, 30)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Sunday"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'CalendarTable
        '
        Me.CalendarTable.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.CalendarTable.ColumnCount = 7
        Me.CalendarTable.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.CalendarTable.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28572!))
        Me.CalendarTable.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28572!))
        Me.CalendarTable.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28572!))
        Me.CalendarTable.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28572!))
        Me.CalendarTable.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28572!))
        Me.CalendarTable.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28572!))
        Me.CalendarTable.Controls.Add(Me.Label5, 6, 0)
        Me.CalendarTable.Controls.Add(Me.Label1, 0, 0)
        Me.CalendarTable.Controls.Add(Me.Label6, 5, 0)
        Me.CalendarTable.Controls.Add(Me.Label2, 1, 0)
        Me.CalendarTable.Controls.Add(Me.Label7, 4, 0)
        Me.CalendarTable.Controls.Add(Me.Label3, 2, 0)
        Me.CalendarTable.Controls.Add(Me.Label4, 3, 0)
        Me.CalendarTable.Location = New System.Drawing.Point(12, 68)
        Me.CalendarTable.Name = "CalendarTable"
        Me.CalendarTable.RowCount = 3
        Me.CalendarTable.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15.38461!))
        Me.CalendarTable.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15.38461!))
        Me.CalendarTable.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 69.23077!))
        Me.CalendarTable.Size = New System.Drawing.Size(935, 647)
        Me.CalendarTable.TabIndex = 5
        '
        'lstCytometers
        '
        Me.lstCytometers.FormattingEnabled = True
        Me.lstCytometers.Location = New System.Drawing.Point(12, 12)
        Me.lstCytometers.Name = "lstCytometers"
        Me.lstCytometers.Size = New System.Drawing.Size(198, 21)
        Me.lstCytometers.TabIndex = 7
        '
        'txtCytometerPC
        '
        Me.txtCytometerPC.Location = New System.Drawing.Point(216, 12)
        Me.txtCytometerPC.Name = "txtCytometerPC"
        Me.txtCytometerPC.Size = New System.Drawing.Size(148, 20)
        Me.txtCytometerPC.TabIndex = 8
        '
        'txtCytoName
        '
        Me.txtCytoName.Location = New System.Drawing.Point(370, 12)
        Me.txtCytoName.Name = "txtCytoName"
        Me.txtCytoName.Size = New System.Drawing.Size(231, 20)
        Me.txtCytoName.TabIndex = 9
        '
        'txtCytoRoom
        '
        Me.txtCytoRoom.Location = New System.Drawing.Point(607, 12)
        Me.txtCytoRoom.Name = "txtCytoRoom"
        Me.txtCytoRoom.Size = New System.Drawing.Size(131, 20)
        Me.txtCytoRoom.TabIndex = 10
        '
        'lstDates
        '
        Me.lstDates.FormattingEnabled = True
        Me.lstDates.Location = New System.Drawing.Point(770, 12)
        Me.lstDates.Name = "lstDates"
        Me.lstDates.Size = New System.Drawing.Size(177, 21)
        Me.lstDates.TabIndex = 11
        '
        'cmdExport
        '
        Me.cmdExport.Location = New System.Drawing.Point(770, 39)
        Me.cmdExport.Name = "cmdExport"
        Me.cmdExport.Size = New System.Drawing.Size(95, 23)
        Me.cmdExport.TabIndex = 12
        Me.cmdExport.Text = "Export"
        Me.cmdExport.UseVisualStyleBackColor = True
        '
        'togLocal
        '
        Me.togLocal.AutoSize = True
        Me.togLocal.Location = New System.Drawing.Point(871, 43)
        Me.togLocal.Name = "togLocal"
        Me.togLocal.Size = New System.Drawing.Size(52, 17)
        Me.togLocal.TabIndex = 13
        Me.togLocal.Text = "Local"
        Me.togLocal.UseVisualStyleBackColor = True
        '
        'togPastDates
        '
        Me.togPastDates.AutoSize = True
        Me.togPastDates.Location = New System.Drawing.Point(607, 43)
        Me.togPastDates.Name = "togPastDates"
        Me.togPastDates.Size = New System.Drawing.Size(78, 17)
        Me.togPastDates.TabIndex = 14
        Me.togPastDates.Text = "Past Dates"
        Me.togPastDates.UseVisualStyleBackColor = True
        '
        'cmdPastDates
        '
        Me.cmdPastDates.Location = New System.Drawing.Point(93, 39)
        Me.cmdPastDates.Name = "cmdPastDates"
        Me.cmdPastDates.Size = New System.Drawing.Size(117, 23)
        Me.cmdPastDates.TabIndex = 15
        Me.cmdPastDates.Text = "Past Dates"
        Me.cmdPastDates.UseVisualStyleBackColor = True
        '
        'dtpPastDate
        '
        Me.dtpPastDate.Location = New System.Drawing.Point(216, 39)
        Me.dtpPastDate.Name = "dtpPastDate"
        Me.dtpPastDate.Size = New System.Drawing.Size(200, 20)
        Me.dtpPastDate.TabIndex = 16
        '
        'frmCytometerSchedule
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSkyBlue
        Me.ClientSize = New System.Drawing.Size(1004, 757)
        Me.Controls.Add(Me.dtpPastDate)
        Me.Controls.Add(Me.cmdPastDates)
        Me.Controls.Add(Me.togPastDates)
        Me.Controls.Add(Me.togLocal)
        Me.Controls.Add(Me.cmdExport)
        Me.Controls.Add(Me.lstDates)
        Me.Controls.Add(Me.txtCytoRoom)
        Me.Controls.Add(Me.txtCytoName)
        Me.Controls.Add(Me.txtCytometerPC)
        Me.Controls.Add(Me.CalendarTable)
        Me.Controls.Add(Me.lstCytometers)
        Me.Name = "frmCytometerSchedule"
        Me.Text = "Cytometer Schedule"
        Me.CalendarTable.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents CalendarTable As TableLayoutPanel
    Friend WithEvents lstCytometers As ComboBox
    Friend WithEvents txtCytometerPC As TextBox
    Friend WithEvents txtCytoName As TextBox
    Friend WithEvents txtCytoRoom As TextBox
    Friend WithEvents lstDates As ComboBox
    Friend WithEvents cmdExport As Button
    Friend WithEvents fbdExportPath As FolderBrowserDialog
    Friend WithEvents togLocal As CheckBox
    Friend WithEvents togPastDates As CheckBox
    Friend WithEvents cmdPastDates As Button
    Friend WithEvents dtpPastDate As DateTimePicker
End Class
