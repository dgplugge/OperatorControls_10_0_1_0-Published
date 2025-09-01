Public Class frmTestTable

    Private mTestTableView = Nothing
    Public ReadOnly Property TestTableView As TestTableView
        Get
            If mTestTableView Is Nothing Then mTestTableView = New TestTableView
            Return mTestTableView
        End Get
    End Property

    Public Sub New(view As TestTableView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mTestTableView = view

    End Sub

    Private mColCount As Integer = 7
    Public Property ColCount() As Integer
        Get
            Return mColCount
        End Get
        Set(ByVal value As Integer)
            mColCount = value
        End Set
    End Property

    Private Sub FormatRowCol()

        tlpCalendar.RowCount = TestTableView.WeeksToDisplay + 1
        tlpCalendar.ColumnCount = ColCount
        Dim percWidth = 100 / ColCount
        Dim percHeight = 100 / TestTableView.WeeksToDisplay + 1

        Dim curcolstylecount = tlpCalendar.ColumnStyles.Count
        Dim newcolstylecount = ColCount - curcolstylecount

        Dim currowstylecount = tlpCalendar.RowStyles.Count
        Dim newrowstylecount = TestTableView.WeeksToDisplay + 1 - currowstylecount

        For Each style As ColumnStyle In tlpCalendar.ColumnStyles
            style.SizeType = SizeType.Percent
            style.Width = percWidth
        Next

        For idx = 0 To newcolstylecount - 1
            tlpCalendar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, percWidth))
        Next

        For Each style As RowStyle In tlpCalendar.RowStyles
            style.SizeType = SizeType.Percent
            style.Height = percHeight
        Next

        For idx = 0 To newrowstylecount - 1
            tlpCalendar.RowStyles.Add(New RowStyle(SizeType.Percent, percHeight))
        Next


    End Sub

    Private Sub frmTestTable_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        FormatRowCol()

        BuildDateRange()

        TestTableView.TriggerLoadEvent()

    End Sub

    Private Sub BuildDateRange()
        '        lblMonthAndYear.Text = currentDate.ToString("MMMM, yyyy")
        Dim firstDayAtFlNumber As Integer = GetFirstDayOfWeekOfCurrentDate()
        Dim totalDay As Integer = GetTotalDaysOfCurrentDate()
        BuildDayPanelList(firstDayAtFlNumber, totalDay)

    End Sub

    Private currentDate As DateTime = DateTime.Today

    Private Function GetFirstDayOfWeekOfCurrentDate() As Integer
        Dim firstDayOfMonth As DateTime = New Date(currentDate.Year, currentDate.Month, 1)
        Return firstDayOfMonth.DayOfWeek + 1
    End Function

    Private Function GetTotalDaysOfCurrentDate() As Integer
        Dim firstDayOfCurrentDate As DateTime = New Date(currentDate.Year, currentDate.Month, 1)
        Return firstDayOfCurrentDate.AddMonths(1).AddDays(-1).Day
    End Function

    Private Sub DetermineRowCol(pnt As Point)

        Dim row As Integer = 0
        Dim verticalOffset As Integer = 0

        For Each h As Integer In tlpCalendar.GetRowHeights()
            Dim column As Integer = 0
            Dim horizontalOffset As Integer = 0

            For Each w As Integer In tlpCalendar.GetColumnWidths()
                Dim rectangle As Rectangle = New Rectangle(horizontalOffset, verticalOffset, w, h)

                If rectangle.Contains(pnt) Then
                    TestTableView.CurrentRow = row
                    TestTableView.CurrentCol = column
                    txtR0C0.Text = (String.Format("row {0}, column {1} was clicked", TestTableView.CurrentRow, TestTableView.CurrentCol))
                    Return
                End If

                horizontalOffset += w
                column += 1
            Next

            verticalOffset += h
            row += 1
        Next


    End Sub

    Private Sub tlpTest_MouseClick(sender As Object, e As MouseEventArgs) Handles tlpCalendar.MouseClick

        DetermineRowCol(e.Location)

    End Sub

    Public Sub ReflectDateList()

        lstDates.Items.Clear()
        For Each item In TestTableView.FullListOfStartDates
            lstDates.Items.Add(item)
        Next
        lstDates.SelectedIndex = TestTableView.WeekIndex

    End Sub

    Private Sub lstDates_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstDates.SelectedIndexChanged

        TestTableView.WeekIndex = lstDates.SelectedIndex
        If TestTableView.ByPass Then Exit Sub
        TestTableView.TriggerWeekToggleEvent()

    End Sub

    Public Sub InitCalendarView()

    End Sub

    Public Sub AssignDayOfMonth()

        Dim WeekOffSet = 7
        Dim backcolor = Color.AliceBlue
        If TestTableView.Week1Flag Then
            WeekOffSet = 0
            backcolor = Color.LightGoldenrodYellow
        End If
        Me.BackColor = backcolor

        Dim idx = 0
        For row As Integer = 1 To TestTableView.WeeksToDisplay
            For col As Integer = 0 To 7 - 1
                'TestTableView.CalendarCellInfoList.CellInfoList.Item(row).Item(col).NumericLabel.Name = TestTableView.ListOfNumDates(idx + WeekOffSet)
                'TestTableView.CalendarCellInfoList.CellInfoList.Item(row).Item(col).NumericLabel.Text = TestTableView.ListOfNumDates(idx + WeekOffSet)
                'TestTableView.CalendarCellInfoList.CellInfoList.Item(row).Item(col).DayPanel.BackColor = TestTableView.CalendarCellInfoList.CellInfoList.Item(row).Item(col).CellColor
                idx += 1
            Next
        Next

    End Sub

    Public Sub ClearEntireSchedule()

        tlpCalendar.SuspendLayout()
        Me.SuspendLayout()

        For Each day In TestTableView.DescriptionLabelList
            For Each row In day
                row.Text = ""
            Next
        Next

        For Each day In TestTableView.CellColRowList
            For idx = 0 To day.Count - 1
                If idx Mod 2 = 0 Then
                    day(idx).BackColor = Color.LightGray
                Else
                    day(idx).BackColor = Color.White
                End If
            Next
        Next

        tlpCalendar.ResumeLayout()
        Me.ResumeLayout()


    End Sub

    Private mLeaveLayoutPanel As TableLayoutPanel
    Public Property LeaveLayoutPanel() As TableLayoutPanel
        Get
            Return mLeaveLayoutPanel
        End Get
        Set(ByVal value As TableLayoutPanel)
            mLeaveLayoutPanel = value
        End Set
    End Property

    Private Sub NewLeavePanel(pos As Integer)

        LeaveLayoutPanel = New TableLayoutPanel
        '        Dim usercnt = TestTableView.Operators.Count
        LeaveLayoutPanel.RowCount = 1
        LeaveLayoutPanel.ColumnCount = TestTableView.Operators.Count
        LeaveLayoutPanel.Tag = pos
        LeaveLayoutPanel.BorderStyle = BorderStyle.none
        LeaveLayoutPanel.Margin = New Padding(0)
        LeaveLayoutPanel.Padding = New Padding(0)

        LeaveLayoutPanel.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

        Dim percWidth = 100 / TestTableView.Operators.Count
        For idx = 0 To TestTableView.Operators.Count - 1
            LeaveLayoutPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, percWidth))
        Next

        LeaveLayoutPanel.Dock = DockStyle.Fill
        LeaveLayoutPanel.AutoSize = False


        For idx = 0 To TestTableView.Operators.Count - 1
            Dim userpanel = New Panel
            userpanel.AutoSize = False
            userpanel.Tag = idx
            userpanel.Dock = DockStyle.Fill
            userpanel.Padding = New Padding(0)
            userpanel.Margin = New Padding(0)
            userpanel.BackColor = Color.Transparent
            LeaveLayoutPanel.Controls.Add(userpanel, idx, 0)
            AddHandler userpanel.MouseClick, AddressOf UserClickHandler

        Next

    End Sub

    Private Sub BuildDayPanelList(ByVal startDayAtFlNumber As Integer, ByVal totalDaysInMonth As Integer)

        Try
            '            TestTableView.NumericDayLabelList = New List(Of Label)
            tlpCalendar.SuspendLayout()
            Me.SuspendLayout()
            Dim pos = 0

            TestTableView.CellColRowList = New List(Of List(Of TableLayoutPanel))
            TestTableView.TimeLabelList = New List(Of List(Of Label))
            TestTableView.DescriptionLabelList = New List(Of List(Of Label))

            TestTableView.RowColMapList = New List(Of TestTableView.RowColMap)

            ' skip first datagridview row
            For row As Integer = 1 To TestTableView.WeeksToDisplay
                For col As Integer = 0 To 7 - 1
                    NewDayPanel(pos)
                    NewLabel(pos)
                    NewLeavePanel(pos)

                    Dim TmpCellList = New List(Of TableLayoutPanel)
                    Dim TmpTimeList = New List(Of Label)
                    Dim TmpDescList = New List(Of Label)

                    'If New Date(currentDate.Year, currentDate.Month, TestTableView.ListOfNumDates(row)) = Date.Today Then NumericalDayLabel.BackColor = Color.Transparent
                    AddHandler NumericalDayLabel.MouseClick, AddressOf CellClickHandler
                    AddHandler tlpDay.MouseClick, AddressOf CellClickHandler
                    AddHandler LeaveLayoutPanel.MouseClick, AddressOf CellClickHandler
                    tlpDay.Controls.Add(NumericalDayLabel, 0, 0)

                    Dim RowColMap = New TestTableView.RowColMap
                    RowColMap.RowIndex = row
                    RowColMap.ColIndex = col
                    TestTableView.RowColMapList.Add(RowColMap)

                    TestTableView.CalendarCellInfoList.CellInfoList.Item(row).Item(col).NumericLabel = NumericalDayLabel

                    tlpDay.Controls.Add(LeaveLayoutPanel, 0, 1)
                    tlpCalendar.Controls.Add(tlpDay, col, row)

                    TestTableView.CalendarCellInfoList.CellInfoList.Item(row).Item(col).DayPanel = tlpDay
                    pos += 1

                Next
            Next

        Catch ex As Exception
            Exit Sub
        End Try

        tlpCalendar.ResumeLayout(True)
        Me.ResumeLayout(True)

    End Sub

    Private Sub AssignSelectCell(info As String)

        Dim row As Integer = info \ 7
        Dim col As Integer = info Mod 7
        TestTableView.CellIndex = info
        TestTableView.CurrentRow = row + 1
        TestTableView.CurrentCol = col

        TestTableView.CurrentDate = TestTableView.CalendarCellInfoList.CellInfoList.Item(TestTableView.CurrentRow).Item(TestTableView.CurrentCol).CellDate
        TestTableView.CurrentColor = TestTableView.CalendarCellInfoList.CellInfoList.Item(TestTableView.CurrentRow).Item(TestTableView.CurrentCol).CellColor

    End Sub

    Private Sub UserClickHandler(sender As Object, e As MouseEventArgs)

        Try
            TestTableView.ActiveFlag = Not sender.backcolor = Color.Transparent
            If TestTableView.ActiveFlag Then TestTableView.UserIndex = CInt(sender.tag)

            TestTableView.CalendarIndex = CInt(sender.parent.tag)

            AssignSelectCell(TestTableView.CalendarIndex)

            If TestTableView.ActiveFlag Then
                txtR0C0.Text = (String.Format("Active Date: {0} User: {1}", TestTableView.CurrentDate, TestTableView.UserIndex))
                TestTableView.TriggerUpdateLeaveSelectEvent()
            Else
                txtR0C0.Text = (String.Format("Date: {0} User: {1}", TestTableView.CurrentDate, TestTableView.UserIndex))
                TestTableView.TriggerNewLeaveSelectEvent()
            End If


        Catch ex As Exception
            txtR0C0.Text = (String.Format("Error: {0}", ex.Message))

        End Try

    End Sub


    Private Sub CellClickHandler(sender As Object, e As MouseEventArgs)

        Try
            TestTableView.ActiveFlag = False

            TestTableView.UserIndex = 0

            TestTableView.CalendarIndex = CInt(sender.tag)

            AssignSelectCell(TestTableView.CalendarIndex)

            txtR0C0.Text = (String.Format("Date: {0} was clicked", TestTableView.CurrentDate))

            TestTableView.TriggerNewLeaveSelectEvent()

        Catch ex As Exception
            txtR0C0.Text = (String.Format("Error: {0}", ex.Message))

        End Try

    End Sub

    Private mtlpDay As TableLayoutPanel
    Public Property tlpDay() As TableLayoutPanel
        Get
            Return mtlpDay
        End Get
        Set(ByVal value As TableLayoutPanel)
            mtlpDay = value
        End Set
    End Property

    Private Sub NewDayPanel(pos As Integer)

        tlpDay = New TableLayoutPanel
        tlpDay.RowCount = 2
        tlpDay.ColumnCount = 1
        tlpDay.Tag = pos
        tlpDay.BorderStyle = BorderStyle.None
        tlpDay.Margin = New Padding(0)
        tlpDay.Padding = New Padding(0)

        tlpDay.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))

        tlpDay.RowStyles.Add(New RowStyle(SizeType.Percent, 50))
        tlpDay.RowStyles.Add(New RowStyle(SizeType.Percent, 50))

        tlpDay.Dock = DockStyle.Fill
        tlpDay.AutoSize = False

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
            NumericalDayLabel.Tag = pos
            NumericalDayLabel.Dock = DockStyle.Fill
            NumericalDayLabel.TextAlign = ContentAlignment.MiddleRight
            NumericalDayLabel.AutoSize = False
            NumericalDayLabel.Margin = New Padding(0)
            NumericalDayLabel.Padding = New Padding(0)
            NumericalDayLabel.BackColor = Color.Transparent
            NumericalDayLabel.Font = New Font("Microsoft Sans Serif", 12)

            tlpDay.Controls.Add(NumericalDayLabel, 0, 0)

        Catch ex As Exception

        End Try

    End Sub

    Private Sub TableClickHandler(sender As Object, e As MouseEventArgs)



    End Sub

End Class