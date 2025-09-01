Public Class CalendarCellInfoList
    Public Sub New(cnt As Integer)

        mWeekCount = cnt
        InitList()

    End Sub



    Public Function ChangeStartDate(da As Date) As Boolean

        mStartDate = da
        Dim indexdate = da
        ChangeStartDate = True
        Try
            For weekindex = 1 To WeekCount
                For dayindex = 0 To 7 - 1
                    CellInfoList.Item(weekindex).Item(dayindex).CellDate = indexdate
                    CellInfoList.Item(weekindex).Item(dayindex).CellColor = MonthColors(indexdate.Month)
                    CellInfoList.Item(weekindex).Item(dayindex).NumericValue = indexdate.Day
                    If indexdate.Day = 1 Then
                        CellInfoList.Item(weekindex).Item(dayindex).NumericLabel.Text = indexdate.ToString("MMMM d")
                    ElseIf (weekindex = 1 And dayindex = 0) Then
                        CellInfoList.Item(weekindex).Item(dayindex).NumericLabel.Text = indexdate.ToString("MMMM d")
                    Else
                        CellInfoList.Item(weekindex).Item(dayindex).NumericLabel.Text = indexdate.Day
                    End If
                    CellInfoList.Item(weekindex).Item(dayindex).DayPanel.BackColor = CellInfoList.Item(weekindex).Item(dayindex).CellColor
                    indexdate = indexdate.AddDays(1)
                Next
            Next
        Catch ex As Exception
            ChangeStartDate = False
        End Try

    End Function

    Private mStartDate As Date
    Public ReadOnly Property StartDate() As Date
        Get
            Return mStartDate
        End Get
    End Property

    Private mMonthColors As List(Of Color)
    Public ReadOnly Property MonthColors() As List(Of Color)
        Get
            mMonthColors = New List(Of Color)
            mMonthColors.Add(Color.LightSeaGreen)
            mMonthColors.Add(Color.LightBlue)
            mMonthColors.Add(Color.LightCoral)
            mMonthColors.Add(Color.LightSlateGray)
            mMonthColors.Add(Color.LightGoldenrodYellow)
            mMonthColors.Add(Color.LightGreen)
            mMonthColors.Add(Color.LightPink)
            mMonthColors.Add(Color.LightSalmon)
            mMonthColors.Add(Color.LightSkyBlue)
            mMonthColors.Add(Color.LightSteelBlue)
            mMonthColors.Add(Color.LightYellow)
            mMonthColors.Add(Color.LightCyan)
            mMonthColors.Add(Color.LightSeaGreen)
            Return mMonthColors
        End Get
    End Property

    Private mWeekCount As Integer
    Public Property WeekCount() As Integer
        Get
            Return mWeekCount
        End Get
        Set(ByVal value As Integer)
            mWeekCount = value
        End Set
    End Property

    Private mCellInfoList As List(Of List(Of DayCellInfo))
    Public Property CellInfoList() As List(Of List(Of DayCellInfo))
        Get
            Return mCellInfoList
        End Get
        Set(ByVal value As List(Of List(Of DayCellInfo)))
            mCellInfoList = value
        End Set
    End Property

    Private Sub InitList()

        mCellInfoList = New List(Of List(Of DayCellInfo))
        For weekindex = 0 To WeekCount
            Dim tmp = New List(Of DayCellInfo)
            For dayindex = 1 To 7
                tmp.Add(New DayCellInfo)
            Next
            mCellInfoList.Add(New List(Of DayCellInfo))
            mCellInfoList(mCellInfoList.Count - 1).AddRange(tmp)
        Next

    End Sub

End Class
