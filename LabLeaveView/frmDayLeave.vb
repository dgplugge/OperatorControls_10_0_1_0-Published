Public Class frmDayLeave

    Private mDayLeaveView = Nothing
    Public ReadOnly Property DayLeaveView As DayLeaveView
        Get
            If mDayLeaveView Is Nothing Then mDayLeaveView = New DayLeaveView
            Return mDayLeaveView
        End Get
    End Property

    Public Sub New(view As DayLeaveView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mDayLeaveView = view

    End Sub

    Private Sub frmDayLeave_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lstOperator.Enabled = Not DayLeaveView.ActiveFlag

        DayLeaveView.RowIn = -1
        DayLeaveView.RowOut = -1
        DayLeaveView.InSelectedFlag = False
        Me.BackColor = DayLeaveView.CurrentColor
        DayLeaveView.TriggerLoadEvent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub ReflectOperators()

        lstOperator.Items.Clear()
        lstOperator.Enabled = Not DayLeaveView.ActiveFlag
        For Each item In DayLeaveView.Operators
            lstOperator.Items.Add(item)
        Next
        lstOperator.SelectedIndex = DayLeaveView.UserIndex

    End Sub

    Private mPanelList As List(Of Panel)
    Public Property PanelList() As List(Of Panel)
        Get
            Return mPanelList
        End Get
        Set(ByVal value As List(Of Panel))
            mPanelList = value
        End Set
    End Property

    Private mLabelList As List(Of Label)
    Public Property LabelList() As List(Of Label)
        Get
            Return mLabelList
        End Get
        Set(ByVal value As List(Of Label))
            mLabelList = value
        End Set
    End Property

    Private mColorList As List(Of Color)
    Public Property ColorList() As List(Of Color)
        Get
            Return mColorList
        End Get
        Set(ByVal value As List(Of Color))
            mColorList = value
        End Set
    End Property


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
        If pos Mod 2 = 0 Then
            DayPanel.BackColor = Color.White
        Else
            DayPanel.BackColor = Color.LightGray
        End If
        mColorList.Add(DayPanel.BackColor)
        DayPanel.BorderStyle = BorderStyle.FixedSingle
        DayPanel.Margin = New Padding(0)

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
            NumericalDayLabel.Name = pos
            NumericalDayLabel.Dock = DockStyle.Left
            NumericalDayLabel.AutoSize = False
            NumericalDayLabel.Margin = New Padding(0)
            NumericalDayLabel.Padding = New Padding(0)
            NumericalDayLabel.BackColor = Color.Transparent
            NumericalDayLabel.Font = New Font("Microsoft Sans Serif", 10)
            If pos Mod 2 = 0 Then NumericalDayLabel.Text = DayLeaveView.TimeSlotList(pos)
        Catch ex As Exception

        End Try

    End Sub

    Public Sub BuildTimeSlotList()

        tlpTimeSlots.RowCount = DayLeaveView.TimeSlotList.Count + 1

        If Not DayLeaveView.TimeSlotList.Count = tlpTimeSlots.Controls.Count Then

            Dim percHeight = 100 / DayLeaveView.TimeSlotList.Count

            Dim currowstylecount = tlpTimeSlots.RowStyles.Count
            Dim newrowstylecount = DayLeaveView.TimeSlotList.Count + 1 - currowstylecount

            For Each style As RowStyle In tlpTimeSlots.RowStyles
                style.SizeType = SizeType.Percent
                style.Height = percHeight
            Next

            For idx = 0 To newrowstylecount - 1
                tlpTimeSlots.RowStyles.Add(New RowStyle(SizeType.Percent, percHeight))
            Next

            mPanelList = New List(Of Panel)
            mLabelList = New List(Of Label)
            mColorList = New List(Of Color)
            For rowidx = 0 To DayLeaveView.TimeSlotList.Count - 1
                NewDayPanel(rowidx)
                NewLabel(rowidx)
                AddHandler DayPanel.MouseClick, AddressOf DayPanelMouseClickHandler
                AddHandler NumericalDayLabel.MouseClick, AddressOf NumericalDayLabelMouseClickHandler
                DayPanel.Controls.Add(NumericalDayLabel)
                tlpTimeSlots.Controls.Add(DayPanel, 0, rowidx)
                mPanelList.Add(DayPanel)
            Next

            tlpTimeSlots.BorderStyle = BorderStyle.None
            tlpTimeSlots.CellBorderStyle = TableLayoutPanelCellBorderStyle.None

        End If

    End Sub

    Private mCurrentRow As Integer
    Public Property CurrentRow() As Integer
        Get
            Return mCurrentRow
        End Get
        Set(ByVal value As Integer)
            mCurrentRow = value
        End Set
    End Property

    Private Sub ReflectRowChange()

        If DayLeaveView.InSelectedFlag Then
            lstTimeOut.SelectedIndex = CurrentRow
        Else
            lstTimeIn.SelectedIndex = CurrentRow
        End If
        DayLeaveView.InSelectedFlag = Not DayLeaveView.InSelectedFlag

    End Sub

    Private Sub NumericalDayLabelMouseClickHandler(sender As Object, e As MouseEventArgs)

        CurrentRow = CInt(sender.Name)
        ReflectRowChange()

    End Sub

    Private Sub DayPanelMouseClickHandler(sender As Object, e As MouseEventArgs)

        CurrentRow = CInt(sender.Name)
        ReflectRowChange()

    End Sub

    Public Sub ReflectTimeInList()

        lstTimeOut.Items.Clear()
        lstTimeIn.Items.Clear()
        For Each item In DayLeaveView.TimeSlotList
            lstTimeOut.Items.Add(item)
            lstTimeIn.Items.Add(item)
        Next

    End Sub

    Private Sub lstTimeIn_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstTimeIn.SelectedIndexChanged

        '        If lstTimeIn.SelectedIndex = -1 Or lstTimeOut.SelectedIndex = -1 Then Exit Sub
        DayLeaveView.RowIn = lstTimeIn.SelectedIndex
        ReflectTimeRange()

    End Sub

    Public Sub ReflectTimeRange()

        tlpTimeSlots.Enabled = True

        If DayLeaveView.RowOut = -1 Or DayLeaveView.RowIn = -1 Then Exit Sub

        If DayLeaveView.RowIn > DayLeaveView.RowOut Then
            Dim tmp = DayLeaveView.RowIn
            DayLeaveView.RowIn = DayLeaveView.RowOut
            DayLeaveView.RowOut = tmp
        End If

        For idx = 0 To PanelList.Count - 1
            PanelList(idx).BackColor = ColorList(idx)
        Next

        For idx = DayLeaveView.RowIn To DayLeaveView.RowOut
            PanelList(idx).BackColor = Color.LightCyan
        Next

        HourCount.Value = CInt((DayLeaveView.RowOut - DayLeaveView.RowIn + 1) / 2)

    End Sub

    Public Sub ReflectClearTimeLine()

        For idx = 0 To PanelList.Count - 1
            PanelList(idx).BackColor = ColorList(idx)
        Next

    End Sub

    Public Sub ReflectFullTimeLine()

        For idx = 0 To PanelList.Count - 1
            PanelList(idx).BackColor = Color.LightCyan
        Next

    End Sub


    Private Sub lstTimeOut_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstTimeOut.SelectedIndexChanged

        '        If lstTimeIn.SelectedIndex = -1 Or lstTimeOut.SelectedIndex = -1 Then Exit Sub
        DayLeaveView.RowOut = lstTimeOut.SelectedIndex
        ReflectTimeRange()

    End Sub

    Private Sub togAllDay_CheckedChanged(sender As Object, e As EventArgs) Handles togAllDay.CheckedChanged

        DayLeaveView.AllDayFlag = togAllDay.Checked

        If DayLeaveView.AllDayFlag Then
            ReflectAllDay()
        Else
            If Not DayLeaveView.MultiDayFlag Then
                gbInOut.Enabled = True
                ReflectTimeRange()
            End If
        End If

    End Sub

    Private Sub ReflectAllDay()

        gbVacationSpan.Enabled = False
        gbInOut.Enabled = False
        togMultDay.Checked = False
        tlpTimeSlots.Enabled = False
        DayCount.Value = 1
        txtFirstDay.Text = DayLeaveView.CurrentDate.ToString("MMM dd")
        ReflectFullTimeLine()

    End Sub

    Private Sub togMultDay_CheckedChanged(sender As Object, e As EventArgs) Handles togMultDay.CheckedChanged

        DayLeaveView.MultiDayFlag = togMultDay.Checked

        If DayLeaveView.MultiDayFlag Then
            ReflectMultiDay()
        Else
            If Not DayLeaveView.AllDayFlag Then
                gbInOut.Enabled = True
                ReflectTimeRange()
            End If
        End If

    End Sub

    Private Sub ReflectMultiDay()

        gbInOut.Enabled = False
        gbVacationSpan.Enabled = True
        togAllDay.Checked = False
        tlpTimeSlots.Enabled = False
        DayCount.Value = 1
        txtFirstDay.Text = DayLeaveView.CurrentDate.ToString("MMM dd")
        ReflectFullTimeLine()

    End Sub

    Private Sub DayCount_ValueChanged(sender As Object, e As EventArgs) Handles DayCount.ValueChanged

        DayLeaveView.DayCount = DayCount.Value

    End Sub

    Private Sub cmdInsert_Click(sender As Object, e As EventArgs) Handles cmdInsert.Click

        DayLeaveView.TriggerRecordEvent

    End Sub

    Private Sub lstOperator_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstOperator.SelectedIndexChanged

        DayLeaveView.CurrentOperator = lstOperator.SelectedItem

    End Sub

    Public Sub ReflectStatus()


        txtStatus.Text = DayLeaveView.StatusMessage

    End Sub

    Private Sub txtDescription_TextChanged(sender As Object, e As EventArgs) Handles txtDescription.TextChanged

        DayLeaveView.Description = txtDescription.Text

    End Sub

End Class