Public Class FcsRunUserTracker

    Private mNciUser = Nothing
    Public ReadOnly Property NciUser() As String
        Get
            Return mNciUser
        End Get
    End Property

    Public Sub New(user As String, lst As List(Of String))

        mNciUser = user
        mFullFcsRunsTablePathList = lst

    End Sub

    Public Sub New(user As String)

        mNciUser = user

    End Sub

    'Private mFcsRunsWatcherTableTableAdapter As WatchersDataSetTableAdapters.FcsRunsWatcherTableTableAdapter
    'Public Property FcsRunsWatcherTableTableAdapter() As WatchersDataSetTableAdapters.FcsRunsWatcherTableTableAdapter
    '    Get
    '        Return mFcsRunsWatcherTableTableAdapter
    '    End Get
    '    Set(ByVal value As WatchersDataSetTableAdapters.FcsRunsWatcherTableTableAdapter)
    '        mFcsRunsWatcherTableTableAdapter = value
    '    End Set
    'End Property

    'Private mFcsWatcherLogTableAdapter As WatchersDataSetTableAdapters.FcsWatcherLogTableAdapter
    'Public Property FcsWatcherLogTableAdapter() As WatchersDataSetTableAdapters.FcsWatcherLogTableAdapter
    '    Get
    '        Return mFcsWatcherLogTableAdapter
    '    End Get
    '    Set(ByVal value As WatchersDataSetTableAdapters.FcsWatcherLogTableAdapter)
    '        mFcsWatcherLogTableAdapter = value
    '    End Set
    'End Property

    Private mFullFcsRunsTableTableAdapter As WatchersDataSetTableAdapters.FullFcsRunsTableTableAdapter
    Public Property FullFcsRunsTableTableAdapter() As WatchersDataSetTableAdapters.FullFcsRunsTableTableAdapter
        Get
            Return mFullFcsRunsTableTableAdapter
        End Get
        Set(ByVal value As WatchersDataSetTableAdapters.FullFcsRunsTableTableAdapter)
            mFullFcsRunsTableTableAdapter = value
        End Set
    End Property

    Private mOrmCytometerInfo = Nothing
    Public ReadOnly Property OrmCytometerInfo() As OrmCytometerInfoModel.OrmCytometerInfo
        Get
            If mOrmCytometerInfo Is Nothing Then mOrmCytometerInfo = New OrmCytometerInfoModel.OrmCytometerInfo
            Return mOrmCytometerInfo
        End Get
    End Property

    Private mActiveReservedRunsList = Nothing
    Public ReadOnly Property ActiveReservedRunsList() As List(Of String)
        Get
            If mActiveReservedRunsList Is Nothing Then

                Dim ActiveReservedRuns = OrmCytometerInfo.ActiveReservedRunsTableAdapter.GetDataByUserDays(NciUser)
                mActiveReservedRunsList = (From row In ActiveReservedRuns Select row.ReservedPath.Trim).ToList

            End If
            Return mActiveReservedRunsList
        End Get
    End Property

    'Private mFcsRunsWatcherTablePathList = Nothing
    'Public ReadOnly Property FcsRunsWatcherTablePathList() As List(Of String)
    '    Get
    '        If mFcsRunsWatcherTablePathList Is Nothing Then
    '            FcsRunsWatcherTableTableAdapter = New WatchersDataSetTableAdapters.FcsRunsWatcherTableTableAdapter
    '            Dim FcsRunsWatcherTableRows = FcsRunsWatcherTableTableAdapter.GetDataByUserAll(NciUser)
    '            mFcsRunsWatcherTablePathList = (From row In FcsRunsWatcherTableRows Select row.FcsRunPath).ToList
    '        End If
    '        Return mFcsRunsWatcherTablePathList
    '    End Get
    'End Property

    'Private mFcsWatcherLogPathList = Nothing
    'Public ReadOnly Property FcsWatcherLogPathList() As List(Of String)
    '    Get
    '        If mFcsWatcherLogPathList Is Nothing Then
    '            FcsWatcherLogTableAdapter = New WatchersDataSetTableAdapters.FcsWatcherLogTableAdapter
    '            Dim FcsWatcherLogRows = FcsWatcherLogTableAdapter.GetDataByUserAll(NciUser)
    '            mFcsWatcherLogPathList = (From row In FcsWatcherLogRows Select row.FcsFullPath).ToList
    '        End If
    '        Return mFcsWatcherLogPathList
    '    End Get
    'End Property

    Private mFullFcsRunsTablePathList = Nothing
    Public ReadOnly Property FullFcsRunsTablePathList() As List(Of String)
        Get
            If mFullFcsRunsTablePathList Is Nothing Then
                FullFcsRunsTableTableAdapter = New WatchersDataSetTableAdapters.FullFcsRunsTableTableAdapter
                Dim FullFcsRunsTableRows = FullFcsRunsTableTableAdapter.GetDataByUserTop10(NciUser)
                mFullFcsRunsTablePathList = (From row In FullFcsRunsTableRows Select row.FcsRunPath).ToList
            End If
            Return mFullFcsRunsTablePathList
        End Get
    End Property

    Private mAllDBPathList = Nothing
    Public ReadOnly Property AllDBPathList() As List(Of String)
        Get
            If mAllDBPathList Is Nothing Then
                '                Dim BothWatchers = FcsRunsWatcherTablePathList.Concat(FcsWatcherLogPathList).ToList.Distinct.ToList
                '                Dim WatchersAndReserve = ActiveReservedRunsList.Concat(BothWatchers).ToList.Distinct.ToList
                Dim WatchersAndReserve = ActiveReservedRunsList.ToList.Distinct.ToList
                mAllDBPathList = WatchersAndReserve.Concat(FullFcsRunsTablePathList).ToList.Distinct.ToList
            End If
            Return mAllDBPathList
        End Get
    End Property

    Private mScanReservedList = Nothing
    Public ReadOnly Property ScanReservedList() As List(Of String)
        Get
            If mScanReservedList Is Nothing Then
                mScanReservedList = New List(Of String)
                For Each item In ReserveRoots
                    If System.IO.Directory.Exists(item) Then
                        For Each reserve In System.IO.Directory.GetDirectories(item, "*reserved*")
                            mScanReservedList.Add(reserve)
                        Next
                    End If
                Next
            End If
            Return mScanReservedList
        End Get
    End Property

    Private mServerRoots = Nothing
    Public ReadOnly Property ServerRoots() As List(Of String)
        Get
            If mServerRoots Is Nothing Then
                mServerRoots = New List(Of String)
                mServerRoots.Add("\\NCI-02041777.nci.nih.gov\FcsRuns\FcsRun")
                mServerRoots.Add("\\NCI-02115264.nci.nih.gov\FCS Runs\FcsRun")
            End If
            Return mServerRoots
        End Get
    End Property

    Private Function UserFoundInServerRoots(user As String) As Boolean
        Dim users = New List(Of String)
        For Each item In ServerRoots
            users = (From row In System.IO.Directory.GetDirectories(item) Where row.Contains(user) Select row).ToList
            If users.Count > 0 Then
                mReserveRoots.add(users(0))
            End If
        Next
        Return mReserveRoots.count > 0
    End Function

    Private mReserveRoots = Nothing
    Public ReadOnly Property ReserveRoots() As List(Of String)
        Get
            If mReserveRoots Is Nothing Then
                mReserveRoots = New List(Of String)
                If UserFoundInServerRoots(NciUser) Then
                End If
            End If
            Return mReserveRoots
        End Get
    End Property

    Private mAllReserved = Nothing
    Public ReadOnly Property AllReserved() As List(Of String)
        Get
            If mAllReserved Is Nothing Then mAllReserved = AllDBPathList.Concat(ScanReservedList).ToList.Distinct.ToList
            Return mAllReserved
        End Get
    End Property

    Private mSortRunList = Nothing
    Public ReadOnly Property SortRunList() As List(Of String)
        Get
            If mSortRunList Is Nothing Then
                mSortRunList = AllDBPathList.Where(
                                    Function(x, RunNum) Long.TryParse(x.Substring(x.Length - 5), RunNum) And x.Substring(x.Length - 6, 1).ToLower.Equals("r") And
                                    Not x.ToLower.Contains("reserved")).
                                    OrderByDescending(Function(runname) runname.Substring(runname.Length - 5)).Take(10).
                                    Select(Function(x) System.IO.Path.GetFileNameWithoutExtension(x)).ToList.Distinct.ToList
            End If
            Return mSortRunList
        End Get
    End Property

    Public Sub GatherUserFromDB()

        If Not SortRunList.Count = 0 Then
            mLastRun = SortRunList(0)
            mLastNum = Long.Parse(mLastRun.Substring(mLastRun.Length - 5))
        End If

    End Sub

    Private mReservedItem As String
    Public Property ReservedItem() As String
        Get
            Return mReservedItem
        End Get
        Set(ByVal value As String)
            mReservedItem = value
        End Set
    End Property

    Private mReservedPath = Nothing
    Public ReadOnly Property ReservedPath() As String
        Get
            If mReservedPath Is Nothing Then
                mReservedPath = SortReserveList.Where(Function(x, Path) x.Contains(ReservedItem)).FirstOrDefault
            End If
            Return mReservedPath
        End Get
    End Property

    Private Sub CalculateNext()

        mNextNum = LastNum + 1
        For idx = 0 To ReserveNumList.Count
            If ReserveNumList.Contains(mNextNum) Then mNextNum += 1
        Next

    End Sub

    Private Sub CalculateLast()

        mLastNum = 0
        mLastRun = "N/A"
        If Not SortRunList.Count = 0 Then
            mLastRun = SortRunList(0)
            mLastNum = Long.Parse(mLastRun.Substring(mLastRun.Length - 5))
        End If

    End Sub


    Public Sub RescanUserRuns()

        Dim mFreshScanList = New List(Of String)
        Dim mFreshScanCombinedList = New List(Of String)
        For Each item In ReserveRoots
            If System.IO.Directory.Exists(item) Then
                For Each path In System.IO.Directory.GetDirectories(item)
                    mFreshScanList.Add(path)
                Next
            End If
        Next
        mFreshScanCombinedList = AllDBPathList.Concat(mFreshScanList).ToList.Distinct.ToList

    End Sub

    ' dgp xyzzy all reserved runs
    Private mSortReserveList = Nothing
    Public ReadOnly Property SortReserveList() As List(Of String)
        Get
            If mSortReserveList Is Nothing Then
                mSortReserveList = AllReserved.Where(Function(x, RunNum) Long.TryParse(x.Substring(x.Length - 5), RunNum) And RunNum > LastNum - 10 And x.Substring(x.Length - 6, 1).ToLower.Equals("r") And
                                                x.ToLower.Contains("reserved")).
                                                OrderByDescending(Function(runname) runname.Substring(runname.Length - 5)).ToList

            End If
            Return mSortReserveList
        End Get
    End Property

    Private mFcsUploadLogTableAdapter = Nothing
    Public ReadOnly Property FcsUploadLogTableAdapter() As OrmCytometerInfoModel.ReserveCytometerDataSetTableAdapters.FcsUploadLogTableAdapter
        Get
            If mFcsUploadLogTableAdapter Is Nothing Then mFcsUploadLogTableAdapter = New OrmCytometerInfoModel.ReserveCytometerDataSetTableAdapters.FcsUploadLogTableAdapter
            Return mFcsUploadLogTableAdapter
        End Get
    End Property

    Private mActiveReservedRunsTableAdapter = Nothing
    Public ReadOnly Property ActiveReservedRunsTableAdapter() As OrmCytometerInfoModel.ReserveCytometerDataSetTableAdapters.ActiveReservedRunsTableAdapter
        Get
            If mActiveReservedRunsTableAdapter Is Nothing Then mActiveReservedRunsTableAdapter = New OrmCytometerInfoModel.ReserveCytometerDataSetTableAdapters.ActiveReservedRunsTableAdapter
            Return mActiveReservedRunsTableAdapter
        End Get
    End Property

    Private mFullFcsRunTableAdapter = Nothing
    Public ReadOnly Property FullFcsRunTableAdapter() As OrmCytometerInfoModel.ReserveCytometerDataSetTableAdapters.FullFcsRunsTableTableAdapter
        Get
            If mFullFcsRunTableAdapter Is Nothing Then mFullFcsRunTableAdapter = New OrmCytometerInfoModel.ReserveCytometerDataSetTableAdapters.FullFcsRunsTableTableAdapter
            Return mFullFcsRunTableAdapter
        End Get
    End Property

    Public Sub ProcessReserveList()

        Dim rows = FcsUploadLogTableAdapter.GetDataByUser(NciUser)

        Dim info = rows.GroupBy(Function(x) x.Rxxxxx).[Select](Function(x) x.FirstOrDefault()).ToList
        Dim ReservesUploaded As List(Of String) = New List(Of String)
        For Each item In info
            ReservesUploaded.Add(item.Rxxxxx.ToString.Trim)
        Next

        Dim fullrows = FullFcsRunTableAdapter.GetDataByUser(NciUser)

        Dim fullinfo = fullrows.GroupBy(Function(x) x.RunName).[Select](Function(x) x.FirstOrDefault()).ToList
        For Each item In fullinfo
            Dim run = item.RunName.ToString.Trim
            If Not ReservesUploaded.Contains(run) Then ReservesUploaded.Add(run)
        Next


        Dim userlist = ActiveReservedRunsTableAdapter.GetDataByUserDays(NciUser)

        Dim available = userlist.GroupBy(Function(x) x.ReservedRunName).[Select](Function(x) x.FirstOrDefault()).ToList
        Dim AvailableReserves As List(Of String) = New List(Of String)
        For Each item In available
            AvailableReserves.Add(item.ReservedRunName.ToString.Trim)
        Next

        '        AvailableReserves.Add("R00414")
        mUnusedReserveList = AvailableReserves.Except(ReservesUploaded).ToList
        '        mUnusedReserveList.add("R00187")

    End Sub

    Private mUnusedReserveList = Nothing
    Public ReadOnly Property UnusedReserveList() As List(Of String)
        Get
            If mUnusedReserveList Is Nothing Then ProcessReserveList()
            Return mUnusedReserveList
        End Get
    End Property


    Private Sub CreateReserveList()

        mReserveNumList = New List(Of Integer)
        mReservedRxxxxxList = New List(Of String)
        For Each item In SortReserveList
            Try
                Dim num As Integer
                If Long.TryParse(item.Substring(item.Length - 5), num) Then
                    mReserveNumList.Add(num)
                    mReservedRxxxxxList.add(item.Substring(item.Length - 15))
                End If
            Catch ex As Exception

            End Try
        Next

    End Sub

    Private mReservedRxxxxxList = Nothing
    Public ReadOnly Property ReservedRxxxxxList() As List(Of String)
        Get
            If mReservedRxxxxxList Is Nothing Then CreateReserveList()
            Return mReservedRxxxxxList
        End Get
    End Property


    Private mReserveNumList = Nothing
    Public ReadOnly Property ReserveNumList() As List(Of Integer)
        Get
            If mReserveNumList Is Nothing Then CreateReserveList()
            Return mReserveNumList
        End Get
    End Property

    Private mLastRun = Nothing
    Public ReadOnly Property LastRun() As String
        Get
            If mLastRun Is Nothing Then CalculateLast()
            Return mLastRun
        End Get
    End Property

    Private mLastNum = Nothing
    Public ReadOnly Property LastNum() As Integer
        Get
            If mLastNum Is Nothing Then CalculateLast()
            Return mLastNum
        End Get
    End Property

    Private mNextNum = Nothing
    Public ReadOnly Property NextNum() As Integer
        Get
            If mNextNum Is Nothing Then CalculateNext()
            Return mNextNum
        End Get
    End Property

    Private mRunTrackerScan = Nothing
    Public ReadOnly Property RunTrackerScan() As RunTrackerScan
        Get
            If mRunTrackerScan Is Nothing Then mRunTrackerScan = New RunTrackerScan
            Return mRunTrackerScan
        End Get
    End Property

    ' dgp xyzzy
    Private Sub GatherList()

        'FcsRunsWatcherTableTableAdapter = New WatchersDataSetTableAdapters.FcsRunsWatcherTableTableAdapter
        'Dim FcsRunsWatcherTableRows = FcsRunsWatcherTableTableAdapter.GetDataByPathOnly
        'Dim FcsRunsWatcherTablePathList = (From row In FcsRunsWatcherTableRows Select row.FcsRunPath).ToList

        'FcsWatcherLogTableAdapter = New WatchersDataSetTableAdapters.FcsWatcherLogTableAdapter
        'Dim FcsWatcherLogRows = FcsWatcherLogTableAdapter.GetDataByWatcher2PathOnly
        'Dim FcsWatcherLogPathList = (From row In FcsWatcherLogRows Select row.FcsFullPath).ToList

        FullFcsRunsTableTableAdapter = New WatchersDataSetTableAdapters.FullFcsRunsTableTableAdapter
        Dim FullFcsRunsTableRows = FullFcsRunsTableTableAdapter.GetDataByFullFcsRunTablePathOnly
        Dim FullFcsRunsTablePathList = (From row In FullFcsRunsTableRows Select row.FcsRunPath).ToList

        'Dim BothWatchers = FcsRunsWatcherTablePathList.Concat(FcsWatcherLogPathList).ToList.Distinct.ToList
        '        Dim AllDBPathList = BothWatchers.Concat(FullFcsRunsTablePathList).ToList.Distinct.ToList
        Dim AllDBPathList = FullFcsRunsTablePathList.ToList.Distinct.ToList

        Dim RealDataScannedList = RunTrackerScan.AllDirectScanList()

        Dim MatchFlag = RealDataScannedList.All(Function(path) AllDBPathList.Contains(path))
        Dim OnlyInRealList = RealDataScannedList.Except(AllDBPathList).ToList
        Dim OnlyInDBList = (AllDBPathList.Except(RealDataScannedList)).ToList
        '        Dim WatchersNotFull = BothWatchers.Except(FullFcsRunsTablePathList).ToList

    End Sub


End Class
