Public Class frmLabLeaveCalendar

    Private mLabLeaveCalendarView = Nothing
    Public ReadOnly Property LabLeaveCalendarView As LabLeaveCalendarView
        Get
            If mLabLeaveCalendarView Is Nothing Then mLabLeaveCalendarView = New LabLeaveCalendarView
            Return mLabLeaveCalendarView
        End Get
    End Property

    Public Sub New(view As LabLeaveCalendarView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mLabLeaveCalendarView = view

    End Sub

    Private Sub frmCytometerSchedule_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        togLocal.Checked = LabLeaveCalendarView.LocalFlag
        BuildDateRange()
        LabLeaveCalendarView.TriggerLoadEvent()
        '        ReflectAppointments()

    End Sub

    Private listFlDay As New List(Of FlowLayoutPanel)
    Private currentDate As DateTime = DateTime.Today

    Private Sub frmDisplayAppointment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        '        GenerateDayPanel(21)
    End Sub

    ' xyzzy cytometer
    Public Sub ReflectCurrentCyto()

        txtCytoName.Text = LabLeaveCalendarView.CurrentCytoName
        txtCytometerPC.Text = LabLeaveCalendarView.CurrentCytoPC
        txtCytoRoom.Text = LabLeaveCalendarView.CurrentCytoRoom

    End Sub

    Public Sub ReflectCytometers()

        lstCytometers.Items.Clear()
        lstCytometers.Items.Add("All Cytometers")
        For Each item In LabLeaveCalendarView.CytometerList
            lstCytometers.Items.Add(item)
        Next
        lstCytometers.SelectedIndex = 0

    End Sub

    Private Function GetFirstDayOfWeekOfCurrentDate() As Integer
        Dim firstDayOfMonth As DateTime = New Date(currentDate.Year, currentDate.Month, 1)
        Return firstDayOfMonth.DayOfWeek + 1
    End Function

    Private Function GetTotalDaysOfCurrentDate() As Integer
        Dim firstDayOfCurrentDate As DateTime = New Date(currentDate.Year, currentDate.Month, 1)
        Return firstDayOfCurrentDate.AddMonths(1).AddDays(-1).Day
    End Function

    ' xyzzy cytometer
    Public Sub ClearEntireSchedule()

        CalendarTable.SuspendLayout()
        Me.SuspendLayout()

        For Each day In LabLeaveCalendarView.DescriptionLabelList
            For Each row In day
                row.Text = ""
            Next
        Next

        For Each day In LabLeaveCalendarView.CellColRowList
            For idx = 0 To day.Count - 1
                If idx Mod 2 = 0 Then
                    day(idx).BackColor = Color.LightGray
                Else
                    day(idx).BackColor = Color.White
                End If
            Next
        Next

        CalendarTable.ResumeLayout()
        Me.ResumeLayout()


    End Sub

    Private Sub BuildDateRange()
        '        lblMonthAndYear.Text = currentDate.ToString("MMMM, yyyy")
        Dim firstDayAtFlNumber As Integer = GetFirstDayOfWeekOfCurrentDate()
        Dim totalDay As Integer = GetTotalDaysOfCurrentDate()
        BuildDayPanelList(firstDayAtFlNumber, totalDay)

    End Sub

    Private mDayPanel As Panel
    Public Property DayPanel() As Panel
        Get
            Return mDayPanel
        End Get
        Set(ByVal value As Panel)
            mDayPanel = value
        End Set
    End Property

    Private Sub NewDayPanel(pos As Integer)

        DayPanel = New Panel
        DayPanel.Dock = DockStyle.Fill
        DayPanel.Name = pos

    End Sub

    Private mNumericalDayLabel As Label
    Public Property NumericalDayLabel() As Label
        Get
            Return mNumericalDayLabel
        End Get
        Set(ByVal value As Label)
            mNumericalDayLabel = value
        End Set
    End Property

    Private Sub NewLabel(pos As Integer)

        Try
            NumericalDayLabel = New Label
            NumericalDayLabel.Dock = DockStyle.Right
            NumericalDayLabel.AutoSize = True
            NumericalDayLabel.Margin = New Padding(0)
            NumericalDayLabel.Padding = New Padding(0)
            NumericalDayLabel.BackColor = Color.Transparent
            NumericalDayLabel.Font = New Font("Microsoft Sans Serif", 12)
        Catch ex As Exception

        End Try

    End Sub

    Private mDayTable As TableLayoutPanel
    Public Property DayTable() As TableLayoutPanel
        Get
            Return mDayTable
        End Get
        Set(ByVal value As TableLayoutPanel)
            mDayTable = value
        End Set
    End Property

    Private Sub NewDayTable()

        Try
            DayTable = New TableLayoutPanel
            AddHandler DayTable.MouseClick, AddressOf TableClickHandler
            DayTable.Margin = New Padding(0)
            DayTable.Padding = New Padding(0)
            DayTable.Dock = DockStyle.Fill
            DayTable.AutoSize = True
            DayTable.ColumnCount = 1
            DayTable.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Catch ex As Exception

        End Try

    End Sub

    Private mDayTimeCell As TableLayoutPanel
    Public Property DayTimeCell() As TableLayoutPanel
        Get
            Return mDayTimeCell
        End Get
        Set(ByVal value As TableLayoutPanel)
            mDayTimeCell = value
        End Set
    End Property

    ' xyzzy cytometer
    Public Sub ClearAppointments()

        LabLeaveCalendarView.ClearAppointments()

        CalendarTable.SuspendLayout()
        Me.SuspendLayout()

        'If LabLeaveCalendarView.ScheduleViewList IsNot Nothing Then
        '    Try
        '        For Each ViewInfo In LabLeaveCalendarView.ScheduleViewList.ScheduleEntries
        '            Dim first = True
        '            For TimeRowIndex = ViewInfo.TimeRowIndex To ViewInfo.TimeRowIndex + ViewInfo.TimeBlocks - 1
        '                Dim StartCell As TableLayoutPanel = LabLeaveCalendarView.DayPanelList(ViewInfo.DayColIndex).Controls(1).Controls(TimeRowIndex)
        '                If TimeRowIndex Mod 2 = 0 Then
        '                    StartCell.BackColor = Color.LightGray
        '                Else
        '                    StartCell.BackColor = Color.White
        '                End If
        '                If first Then
        '                    first = False
        '                    LabLeaveCalendarView.DescriptionLabelList(ViewInfo.DayColIndex)(TimeRowIndex).Text = ""
        '                End If
        '            Next
        '        Next
        '    Catch ex As Exception

        '    End Try
        'End If

        CalendarTable.ResumeLayout()
        Me.ResumeLayout()

    End Sub



    ' xyzzy cytometer, load
    Public Sub AssignDayOfMonth()

        Dim WeekOffSet = 7
        Dim backcolor = Color.AliceBlue
        If LabLeaveCalendarView.Week1Flag Then
            WeekOffSet = 0
            backcolor = Color.LightGoldenrodYellow
        End If
        Me.BackColor = backcolor

        'Dim idx = 0
        'For row As Integer = 1 To LabLeaveCalendarView.WeeksToDisplay
        '    For col As Integer = 0 To 7 - 1
        '        LabLeaveCalendarView.CalendarCellInfoList.CellInfoList.Item(row).Item(col).NumericLabel.Name = TestTableView.ListOfNumDates(idx + WeekOffSet)
        '        LabLeaveCalendarView.CalendarCellInfoList.CellInfoList.Item(row).Item(col).NumericLabel.Text = TestTableView.ListOfNumDates(idx + WeekOffSet)
        '        LabLeaveCalendarView.CalendarCellInfoList.CellInfoList.Item(row).Item(col).DayPanel.BackColor = TestTableView.CalendarCellInfoList.CellInfoList.Item(row).Item(col).CellColor
        '        idx += 1
        '    Next
        'Next


        'For idx = 0 To LabLeaveCalendarView.NumericDayLabelList.Count - 1
        '    LabLeaveCalendarView.NumericDayLabelList(idx).Name = LabLeaveCalendarView.ListOfNumDates(idx + WeekOffSet)
        '    LabLeaveCalendarView.NumericDayLabelList(idx).Text = LabLeaveCalendarView.ListOfNumDates(idx + WeekOffSet)
        'Next

    End Sub

    ' xyzzy cytometer
    Public Sub ClearUpdatedAppointment()

        Dim first = True
        'For TimeRowIndex = LabLeaveCalendarView.OldEntry.TimeRowIndex To LabLeaveCalendarView.OldEntry.TimeRowIndex + LabLeaveCalendarView.OldEntry.TimeBlocks - 1
        '    If TimeRowIndex < LabLeaveCalendarView.TimeList.Count Then
        '        Dim StartCell As TableLayoutPanel = LabLeaveCalendarView.DayPanelList(LabLeaveCalendarView.OldEntry.DayColIndex).Controls(1).Controls(TimeRowIndex)

        '        If TimeRowIndex Mod 2 = 0 Then
        '            StartCell.BackColor = Color.LightGray
        '        Else
        '            StartCell.BackColor = Color.White
        '        End If
        '        If first Then
        '            first = False
        '            LabLeaveCalendarView.DescriptionLabelList(LabLeaveCalendarView.OldEntry.DayColIndex)(TimeRowIndex).Text = ""
        '        End If
        '    End If
        'Next

    End Sub

    ' xyzzy cytometer
    Public Sub ReflectAppointments()

        CalendarTable.SuspendLayout()
        Me.SuspendLayout()

        'For Each ViewInfo In LabLeaveCalendarView.ScheduleViewList.ScheduleEntries
        '    Dim first = True
        '    For TimeRowIndex = ViewInfo.TimeRowIndex To ViewInfo.TimeRowIndex + ViewInfo.TimeBlocks - 1
        '        If TimeRowIndex < LabLeaveCalendarView.TimeList.Count Then
        '            Dim StartCell As TableLayoutPanel = LabLeaveCalendarView.DayPanelList(ViewInfo.DayColIndex).Controls(1).Controls(TimeRowIndex)
        '            StartCell.BackColor = ViewInfo.CellColor
        '            If first Then
        '                first = False
        '                LabLeaveCalendarView.DescriptionLabelList(ViewInfo.DayColIndex)(TimeRowIndex).Text = ViewInfo.CellText.Trim
        '            End If
        '            LabLeaveCalendarView.AppointmentSlot(ViewInfo.DayColIndex)(TimeRowIndex) = True
        '        End If
        '    Next
        'Next

        CalendarTable.ResumeLayout()
        Me.ResumeLayout()

    End Sub

    Private Sub DescLblPaintHandler(sender As Object, e As PaintEventArgs)

        Dim parent = sender.parent
        Dim StringSize = New SizeF
        StringSize = e.Graphics.MeasureString(sender.text, sender.font, sender.size)

        ' Draw rectangle representing size of string.
        e.Graphics.DrawRectangle(New Pen(Color.Aqua, 1), parent.size.width - StringSize.Width, 0.0F, StringSize.Width, StringSize.Height)

        ' Draw string to screen.
        e.Graphics.DrawString(sender.text, sender.font, Brushes.Black, New PointF(parent.size.width - StringSize.Width, 0))

    End Sub

    Private Sub NewDescriptionCell(row As Integer, col As Integer)

    End Sub

    Private Sub NewDayTimeCell(row As Integer, col As Integer, txt As String)

        Try

            DayTimeCell = New TableLayoutPanel
            DayTimeCell.Name = row
            DayTimeCell.Tag = col
            DayTimeCell.Dock = DockStyle.Fill
            DayTimeCell.Margin = New Padding(0)
            DayTimeCell.Padding = New Padding(0)
            DayTimeCell.ColumnCount = 2
            DayTimeCell.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
            DayTimeCell.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 75))
            DayTimeCell.RowCount = 1
            DayTimeCell.RowStyles.Add(New RowStyle(SizeType.AutoSize))

            AddHandler DayTimeCell.MouseClick, AddressOf UpdateCellMouseClickHandler

            LabLeaveCalendarView.CurrentTimeLabel = New Label
            LabLeaveCalendarView.CurrentTimeLabel.Name = txt
            LabLeaveCalendarView.CurrentTimeLabel.Dock = DockStyle.Fill
            LabLeaveCalendarView.CurrentTimeLabel.AutoSize = False
            LabLeaveCalendarView.CurrentTimeLabel.Margin = New Padding(0)
            LabLeaveCalendarView.CurrentTimeLabel.Padding = New Padding(0)
            '            TimeLabel.TextAlign = ContentAlignment.MiddleRight
            '        Lbl.TextAlign = ContentAlignment.lef
            LabLeaveCalendarView.CurrentTimeLabel.BackColor = Color.Transparent
            LabLeaveCalendarView.CurrentTimeLabel.Font = New Font("Microsoft Sans Serif", 5)

            If row Mod 2 = 0 Then
                DayTimeCell.BackColor = Color.LightGray
                LabLeaveCalendarView.CurrentTimeLabel.Text = txt
            Else
                DayTimeCell.BackColor = Color.White
            End If
            DayTimeCell.Controls.Add(LabLeaveCalendarView.CurrentTimeLabel, 0, 0)

            LabLeaveCalendarView.CurrentDescriptionLabel = New Label
            '            CytometerScheduleView.CurrentDescriptionLabel.Text = ViewInfo.CellText.Trim

            LabLeaveCalendarView.CurrentDescriptionLabel.Name = row
            LabLeaveCalendarView.CurrentDescriptionLabel.Tag = col
            LabLeaveCalendarView.CurrentDescriptionLabel.Dock = DockStyle.Fill
            LabLeaveCalendarView.CurrentDescriptionLabel.AutoSize = False
            LabLeaveCalendarView.CurrentDescriptionLabel.Margin = New Padding(0)
            LabLeaveCalendarView.CurrentDescriptionLabel.Padding = New Padding(0)
            LabLeaveCalendarView.CurrentDescriptionLabel.BackColor = Color.Transparent
            LabLeaveCalendarView.CurrentDescriptionLabel.Font = New Font("Microsoft Sans Serif", 10)
            AddHandler LabLeaveCalendarView.CurrentDescriptionLabel.MouseClick, AddressOf UpdateCellMouseClickHandler

            DayTimeCell.Controls.Add(LabLeaveCalendarView.CurrentDescriptionLabel, 1, 0)

        Catch ex As Exception

        End Try

    End Sub


    Private Sub BuildDayPanelList(ByVal startDayAtFlNumber As Integer, ByVal totalDaysInMonth As Integer)

        Try
            LabLeaveCalendarView.NumericDayLabelList = New List(Of Label)
            CalendarTable.SuspendLayout()
            Me.SuspendLayout()
            Dim pos = 0

            LabLeaveCalendarView.CellColRowList = New List(Of List(Of TableLayoutPanel))
            LabLeaveCalendarView.TimeLabelList = New List(Of List(Of Label))
            LabLeaveCalendarView.DescriptionLabelList = New List(Of List(Of Label))
            LabLeaveCalendarView.DayPanelList = New List(Of Panel)
            For row As Integer = 1 To 2
                For col As Integer = 0 To 7 - 1
                    NewDayPanel(pos)
                    NewLabel(pos)
                    Dim TmpCellList = New List(Of TableLayoutPanel)
                    Dim TmpTimeList = New List(Of Label)
                    Dim TmpDescList = New List(Of Label)

                    'If New Date(currentDate.Year, currentDate.Month, CytometerScheduleView.ListOfNumDates(row)) = Date.Today Then NumericalDayLabel.BackColor = Color.Transparent
                    '                    If row = 2 Then AddHandler NumericalDayLabel.MouseClick, AddressOf CellClickHandler
                    DayPanel.Controls.Add(NumericalDayLabel)
                    LabLeaveCalendarView.NumericDayLabelList.Add(NumericalDayLabel)

                    If row = 2 Then
                        NewDayTable()

                        For idx = 0 To LabLeaveCalendarView.TimeSlotList.Count - 1
                            DayTable.RowCount += 1
                            DayTable.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0 / LabLeaveCalendarView.TimeSlotList.Count))

                            NewDayTimeCell(idx, col, LabLeaveCalendarView.TimeSlotList(idx).Trim)
                            DayTable.Controls.Add(DayTimeCell, 0, idx)
                            TmpCellList.Add(DayTimeCell)
                            TmpTimeList.Add(LabLeaveCalendarView.CurrentTimeLabel)
                            TmpDescList.Add(LabLeaveCalendarView.CurrentDescriptionLabel)

                        Next
                        DayPanel.Controls.Add(DayTable)
                        LabLeaveCalendarView.DayPanelList.Add(DayPanel)
                    End If

                    CalendarTable.Controls.Add(DayPanel, col, row)
                    pos += 1

                    If row = 2 Then
                        LabLeaveCalendarView.CellColRowList.Add(New List(Of TableLayoutPanel))
                        LabLeaveCalendarView.CellColRowList(LabLeaveCalendarView.CellColRowList.Count - 1).AddRange(TmpCellList)
                        LabLeaveCalendarView.TimeLabelList.Add(New List(Of Label))
                        LabLeaveCalendarView.TimeLabelList(LabLeaveCalendarView.TimeLabelList.Count - 1).AddRange(TmpTimeList)
                        LabLeaveCalendarView.DescriptionLabelList.Add(New List(Of Label))
                        LabLeaveCalendarView.DescriptionLabelList(LabLeaveCalendarView.DescriptionLabelList.Count - 1).AddRange(TmpDescList)
                    End If
                Next
            Next

        Catch ex As Exception
            Exit Sub
        End Try

        CalendarTable.ResumeLayout(True)
        Me.ResumeLayout(True)

    End Sub

    Private Sub UpdateCellMouseClickHandler(sender As Object, e As MouseEventArgs)

        'If LabLeaveCalendarView.CytometerIndex = 0 Then
        '    MsgBox("Select a Cytometer first", MsgBoxStyle.Information)
        '    Exit Sub
        'End If

        LabLeaveCalendarView.TimeIndex = sender.name
        LabLeaveCalendarView.DayIndex = sender.tag
        LabLeaveCalendarView.ActiveAppointmentFlag = LabLeaveCalendarView.AppointmentSlot(LabLeaveCalendarView.DayIndex)(LabLeaveCalendarView.TimeIndex)

        If LabLeaveCalendarView.ActiveAppointmentFlag Then
            LabLeaveCalendarView.TriggerCellUpdateClickEvent()
        Else
            LabLeaveCalendarView.TriggerCellAddClickEvent()
        End If

    End Sub


    Private Sub TimeClickHandler(sender As Object, e As MouseEventArgs)

        LabLeaveCalendarView.TimeIndex = sender.name
        LabLeaveCalendarView.DayIndex = sender.tag
        LabLeaveCalendarView.ActiveAppointmentFlag = LabLeaveCalendarView.AppointmentSlot(LabLeaveCalendarView.DayIndex)(LabLeaveCalendarView.TimeIndex)

        If LabLeaveCalendarView.ActiveAppointmentFlag Then
            LabLeaveCalendarView.TriggerCellUpdateClickEvent()
        Else
            LabLeaveCalendarView.TriggerCellAddClickEvent()
        End If

    End Sub

    Private Sub TableClickHandler(sender As Object, e As MouseEventArgs)



    End Sub

    Private Sub CellClickHandler(sender As Object, e As EventArgs)

        Try
            LabLeaveCalendarView.CellIndex = CInt(sender.parent.name)

        Catch ex As Exception

        End Try
        LabLeaveCalendarView.TriggerCellAddClickEvent()

    End Sub

    ' xyzzy week
    Private Sub lstCytometers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstCytometers.SelectedIndexChanged

        ' xyzzy week
        LabLeaveCalendarView.CytometerIndex = lstCytometers.SelectedIndex
        LabLeaveCalendarView.CurrentCytometer = lstCytometers.SelectedItem

        If Not LabLeaveCalendarView.InitializingFlag Then LabLeaveCalendarView.TriggerCytometerSelectEvent()

    End Sub

    Public Sub ReflectDateList()

        lstDates.Items.Clear()
        For Each item In LabLeaveCalendarView.FullListOfStartDates
            lstDates.Items.Add(item)
        Next
        lstDates.SelectedIndex = LabLeaveCalendarView.WeekIndex

    End Sub

    Public Sub ChangeDate()

        lstDates.SelectedIndex = LabLeaveCalendarView.WeekIndex

    End Sub

    ' xyzzy week
    Private Sub lstDates_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstDates.SelectedIndexChanged

        LabLeaveCalendarView.WeekIndex = lstDates.SelectedIndex
        If LabLeaveCalendarView.ByPass Then Exit Sub
        LabLeaveCalendarView.TriggerWeekToggleEvent()

    End Sub

    Private Sub cmdExport_Click(sender As Object, e As EventArgs) Handles cmdExport.Click

        If Not System.IO.Directory.Exists(LabLeaveCalendarView.CurrentExportPath) Then
            If fbdExportPath.ShowDialog = DialogResult.OK Then
                LabLeaveCalendarView.CurrentExportPath = fbdExportPath.SelectedPath
            End If
        End If

        If System.IO.Directory.Exists(LabLeaveCalendarView.CurrentExportPath) Then
            LabLeaveCalendarView.TriggerExportEvent()
        End If

    End Sub

    Private Sub togLocal_CheckedChanged(sender As Object, e As EventArgs) Handles togLocal.CheckedChanged

        LabLeaveCalendarView.LocalFlag = togLocal.Checked

        If LabLeaveCalendarView.LocalFlag Then
            If Not System.IO.Directory.Exists(LabLeaveCalendarView.LocalPath) Then
                If fbdExportPath.ShowDialog = DialogResult.OK Then
                    LabLeaveCalendarView.LocalPath = fbdExportPath.SelectedPath
                    LabLeaveCalendarView.CurrentExportPath = LabLeaveCalendarView.LocalPath
                End If
            End If

            If System.IO.Directory.Exists(LabLeaveCalendarView.CurrentExportPath) Then
                LabLeaveCalendarView.TriggerPathChangeEvent()
            End If

        Else
            LabLeaveCalendarView.CurrentExportPath = LabLeaveCalendarView.ServerPath
        End If

    End Sub

    'Private Sub CalendarTable_MouseClick(sender As Object, e As MouseEventArgs) Handles CalendarTable.MouseClick

    '    '        MessageBox.Show("Cell chosen: (" & CalendarTable.GetRow(CType(sender, Panel)) & ", " + CalendarTable.GetColumn(CType(sender, Panel)) & ")")

    '    Dim info = CalendarTable.GetRow(sender)
    '    Dim info2 = CalendarTable.GetColumn(sender)

    'End Sub

End Class
