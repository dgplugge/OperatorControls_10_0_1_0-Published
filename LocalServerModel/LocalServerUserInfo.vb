Imports ServerDataStorageDatabase.ServerDataStorageDataSetTableAdapters

Public Class LocalServerUserInfo

    Private mFcsRunPathList = Nothing
    Public ReadOnly Property FcsRunPathList() As List(Of String)
        Get
            Return mFcsRunPathList
        End Get
    End Property

    Public Sub New()

        mFcsRunPathList = New List(Of String)

    End Sub

    Public Sub New(lst As List(Of String))

        mFcsRunPathList = lst

    End Sub

    Public Event FcsRunPathEvent(path As String)
    Public Event FcsRunProcessDoneEvent(cnt As Integer)

    Private FcsRunScanThread As Threading.Thread
    ' dgp rev 8/31/2010 

    Public Sub LaunchFcsUserInfoThread()

        AbortScanFlag = False

        FcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf FcsRunReaderThread))
        FcsRunScanThread.Name = "Fcs Run Scanner"
        FcsRunScanThread.Start()

    End Sub

    Private mUpdateFcsRunInfoList As List(Of FcsRunInfo.FcsUserInfo) = New List(Of FcsRunInfo.FcsUserInfo)
    Public Property UpdateFcsRunInfoList() As List(Of FcsRunInfo.FcsUserInfo)
        Get
            Return mUpdateFcsRunInfoList
        End Get
        Set(ByVal value As List(Of FcsRunInfo.FcsUserInfo))
            mUpdateFcsRunInfoList = value
        End Set
    End Property

    Private mCurrentModFcsRun As FcsRunInfo.FcsUserInfo
    Public Property CurrentModFcsRun() As FcsRunInfo.FcsUserInfo
        Get
            Return mCurrentModFcsRun
        End Get
        Set(ByVal value As FcsRunInfo.FcsUserInfo)
            mCurrentModFcsRun = value
        End Set
    End Property

    Private mDatabaseLookupList As List(Of String)
    Public Property DatabaseLookupList() As List(Of String)
        Get
            Return mDatabaseLookupList
        End Get
        Set(ByVal value As List(Of String))
            mDatabaseLookupList = value
        End Set
    End Property

    Private mFcsRunInfo As FcsRunInfo.FcsRunInfo
    Public Property FcsRunInfo() As FcsRunInfo.FcsRunInfo
        Get
            Return mFcsRunInfo
        End Get
        Set(ByVal value As FcsRunInfo.FcsRunInfo)
            mFcsRunInfo = value
        End Set
    End Property

    Private mLocateByDateRxxxxx As FcsRunInfo.LocateByDateRun
    Public Property LocalByDateRxxxxx() As FcsRunInfo.LocateByDateRun
        Get
            Return mLocateByDateRxxxxx
        End Get
        Set(ByVal value As FcsRunInfo.LocateByDateRun)
            mLocateByDateRxxxxx = value
        End Set
    End Property

    Private mAbortScanFlag As Boolean
    Public Property AbortScanFlag() As Boolean
        Get
            Return mAbortScanFlag
        End Get
        Set(ByVal value As Boolean)
            mAbortScanFlag = value
        End Set
    End Property

    Public Sub FcsRunReaderThread()

        DatabaseLookupList = New List(Of String)
        UpdateFcsRunInfoList = New List(Of FcsRunInfo.FcsUserInfo)
        For Each item In FcsRunPathList
            If AbortScanFlag Then Exit For
            If System.IO.Directory.Exists(item) Then
                RaiseEvent FcsRunPathEvent(String.Format("checking {0}", item))
                CurrentModFcsRun = New FcsRunInfo.FcsUserInfo(item)
                If CurrentModFcsRun.ValidUser Then
                    RaiseEvent FcsRunPathEvent(String.Format("User: {0}", CurrentModFcsRun.NIHUser))
                    UpdateFcsRunInfoList.Add(CurrentModFcsRun)
                Else
                    RaiseEvent FcsRunPathEvent(String.Format("No User found"))
                    DatabaseLookupList.Add(item)
                End If
            End If
        Next
        RaiseEvent FcsRunPathEvent(String.Format("{0} Missing", DatabaseLookupList.Count))

        For Each item In DatabaseLookupList
            If AbortScanFlag Then Exit For
            RaiseEvent FcsRunPathEvent(String.Format("Rechecking {0}", item))
            FcsRunInfo = New FcsRunInfo.FcsRunInfo(item)
            Dim info = FcsRunInfo.Rxxxxx
            Dim info2 = FcsRunInfo.RunDateTime
            Dim info3 = Format(FcsRunInfo.RunDateTime, "yyyyMMdd")
            LocalByDateRxxxxx = New FcsRunInfo.LocateByDateRun(FcsRunInfo.RunDateTime, FcsRunInfo.Rxxxxx)
            If LocalByDateRxxxxx.FindDateRun = 1 Then
                CurrentModFcsRun = New FcsRunInfo.FcsUserInfo(item)
                CurrentModFcsRun.AssignUser(LocalByDateRxxxxx.NINUser)
                RaiseEvent FcsRunPathEvent(String.Format("User: {0}", CurrentModFcsRun.NIHUser))
                UpdateFcsRunInfoList.Add(CurrentModFcsRun)
            End If
        Next

        RaiseEvent FcsRunProcessDoneEvent(UpdateFcsRunInfoList.Count)

    End Sub

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Public Event PathInsertedEvent(path As String)
    Public Event RecordDoneEvent(cnt As Integer)
    Public Sub RecordUserList()

        For Each item In UpdateFcsRunInfoList
            If AbortScanFlag Then Exit For
            RaiseEvent PathInsertedEvent(item.FullRunPath)
            Try
                Dim info = LocalServerFcsRunInfoTableAdapter.UpdateQueryAssignUser(Computer, item.FullRunPath, item.NIHUser)
            Catch ex As Exception

            End Try
        Next
        RaiseEvent RecordDoneEvent(UpdateFcsRunInfoList.Count)

    End Sub

    Private DivaScanThread As Threading.Thread
    ' dgp rev 8/31/2010 
    Public Sub LaunchRecordUserList()

        AbortScanFlag = False

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf RecordUserList))
        DivaScanThread.Name = "Diva Scanner"
        DivaScanThread.Start()

    End Sub

    Private mLocalServerFcsRunInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerFcsRunInfoTableAdapter() As LocalServerFcsRunInfoTableAdapter
        Get
            If mLocalServerFcsRunInfoTableAdapter Is Nothing Then mLocalServerFcsRunInfoTableAdapter = New LocalServerFcsRunInfoTableAdapter
            Return mLocalServerFcsRunInfoTableAdapter
        End Get
    End Property

End Class
