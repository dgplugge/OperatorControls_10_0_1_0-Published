Imports HelperClasses

Public Class DivaLocalArchiveToServers

    Private mSourceDivaPath As String
    Public ReadOnly Property SourceDivaPath() As String
        Get
            Return mSourceDivaPath
        End Get
    End Property

    Private mSourceDivaPathList As List(Of String)
    Public ReadOnly Property SourceDivaPathList() As List(Of String)
        Get
            Return mSourceDivaPathList
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mSourceDivaPathList = lst
        mSourceDivaPath = mSourceDivaPathList(0)

    End Sub

    Public Sub New(lst As ArrayList)

        mSourceDivaPathList = New List(Of String)
        For Each item In lst
            mSourceDivaPathList.Add(item)
        Next

        mSourceDivaPath = mSourceDivaPathList(0)

    End Sub

    ' dgp fghhg Archive
    Public Sub New(path As String)

        mSourceDivaPath = path
        mSourceDivaPathList = New List(Of String)
        mSourceDivaPathList.Add(path)

    End Sub

    Private mFcsRunScanThread As Threading.Thread
    Public ReadOnly Property FcsRunScanThread As Threading.Thread
        Get
            Return mFcsRunScanThread
        End Get
    End Property

    Public Event DivaFoundEvent(path As String)
    Public Event DivaScanDoneEvent(cnt As Integer)

    Private mTestRoots As List(Of String)
    Public ReadOnly Property TestRoots() As List(Of String)
        Get
            If mTestRoots Is Nothing Then
                mTestRoots = New List(Of String)
                mTestRoots.Add("D:\TestServerDivaRoots\DivaRoot1")
                mTestRoots.Add("D:\TestServerDivaRoots\DivaRoot2")
            End If
            Return mTestRoots
        End Get
    End Property

    Private mTransferCount As Integer
    Public ReadOnly Property TransferCount() As Integer
        Get
            Return mTransferCount
        End Get
    End Property

    ' dgp rev 3/10/09 
    Private mTransferErrorCount As Integer
    Public ReadOnly Property TransferErrorCount() As Integer
        Get
            Return mTransferErrorCount
        End Get
    End Property


    Private mSuccessfulCount As Integer
    Public ReadOnly Property SuccessfulCount() As Integer
        Get
            Return mSuccessfulCount
        End Get
    End Property

    ' dgp fghhg
    Private mArchiveTargetPath = Nothing
    Public ReadOnly Property ArchiveTargetPath() As DivaArchiveDatabase.ArchiveTargetPath
        Get
            If mArchiveTargetPath Is Nothing Then mArchiveTargetPath = New DivaArchiveDatabase.ArchiveTargetPath(SourceDivaPath)
            Return mArchiveTargetPath
        End Get
    End Property

    ' use delegates for Repeat
    Delegate Sub UploadFileEvent(ByVal Xname As String)
    Public Event UploadEventHandler As UploadFileEvent

    ' use delegates for Repeat
    Delegate Sub TransferProgressEventHandler(idx As Integer, total As Integer)
    Public Event TransferProgressEvent As TransferProgressEventHandler

    ' use delegates for Repeat
    Delegate Sub UploadDoneEventHandler(count As Integer, total As Integer)
    Public Event UploadDoneEvent As UploadDoneEventHandler

    Public Event InitLoopEvent(cnt As Integer)
    Public Event UpdateLoopEvent()
    Public Event InitTransferEvent(cnt As Integer)
    Public Event UpdateTransferEvent()

    Private mCurrentIndex As Integer
    Public Property CurrentIndex() As Integer
        Get
            Return mCurrentIndex
        End Get
        Set(ByVal value As Integer)
            mCurrentIndex = value
        End Set
    End Property

    Private mCurrentArchiveLog As DivaArchiveLog

    Public Property CurrentArchiveLog() As DivaArchiveLog
        Get
            Return mCurrentArchiveLog
        End Get
        Set(ByVal value As DivaArchiveLog)
            mCurrentArchiveLog = value
        End Set
    End Property

    Public Sub DivaArchiveLoop()

        ' dgp fghhg Archive
        ' dgp rev 3/10/09 make sure the source exists
        mSuccessfulCount = 0
        mTransferErrorCount = 0

        Dim SrcFil
        Dim DestFil As String

        mTransferCount = System.IO.Directory.GetFiles(SourceDivaPath).Length
        RaiseEvent UploadEventHandler(String.Format("{0} Transfer...", ArchiveTargetPath.ArchiveCurrentTargetDirectoryList(CurrentIndex)))
        Dim tot = System.IO.Directory.GetFiles(SourceDivaPath).Length
        Dim idx = 0
        RaiseEvent InitTransferEvent(tot)
        If Utility.Create_Tree(ArchiveTargetPath.ArchiveCurrentTargetDirectoryList(CurrentIndex)) Then
            For Each SrcFil In System.IO.Directory.GetFiles(SourceDivaPath)
                RaiseEvent UploadEventHandler(System.IO.Path.GetFileName(SrcFil))
                idx += 1
                RaiseEvent TransferProgressEvent(idx, tot)
                DestFil = System.IO.Path.Combine(ArchiveTargetPath.ArchiveCurrentTargetDirectoryList(CurrentIndex), System.IO.Path.GetFileName(SrcFil))
                Try
                    System.IO.File.Copy(SrcFil, DestFil, True)
                    RaiseEvent UpdateTransferEvent()
                    mSuccessfulCount += 1
                Catch ex As Exception
                    mTransferErrorCount += 1
                End Try
            Next
            CurrentArchiveLog = New DivaArchiveLog(SourceDivaPath, ArchiveTargetPath.ArchiveCurrentTargetDirectoryList(CurrentIndex))
            CurrentArchiveLog.RecordUpload()
        End If

    End Sub

    Public Function VerifyTransfer() As Boolean

        VerifyTransfer = False
        If (Not System.IO.Directory.Exists(ArchiveTargetPath.ArchiveCurrentTargetDirectoryList(ArchiveTargetPath.IsilonIndex))) Then Exit Function

        Return CompareDivaExper(New DivaExper(SourceDivaPath), New DivaExper(ArchiveTargetPath.ArchiveCurrentTargetDirectoryList(ArchiveTargetPath.IsilonIndex)))

    End Function

    Private Function CompareDivaExper(divaExper1 As DivaExper, divaExper2 As DivaExper) As Boolean

        CompareDivaExper = divaExper1.Checksum = divaExper2.Checksum

    End Function

    Private mFullDivaTableTableAdapter = Nothing
    Public ReadOnly Property FullDivaTableTableAdapter() As DivaArchiveDatabase.ArchiveDataSetTableAdapters.FullDivaTableTableAdapter
        Get
            If mFullDivaTableTableAdapter Is Nothing Then mFullDivaTableTableAdapter = New DivaArchiveDatabase.ArchiveDataSetTableAdapters.FullDivaTableTableAdapter
            Return mFullDivaTableTableAdapter
        End Get
    End Property

    Private mFullDivaTable As DBTableClasses.FullDivaTable
    Public Property CurrentFullDivaTable() As DBTableClasses.FullDivaTable
        Get
            Return mFullDivaTable
        End Get
        Set(ByVal value As DBTableClasses.FullDivaTable)
            mFullDivaTable = value
        End Set
    End Property

    ' dgp fghhg
    Public Sub DivaArchive()

        RaiseEvent InitLoopEvent(ArchiveTargetPath.ArchiveRootCount)
        For idx = 0 To ArchiveTargetPath.ArchiveRootCount - 1
            CurrentIndex = idx
            RaiseEvent UpdateLoopEvent()

            If Utility.Create_Tree(ArchiveTargetPath.ArchiveCurrentTargetDirectoryList(CurrentIndex)) Then
                DivaArchiveLoop()
            End If
        Next

        ' dgp xyzzy log in database if compare successful
        Try
            If VerifyTransfer() Then
                '                CurrentFullDivaTable = New DBTableClasses.FullDivaTable(ArchiveTargetPath.DatabaseLogPath)
                FullDivaTableTableAdapter.Insert(CurrentArchiveLog.NihUser, CurrentArchiveLog.Rxxxxx,
                                                 CurrentArchiveLog.Cytometer, CurrentArchiveLog.DateYYYY,
                                                 CurrentArchiveLog.RunNumber, CurrentArchiveLog.DateYYYYMMDD,
                                                 CurrentArchiveLog.NormalDate, CurrentArchiveLog.ServerPath)
            End If
        Catch ex As Exception

        End Try

        '        FlowServer.CloseLog()
    End Sub

    ' dgp fghhg
    Private Sub DivaAchiveMasterLoop()

        For Each item In SourceDivaPathList
            mSourceDivaPath = item
            mArchiveTargetPath = New DivaArchiveDatabase.ArchiveTargetPath(item)
            If mArchiveTargetPath.AssignedUserFlag Then DivaArchive()
        Next
        Dim attempts = System.IO.Directory.GetFiles(ArchiveTargetPath.DatabaseLogPath).Count
        Dim total = System.IO.Directory.GetFiles(SourceDivaPath).Count

        RaiseEvent UploadDoneEvent(attempts, total)

    End Sub

    Public Sub LaunchDivaArchive()

        mFcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf DivaAchiveMasterLoop))
        mFcsRunScanThread.Name = "Diva Archive"
        mFcsRunScanThread.Start()

    End Sub

End Class
