Public Class DivaRestoreDatesX

    Private mCurrentYear As String
    Public ReadOnly Property CurrentYear() As String
        Get
            Return mCurrentYear
        End Get
    End Property

    Public Sub New(year As String)

        mCurrentYear = year
        mDivaRestoreYear = New DivaRestoreYearX(year)

    End Sub

    Public Class DateInfoComparer

        Implements IComparer(Of DateInfo)

        Public Function Compare(x As DateInfo, y As DateInfo) As Integer Implements IComparer(Of DateInfo).Compare
            Return New CaseInsensitiveComparer().Compare(
                         y.ExperDate, x.ExperDate)
        End Function
    End Class

    Public Class DateInfo

        Private mFullPath As String
        Public ReadOnly Property FullPath As String
            Get
                Return mFullPath
            End Get
        End Property

        Private mExperDate As String
        Public ReadOnly Property ExperDate As String
            Get
                Return mExperDate
            End Get
        End Property
        Public Sub New(path As String)

            mFullPath = path
            mExperDate = System.IO.Path.GetFileNameWithoutExtension(path)

        End Sub

    End Class

    Private mUniqueDates = Nothing
    Public ReadOnly Property UniqueDates As List(Of String)
        Get
            If mUniqueDates Is Nothing Then SortByDate()
            Return mUniqueDates
        End Get
    End Property

    Private Sub SortByDate()

        Dim tmp = New List(Of String)
        mUniqueDates = New List(Of String)
        For Each newitem In DateInfoList
            If Not mUniqueDates.Contains(newitem.ExperDate) Then mUniqueDates.Add(newitem.ExperDate)
            tmp.Add(newitem.FullPath)
        Next

        mDivaRestoreDatePathList = New List(Of String)
        For Each sorteditem In tmp
            mDivaRestoreDatePathList.add(sorteditem)
        Next

    End Sub

    Public Sub LoadDataInfoList()

        mDateInfoList = New List(Of DateInfo)

        For Each item In DivaRestoreDatePathList
            mDateInfoList.Add(New DateInfo(item))
        Next
        mDateInfoList.Sort(New DateInfoComparer)

    End Sub

    Private mDateInfoList = Nothing
    Public ReadOnly Property DateInfoList() As List(Of DateInfo)
        Get
            If mDateInfoList Is Nothing Then LoadDataInfoList()
            Return mDateInfoList
        End Get
    End Property

    Private mDivaRestoreYear As DivaRestoreYearX
    Public ReadOnly Property DivaRestoreYear() As DivaRestoreYearX
        Get
            Return mDivaRestoreYear
        End Get
    End Property

    Private mDivaScanThread As Threading.Thread
    Public Property DivaScanThread() As Threading.Thread
        Get
            Return mDivaScanThread
        End Get
        Set(ByVal value As Threading.Thread)
            mDivaScanThread = value
        End Set
    End Property
    ' dgp rev 8/31/2010 
    Public Sub LaunchScanDates()

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanDates))
        DivaScanThread.Name = "Scan Year"
        DivaScanThread.Start()

    End Sub

    Public Event ScanEvent(status As String)
    Public Event ScanDateEvent(status As String)
    Public Event ScanDatesDoneEvent(cnt As Integer)


    Private mDivaRestoreDatePathList = Nothing
    Public ReadOnly Property DivaRestoreDatePathList() As List(Of String)
        Get
            If mDivaRestoreDatePathList Is Nothing Then LoadDatesList()
            Return mDivaRestoreDatePathList
        End Get
    End Property

    Private Sub LoadDatesList()

        mDivaRestoreDatePathList = New List(Of String)
        For Each item In DivaRestoreYear.DivaRestoreByYearPathList
            Try
                Dim info = System.IO.Directory.GetParent(System.IO.Directory.GetParent(item).FullName).FullName
                If Not mDivaRestoreDatePathList.contains(info) Then mDivaRestoreDatePathList.add(info)
            Catch ex As Exception

            End Try
        Next

    End Sub


    Public Sub ScanDates()

        mDivaRestoreDatePathList = New List(Of String)
        For Each root In DivaRestoreYear.DivaRestoreByYearPathList
            For Each user In System.IO.Directory.GetDirectories(root)
                RaiseEvent ScanEvent(user)
                Try
                    mDivaRestoreDatePathList.Add(user)
                    RaiseEvent ScanDateEvent(user)
                Catch ex As Exception

                End Try
            Next
        Next
        SortByDate()
        RaiseEvent ScanDatesDoneEvent(mDivaRestoreDatePathList.Count)

    End Sub

End Class
