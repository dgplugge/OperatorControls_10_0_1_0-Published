Public Class DVDLocalDiva

    Private mDVDLocalScanTableTableAdapter = Nothing
    Public ReadOnly Property DVDLocalScanTableTableAdapter() As DVDLocalDataSetTableAdapters.DVDLocalScanTableTableAdapter
        Get
            If mDVDLocalScanTableTableAdapter Is Nothing Then mDVDLocalScanTableTableAdapter = New DVDLocalDataSetTableAdapters.DVDLocalScanTableTableAdapter
            Return mDVDLocalScanTableTableAdapter
        End Get
    End Property

    'Private mComputer As String = Environment.MachineName
    'Public ReadOnly Property Computer() As String
    '    Get
    '        Return mComputer
    '    End Get
    'End Property

    Private mDVDScanList = Nothing
    Public Property DVDScanList() As List(Of String)
        Get
            If mDVDScanList Is Nothing Then mDVDScanList = RealtimeDBList
            Return mDVDScanList
        End Get
        Set(value As List(Of String))
            mDVDScanList = value
        End Set
    End Property

    Private mRealtimeDBUploadedList = Nothing
    Public ReadOnly Property RealtimeDBUploadedList() As List(Of String)
        Get
            mRealtimeDBUploadedList = New List(Of String)
            '            If Not DVDLocalScanTableTableAdapter.ScalarQueryComputerCount(DVDLocalController.Computer) = 0 Then
            Dim rows = DVDLocalScanTableTableAdapter.GetDataByUploadedFlag(DVDLocalController.Computer)
            mRealtimeDBUploadedList = (From row In rows Select row.LocalDivaPath).ToList
            '            End If
            Return mRealtimeDBUploadedList
        End Get
    End Property



    Private mRealtimeDBList = Nothing
    Public ReadOnly Property RealtimeDBList() As List(Of String)
        Get
            mRealtimeDBList = New List(Of String)
            If Not DVDLocalScanTableTableAdapter.ScalarQueryComputerCount(DVDLocalController.Computer) = 0 Then
                Dim rows = DVDLocalScanTableTableAdapter.GetDataByDateOrder(DVDLocalController.Computer)
                mRealtimeDBList = (From row In rows Select row.LocalDivaPath).ToList
            End If
            Return mRealtimeDBList
        End Get
    End Property

    Public Sub New()

        mScanFlag = False
        '        mDBUnRecordList = New List(Of String)
        DeletePathRecords()

    End Sub

    Public Shared Event RecordingDBEvent(txt As String)
    Public Shared Event CheckUploadEvent(txt As String)
    Public Shared Event RecordingDoneDBEvent()
    Public Shared Event CheckUploadDoneEvent()


    Public Sub RecordLocalDiva()

        DVDLocalUploadCheck = New DVDLocalUploadCheck(DBUnRecordList)
        DVDLocalUploadCheck.ScanForUpload()

        For Each item In DVDLocalUploadCheck.ValidUploadList
            Try
                RaiseEvent RecordingDBEvent(item)
                Dim DivaExperInfo = New DivaExperModel.DivaExperInfo(item)
                DVDLocalScanTableTableAdapter.Insert(DivaExperInfo.NciUser, DivaExperInfo.Rxxxxx, DivaExperInfo.RunNum, DivaExperInfo.SerialNumber, DVDLocalController.Computer,
                    DivaExperInfo.Year, DivaExperInfo.DateYYYYMMDD, DivaExperInfo.ExperDate, item, "", DivaExperInfo.Checksum, DivaExperInfo.ExperDiskSpace, True, False, DivaExperInfo.UserAssignedFlag)
            Catch ex As Exception

            End Try
        Next

        For Each item In DVDLocalUploadCheck.MissingFromServerList
            Try
                RaiseEvent RecordingDBEvent(item)
                Dim DivaExperInfo = New DivaExperModel.DivaExperInfo(item)
                DVDLocalScanTableTableAdapter.Insert(DivaExperInfo.NciUser, DivaExperInfo.Rxxxxx, DivaExperInfo.RunNum, DivaExperInfo.SerialNumber, DVDLocalController.Computer,
                    DivaExperInfo.Year, DivaExperInfo.DateYYYYMMDD, DivaExperInfo.ExperDate, item, "", DivaExperInfo.Checksum, DivaExperInfo.ExperDiskSpace, False, False, DivaExperInfo.UserAssignedFlag)
            Catch ex As Exception

            End Try
        Next

        RaiseEvent RecordingDoneDBEvent()

    End Sub

    Private mLastScanList As List(Of String)
    Public ReadOnly Property LastScanList As List(Of String)
        Get
            Return mLastScanList
        End Get
    End Property

    Private Sub SaveLastScan()

        mLastScanList = (From row In RealtimeDBList).Distinct.ToList

    End Sub

    Private mDVDLocalUploadCheck = DVDLocalUploadCheck
    Public Property DVDLocalUploadCheck() As DVDLocalUploadCheck
        Get
            Return mDVDLocalUploadCheck
        End Get
        Set(value As DVDLocalUploadCheck)
            mDVDLocalUploadCheck = value
        End Set
    End Property

    Public Sub RefreshDB()

        SaveLastScan()
        DVDLocalScanTableTableAdapter.DeleteQueryAllScanComputer(DVDLocalController.Computer)

        DVDLocalUploadCheck = New DVDLocalUploadCheck(LastScanList)
        DVDLocalUploadCheck.ScanForUpload()
        For Each item In DVDLocalUploadCheck.ValidUploadList
            Try
                RaiseEvent RecordingDBEvent(item)
                Dim DivaExperInfo = New DivaExperModel.DivaExperInfo(item)
                DVDLocalScanTableTableAdapter.Insert(DivaExperInfo.NciUser, DivaExperInfo.Rxxxxx, DivaExperInfo.RunNum, DivaExperInfo.SerialNumber, DVDLocalController.Computer,
                    DivaExperInfo.Year, DivaExperInfo.DateYYYYMMDD, DivaExperInfo.ExperDate, item, "", DivaExperInfo.Checksum, DivaExperInfo.ExperDiskSpace, True, False, DivaExperInfo.UserAssignedFlag)
            Catch ex As Exception

            End Try
        Next

        For Each item In DVDLocalUploadCheck.MissingFromServerList
            Try
                RaiseEvent RecordingDBEvent(item)
                Dim DivaExperInfo = New DivaExperModel.DivaExperInfo(item)
                DVDLocalScanTableTableAdapter.Insert(DivaExperInfo.NciUser, DivaExperInfo.Rxxxxx, DivaExperInfo.RunNum, DivaExperInfo.SerialNumber, DVDLocalController.Computer,
                    DivaExperInfo.Year, DivaExperInfo.DateYYYYMMDD, DivaExperInfo.ExperDate, item, "", DivaExperInfo.Checksum, DivaExperInfo.ExperDiskSpace, False, False, DivaExperInfo.UserAssignedFlag)
            Catch ex As Exception

            End Try
        Next

    End Sub

    ' xyzzy 
    Public Sub New(lst As List(Of String))

        mDVDScanList = (From row In lst).Distinct.ToList
        mScanFlag = True
        RecordLocalDiva()
        DeletePathRecords()

    End Sub

    Private Shared mScanFlag As Boolean = False
    Public Shared ReadOnly Property ScanFlag As Boolean
        Get
            Return mScanFlag
        End Get
    End Property

    Private mDBDivaMissingOnline = Nothing
    Public ReadOnly Property DBDivaMissingOnline() As List(Of String)
        Get
            If mDBDivaMissingOnline Is Nothing Then
                mDBDivaMissingOnline = New List(Of String)
                For Each item In RealtimeDBList
                    If Not System.IO.Directory.Exists(item) Then mDBDivaMissingOnline.add(item)
                Next
            End If
            Return mDBDivaMissingOnline
        End Get
    End Property

    Public Sub DeletePathRecords()

        For Each item In DBDivaMissingOnline
            Try
                DVDLocalScanTableTableAdapter.DeleteSingleRecordQuery(DVDLocalController.Computer, item)
            Catch ex As Exception

            End Try
        Next

    End Sub

    Private mDBUnRecordList = Nothing
    Public ReadOnly Property DBUnRecordList() As List(Of String)
        Get
            'If mDBUnRecordList Is Nothing Then
            '    mDBUnRecordList = DVDScanList.Except(RealtimeDBList).ToList
            'End If
            mDBUnRecordList = DVDScanList.Where(Function(p) Not RealtimeDBList.Any(Function(p2) p2 = p)).ToList
            Return mDBUnRecordList
        End Get
    End Property

    Private mDVDAssignedUserList = Nothing
    Public ReadOnly Property DVDAssignedUserList() As List(Of String)
        Get
            If mDVDAssignedUserList Is Nothing Then
                Dim rows = DVDLocalScanTableTableAdapter.GetDataByAssignedUser(DVDLocalController.Computer, False)
                mDVDAssignedUserList = (From row In rows Select row.LocalDivaPath).ToList
            End If
            Return mDVDAssignedUserList
        End Get
    End Property


    Private mDivaArchiveLogTableAdapter = Nothing
    Public ReadOnly Property DivaArchiveLogTableAdapter() As DVDLocalDataSetTableAdapters.DivaArchiveLogTableAdapter
        Get
            If mDivaArchiveLogTableAdapter Is Nothing Then mDivaArchiveLogTableAdapter = New DVDLocalDataSetTableAdapters.DivaArchiveLogTableAdapter
            Return mDivaArchiveLogTableAdapter
        End Get
    End Property

    Private mFullDivaTableTableAdapter = Nothing
    Public ReadOnly Property FullDivaTableTableAdapter() As DVDLocalDataSetTableAdapters.FullDivaTableTableAdapter
        Get
            If mFullDivaTableTableAdapter Is Nothing Then mFullDivaTableTableAdapter = New DVDLocalDataSetTableAdapters.FullDivaTableTableAdapter
            Return mFullDivaTableTableAdapter
        End Get
    End Property

    Public Sub ScanUploadedRun()

        mDVDUploadedRunList = New List(Of String)
        For Each item In DVDAssignedUserList
            RaiseEvent CheckUploadEvent(item)

            If System.IO.Directory.Exists(item) Then
                Dim tmp = New DivaExperModel.DivaExperInfo(item)
                Dim dblist = DivaArchiveLogTableAdapter.GetDataByUserRun(tmp.NciUser, tmp.Rxxxxx)
                If Not dblist.Count = 0 Then
                    mDVDUploadedRunList.add(item)
                    DVDLocalScanTableTableAdapter.UpdateQueryLocalUploaded(DVDLocalController.Computer, item)
                Else
                    Dim fdlist = FullDivaTableTableAdapter.GetDataByUserRun(tmp.NciUser, tmp.Rxxxxx)
                    If Not fdlist.Count = 0 Then
                        mDVDUploadedRunList.add(item)
                        DVDLocalScanTableTableAdapter.UpdateQueryLocalUploaded(DVDLocalController.Computer, item)
                    End If
                End If
            End If
        Next
        RaiseEvent CheckUploadDoneEvent()

    End Sub

    Private mDVDUploadedRunList = Nothing
    Public ReadOnly Property DVDUploadedRunList() As List(Of String)
        Get
            '            If mDVDUploadedRunList Is Nothing Then
            Dim rows = DVDLocalScanTableTableAdapter.GetDataByUploadedFlag(DVDLocalController.Computer)
            mDVDUploadedRunList = (From row In rows Select row.LocalDivaPath).ToList
            '            End If
            Return mDVDUploadedRunList
        End Get
    End Property

    Public Sub Prune(pruneDVDFlag As Boolean)

        If pruneDVDFlag Then
            Dim prune = RealtimeDBList.Where(Function(p) Not DVDScanList.Any(Function(p2) p2.Trim = p.Trim)).ToList
            For Each item In prune
                DVDLocalScanTableTableAdapter.DeleteSingleRecordQuery(DVDLocalController.Computer, item)
            Next
        End If


    End Sub


End Class
