Public Class frmCytometerSchedule

    Private mCytometerScheduleView = Nothing
    Public ReadOnly Property CytometerScheduleView As CytometerScheduleView
        Get
            If mCytometerScheduleView Is Nothing Then mCytometerScheduleView = New CytometerScheduleView
            Return mCytometerScheduleView
        End Get
    End Property

    Public Sub New(view As CytometerScheduleView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mCytometerScheduleView = view

    End Sub

    Public Sub ReflectPastDates()

        cmdPastDates.Visible = CytometerScheduleView.PastDateFlag
        dtpPastDate.Visible = CytometerScheduleView.PastDateFlag

    End Sub

    Private Sub frmCytometerSchedule_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dtpPastDate.MinDate = New DateTime(2022, 8, 8)
        dtpPastDate.Value = CytometerScheduleView.PastDateStart

        ReflectPastDates()
        togLocal.Checked = CytometerScheduleView.LocalFlag
        BuildDateRange()
        CytometerScheduleView.TriggerLoadEvent()
        '        ReflectAppointments()

    End Sub

    Private listFlDay As New List(Of FlowLayoutPanel)
    Private currentDate As DateTime = DateTime.Today

    Private Sub frmDisplayAppointment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        '        GenerateDayPanel(21)
    End Sub

    ' xyzzy cytometer
    Public Sub ReflectCurrentCyto()

        txtCytoName.Text = CytometerScheduleView.CurrentCytoName
        txtCytometerPC.Text = CytometerScheduleView.CurrentCytoPC
        txtCytoRoom.Text = CytometerScheduleView.CurrentCytoRoom

    End Sub

    Public Sub ReflectCytometers()

        lstCytometers.Items.Clear()
        lstCytometers.Items.Add("All Cytometers")
        For Each item In CytometerScheduleView.CytometerList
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

        For Each day In CytometerScheduleView.DescriptionLabelList
            For Each row In day
                row.Text = ""
            Next
        Next

        For Each day In CytometerScheduleView.CellColRowList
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

        CytometerScheduleView.ClearAppointments()

        CalendarTable.SuspendLayout()
        Me.SuspendLayout()

        If CytometerScheduleView.ScheduleViewList IsNot Nothing Then
            Try
                For Each ViewInfo In CytometerScheduleView.ScheduleViewList.ScheduleEntries
                    Dim first = True
                    For TimeRowIndex = ViewInfo.TimeRowIndex To ViewInfo.TimeRowIndex + ViewInfo.TimeBlocks - 1
                        Dim StartCell As TableLayoutPanel = CytometerScheduleView.DayPanelList(ViewInfo.DayColIndex).Controls(1).Controls(TimeRowIndex)
                        If TimeRowIndex Mod 2 = 0 Then
                            StartCell.BackColor = Color.LightGray
                        Else
                            StartCell.BackColor = Color.White
                        End If
                        If first Then
                            first = False
                            CytometerScheduleView.DescriptionLabelList(ViewInfo.DayColIndex)(TimeRowIndex).Text = ""
                        End If
                    Next
                Next
            Catch ex As Exception

            End Try
        End If

        CalendarTable.ResumeLayout()
        Me.ResumeLayout()

    End Sub



    ' xyzzy cytometer, load
    Public Sub AssignDayOfMonth()

        Dim WeekOffSet = 7
        Dim backcolor = Color.AliceBlue
        If CytometerScheduleView.Week1Flag Then
            WeekOffSet = 0
            backcolor = Color.LightGoldenrodYellow
        End If
        Me.BackColor = backcolor

        For idx = 0 To CytometerScheduleView.NumericDayLabelList.Count - 1
            CytometerScheduleView.NumericDayLabelList(idx).Name = CytometerScheduleView.ListOfNumDates(idx + WeekOffSet)
            CytometerScheduleView.NumericDayLabelList(idx).Text = CytometerScheduleView.ListOfNumDates(idx + WeekOffSet)
        Next

    End Sub

    ' xyzzy cytometer
    Public Sub ClearUpdatedAppointment()

        Dim first = True
        For TimeRowIndex = CytometerScheduleView.OldEntry.TimeRowIndex To CytometerScheduleView.OldEntry.TimeRowIndex + CytometerScheduleView.OldEntry.TimeBlocks - 1
            If TimeRowIndex < CytometerScheduleView.TimeList.Count Then
                Dim StartCell As TableLayoutPanel = CytometerScheduleView.DayPanelList(CytometerScheduleView.OldEntry.DayColIndex).Controls(1).Controls(TimeRowIndex)

                If TimeRowIndex Mod 2 = 0 Then
                    StartCell.BackColor = Color.LightGray
                Else
                    StartCell.BackColor = Color.White
                End If
                If first Then
                    first = False
                    CytometerScheduleView.DescriptionLabelList(CytometerScheduleView.OldEntry.DayColIndex)(TimeRowIndex).Text = ""
                End If
            End If
        Next

    End Sub

    ' xyzzy cytometer
    Public Sub ReflectAppointments()

        CalendarTable.SuspendLayout()
        Me.SuspendLayout()

        For Each ViewInfo In CytometerScheduleView.ScheduleViewList.ScheduleEntries
            Dim first = True
            For TimeRowIndex = ViewInfo.TimeRowIndex To ViewInfo.TimeRowIndex + ViewInfo.TimeBlocks - 1
                If TimeRowIndex < CytometerScheduleView.TimeList.Count Then
                    Dim StartCell As TableLayoutPanel = CytometerScheduleView.DayPanelList(ViewInfo.DayColIndex).Controls(1).Controls(TimeRowIndex)
                    StartCell.BackColor = ViewInfo.CellColor
                    If first Then
                        first = False
                        CytometerScheduleView.DescriptionLabelList(ViewInfo.DayColIndex)(TimeRowIndex).Text = ViewInfo.CellText.Trim
                    End If
                    CytometerScheduleView.AppointmentSlot(ViewInfo.DayColIndex)(TimeRowIndex) = True
                End If
            Next
        Next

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

            CytometerScheduleView.CurrentTimeLabel = New Label
            CytometerScheduleView.CurrentTimeLabel.Name = txt
            CytometerScheduleView.CurrentTimeLabel.Dock = DockStyle.Fill
            CytometerScheduleView.CurrentTimeLabel.AutoSize = False
            CytometerScheduleView.CurrentTimeLabel.Margin = New Padding(0)
            CytometerScheduleView.CurrentTimeLabel.Padding = New Padding(0)
            '            TimeLabel.TextAlign = ContentAlignment.MiddleRight
            '        Lbl.TextAlign = ContentAlignment.lef
            CytometerScheduleView.CurrentTimeLabel.BackColor = Color.Transparent
            CytometerScheduleView.CurrentTimeLabel.Font = New Font("Microsoft Sans Serif", 5)

            If row Mod 2 = 0 Then
                DayTimeCell.BackColor = Color.LightGray
                CytometerScheduleView.CurrentTimeLabel.Text = txt
            Else
                DayTimeCell.BackColor = Color.White
            End If
            DayTimeCell.Controls.Add(CytometerScheduleView.CurrentTimeLabel, 0, 0)

            CytometerScheduleView.CurrentDescriptionLabel = New Label
            '            CytometerScheduleView.CurrentDescriptionLabel.Text = ViewInfo.CellText.Trim

            CytometerScheduleView.CurrentDescriptionLabel.Name = row
            CytometerScheduleView.CurrentDescriptionLabel.Tag = col
            CytometerScheduleView.CurrentDescriptionLabel.Dock = DockStyle.Fill
            CytometerScheduleView.CurrentDescriptionLabel.AutoSize = False
            CytometerScheduleView.CurrentDescriptionLabel.Margin = New Padding(0)
            CytometerScheduleView.CurrentDescriptionLabel.Padding = New Padding(0)
            CytometerScheduleView.CurrentDescriptionLabel.BackColor = Color.Transparent
            CytometerScheduleView.CurrentDescriptionLabel.Font = New Font("Microsoft Sans Serif", 10)
            AddHandler CytometerScheduleView.CurrentDescriptionLabel.MouseClick, AddressOf UpdateCellMouseClickHandler

            DayTimeCell.Controls.Add(CytometerScheduleView.CurrentDescriptionLabel, 1, 0)

        Catch ex As Exception

        End Try

    End Sub


    Private Sub BuildDayPanelList(ByVal startDayAtFlNumber As Integer, ByVal totalDaysInMonth As Integer)

        Try
            CytometerScheduleView.NumericDayLabelList = New List(Of Label)
            CalendarTable.SuspendLayout()
            Me.SuspendLayout()
            Dim pos = 0

            CytometerScheduleView.CellColRowList = New List(Of List(Of TableLayoutPanel))
            CytometerScheduleView.TimeLabelList = New List(Of List(Of Label))
            CytometerScheduleView.DescriptionLabelList = New List(Of List(Of Label))
            CytometerScheduleView.DayPanelList = New List(Of Panel)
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
                    CytometerScheduleView.NumericDayLabelList.Add(NumericalDayLabel)

                    If row = 2 Then
                        NewDayTable()

                        For idx = 0 To CytometerScheduleView.TimeList.Count - 1
                            DayTable.RowCount += 1
                            DayTable.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0 / CytometerScheduleView.TimeList.Count))

                            NewDayTimeCell(idx, col, CytometerScheduleView.TimeList(idx).Trim)
                            DayTable.Controls.Add(DayTimeCell, 0, idx)
                            TmpCellList.Add(DayTimeCell)
                            TmpTimeList.Add(CytometerScheduleView.CurrentTimeLabel)
                            TmpDescList.Add(CytometerScheduleView.CurrentDescriptionLabel)

                        Next
                        DayPanel.Controls.Add(DayTable)
                        CytometerScheduleView.DayPanelList.Add(DayPanel)
                    End If

                    CalendarTable.Controls.Add(DayPanel, col, row)
                    pos += 1

                    If row = 2 Then
                        CytometerScheduleView.CellColRowList.Add(New List(Of TableLayoutPanel))
                        CytometerScheduleView.CellColRowList(CytometerScheduleView.CellColRowList.Count - 1).AddRange(TmpCellList)
                        CytometerScheduleView.TimeLabelList.Add(New List(Of Label))
                        CytometerScheduleView.TimeLabelList(CytometerScheduleView.TimeLabelList.Count - 1).AddRange(TmpTimeList)
                        CytometerScheduleView.DescriptionLabelList.Add(New List(Of Label))
                        CytometerScheduleView.DescriptionLabelList(CytometerScheduleView.DescriptionLabelList.Count - 1).AddRange(TmpDescList)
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

        If CytometerScheduleView.CytometerIndex = 0 Then
            MsgBox("Select a Cytometer first", MsgBoxStyle.Information)
            Exit Sub
        End If

        CytometerScheduleView.TimeIndex = sender.name
        CytometerScheduleView.DayIndex = sender.tag
        CytometerScheduleView.ActiveAppointmentFlag = CytometerScheduleView.AppointmentSlot(CytometerScheduleView.DayIndex)(CytometerScheduleView.TimeIndex)

        If CytometerScheduleView.ActiveAppointmentFlag Then
            CytometerScheduleView.TriggerCellUpdateClickEvent()
        Else
            CytometerScheduleView.TriggerCellAddClickEvent()
        End If

    End Sub


    Private Sub TimeClickHandler(sender As Object, e As MouseEventArgs)

        CytometerScheduleView.TimeIndex = sender.name
        CytometerScheduleView.DayIndex = sender.tag
        CytometerScheduleView.ActiveAppointmentFlag = CytometerScheduleView.AppointmentSlot(CytometerScheduleView.DayIndex)(CytometerScheduleView.TimeIndex)

        If CytometerScheduleView.ActiveAppointmentFlag Then
            CytometerScheduleView.TriggerCellUpdateClickEvent()
        Else
            CytometerScheduleView.TriggerCellAddClickEvent()
        End If

    End Sub

    Private Sub TableClickHandler(sender As Object, e As MouseEventArgs)



    End Sub

    Private Sub CellClickHandler(sender As Object, e As EventArgs)

        Try
            CytometerScheduleView.CellIndex = CInt(sender.parent.name)

        Catch ex As Exception

        End Try
        CytometerScheduleView.TriggerCellAddClickEvent()

    End Sub

    ' xyzzy week
    Private Sub lstCytometers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstCytometers.SelectedIndexChanged

        ' xyzzy week
        CytometerScheduleView.CytometerIndex = lstCytometers.SelectedIndex
        CytometerScheduleView.CurrentCytometer = lstCytometers.SelectedItem

        If Not CytometerScheduleView.InitializingFlag Then CytometerScheduleView.TriggerCytometerSelectEvent()

    End Sub

    Public Sub ReflectDateList()

        lstDates.Items.Clear()
        For Each item In CytometerScheduleView.FullListOfStartDates
            lstDates.Items.Add(item)
        Next
        lstDates.SelectedIndex = CytometerScheduleView.WeekIndex

    End Sub

    Public Sub ChangeDate()

        lstDates.SelectedIndex = CytometerScheduleView.WeekIndex

    End Sub

    ' xyzzy week
    Private Sub lstDates_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstDates.SelectedIndexChanged

        CytometerScheduleView.WeekIndex = lstDates.SelectedIndex
        CytometerScheduleView.BeginningOfWeek = lstDates.SelectedItem
        If CytometerScheduleView.ByPass Then Exit Sub
        CytometerScheduleView.TriggerWeekToggleEvent()

    End Sub

    Private Sub cmdExport_Click(sender As Object, e As EventArgs) Handles cmdExport.Click

        If Not System.IO.Directory.Exists(CytometerScheduleView.CurrentExportPath) Then
            If fbdExportPath.ShowDialog = DialogResult.OK Then
                CytometerScheduleView.CurrentExportPath = fbdExportPath.SelectedPath
            End If
        End If

        If System.IO.Directory.Exists(CytometerScheduleView.CurrentExportPath) Then
            CytometerScheduleView.TriggerExportEvent()
        End If

    End Sub

    Private Sub togLocal_CheckedChanged(sender As Object, e As EventArgs) Handles togLocal.CheckedChanged

        CytometerScheduleView.LocalFlag = togLocal.Checked

        If CytometerScheduleView.LocalFlag Then
            If Not System.IO.Directory.Exists(CytometerScheduleView.LocalPath) Then
                If fbdExportPath.ShowDialog = DialogResult.OK Then
                    CytometerScheduleView.LocalPath = fbdExportPath.SelectedPath
                    CytometerScheduleView.CurrentExportPath = CytometerScheduleView.LocalPath
                End If
            End If

            If System.IO.Directory.Exists(CytometerScheduleView.CurrentExportPath) Then
                CytometerScheduleView.TriggerPathChangeEvent()
            End If

        Else
            CytometerScheduleView.CurrentExportPath = CytometerScheduleView.ServerPath
        End If

    End Sub

    Private Sub cmdPastDates_Click(sender As Object, e As EventArgs) Handles cmdPastDates.Click

        CytometerScheduleView.TriggerPastDatesEvent()

    End Sub

    Private Sub togPastDates_CheckedChanged(sender As Object, e As EventArgs) Handles togPastDates.CheckedChanged

        CytometerScheduleView.PastDateFlag = togPastDates.Checked
        cmdPastDates.Visible = CytometerScheduleView.PastDateFlag
        dtpPastDate.Visible = CytometerScheduleView.PastDateFlag
        CytometerScheduleView.TriggerPastDatesFlagEvent()

    End Sub

    Private Sub dtpPastDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpPastDate.ValueChanged

        CytometerScheduleView.PastDateStart = dtpPastDate.Value

    End Sub

End Class
