Public Class DVDLocalDVD

    Private mDVDLocalDivaTableTableAdapter = Nothing
    Public ReadOnly Property DVDLocalDivaTableTableAdapter() As DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
        Get
            If mDVDLocalDivaTableTableAdapter Is Nothing Then mDVDLocalDivaTableTableAdapter = New DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
            Return mDVDLocalDivaTableTableAdapter
        End Get
    End Property

    Private mDVDScanList = Nothing
    Public Property DVDScanList() As List(Of String)
        Get
            If mDVDScanList Is Nothing Then mDVDScanList = RealtimeDVDFlagList
            Return mDVDScanList
        End Get
        Set(value As List(Of String))
            mDVDScanList = value
        End Set
    End Property

    Private mRealtimeDVDFlagList = Nothing
    Public ReadOnly Property RealtimeDVDFlagList() As List(Of String)
        Get
            Dim rows = DVDLocalDivaTableTableAdapter.GetDataByDVDFlag(DVDLocalController.Computer)
            mRealtimeDVDFlagList = (From row In rows Select row.LocalDivaPath).ToList
            Return mRealtimeDVDFlagList
        End Get
    End Property

    Public Sub New()

        mScanFlag = False
        mDBUnRecordList = New List(Of String)
        DeletePathRecords()

    End Sub

    Public Shared Event RecordingDBEvent(txt As String)
    Public Shared Event CheckUploadEvent(txt As String)
    Public Shared Event RecordingDoneDBEvent()
    Public Shared Event CheckUploadDoneEvent()


    Public Sub RecordLocalDiva()

        '        Dim computer = Environment.MachineName
        ' if DVD path, then assume uploaded and flag DVD
        For Each item In DBUnRecordList
            Try
                RaiseEvent RecordingDBEvent(item)
                Dim DivaExperInfo = New DivaExperModel.DivaExperInfo(item)
                DVDLocalDivaTableTableAdapter.Insert(DivaExperInfo.NciUser, DivaExperInfo.Rxxxxx, DivaExperInfo.RunNum, DivaExperInfo.SerialNumber, DVDLocalController.Computer,
                    DivaExperInfo.Year, DivaExperInfo.DateYYYYMMDD, DivaExperInfo.ExperDate, item, "", DivaExperInfo.Checksum, DivaExperInfo.ExperDiskSpace, True, True, DivaExperInfo.UserAssignedFlag)
            Catch ex As Exception

            End Try
        Next
        RaiseEvent RecordingDoneDBEvent()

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
            '            If mDBDivaMissingOnline Is Nothing Then
            mDBDivaMissingOnline = New List(Of String)
                For Each item In RealtimeDVDFlagList
                    If Not System.IO.Directory.Exists(item) Then mDBDivaMissingOnline.add(item)
                Next
            '            End If
            Return mDBDivaMissingOnline
        End Get
    End Property

    Private mCurrentDivaDBList As List(Of String)
    Public Property CurrentDivaDBList() As List(Of String)
        Get
            Return mCurrentDivaDBList
        End Get
        Set(value As List(Of String))
            mCurrentDivaDBList = value
        End Set
    End Property

    Private mLastScanList As List(Of String)
    Public ReadOnly Property LastScanList As List(Of String)
        Get
            Return mLastScanList
        End Get
    End Property

    Private mRealtimeDBDVDInfoFlagList = Nothing
    Public ReadOnly Property RealtimeDBDVDInfoFlagList() As List(Of DVDLocalExperInfo)
        Get
            GetRealtimeDBDVDFlagList()
            Return mRealtimeDBDVDInfoFlagList
        End Get
    End Property

    ' xyzzy chk
    Private mRealtimeDBInfoList = Nothing
    Public ReadOnly Property RealtimeDBInfoList() As List(Of DVDLocalExperInfo)
        Get
            GetRealtimeDBList()
            Return mRealtimeDBInfoList
        End Get
    End Property

    Private Sub GetRealtimeDBDVDFlagList()

        Dim rows = DVDLocalDivaTableTableAdapter.GetDataByDVDFlag(DVDLocalController.Computer)
        mRealtimeDBDVDInfoFlagList = (From row In rows Select New DVDLocalExperInfo(row.LocalDivaPath, row.Checksum, row.FcsUser, row.Rxxxxx)).ToList

    End Sub

    Private mRealtimeDBDVDFlagList = Nothing
    Public ReadOnly Property RealtimeDBDVDFlagList() As List(Of String)
        Get
            mRealtimeDBDVDFlagList = (From row In RealtimeDBDVDInfoFlagList Select row.FullPath).ToList
            Return mRealtimeDBDVDFlagList
        End Get
    End Property

    Private Sub GetRealtimeDBList()

        Dim rows = DVDLocalDivaTableTableAdapter.GetDataByDateOrder(DVDLocalController.Computer)
        mRealtimeDBInfoList = (From row In rows Select New DVDLocalExperInfo(row.LocalDivaPath, row.Checksum, row.FcsUser, row.Rxxxxx)).ToList

    End Sub
    ' xyzzy chk
    Private mRealtimeDBList = Nothing
    Public ReadOnly Property RealtimeDBList() As List(Of String)
        Get
            mRealtimeDBList = (From row In RealtimeDBInfoList Select row.FullPath).ToList
            Return mRealtimeDBList
        End Get
    End Property

    Private Sub SaveLastScan()

        mLastScanList = (From row In RealtimeDBDVDFlagList).Distinct.ToList

    End Sub

    Public Sub RefreshDVDDatabase()

        SaveLastScan()
        DVDLocalDivaTableTableAdapter.DeleteQueryAllComputer(DVDLocalController.Computer)

        DVDLocalUploadCheck = New DVDLocalUploadCheck(LastScanList)
        DVDLocalUploadCheck.ScanForUpload()
        For Each item In DVDLocalUploadCheck.ValidUploadList
            Try
                RaiseEvent RecordingDBEvent(item)
                Dim DivaExperInfo = New DivaExperModel.DivaExperInfo(item)
                If DVDLocalDivaTableTableAdapter.ScalarQueryChecksumCount(DVDLocalController.Computer, DivaExperInfo.Checksum) = 0 Then
                    DVDLocalDivaTableTableAdapter.Insert(DivaExperInfo.NciUser, DivaExperInfo.Rxxxxx, DivaExperInfo.RunNum, DivaExperInfo.SerialNumber, DVDLocalController.Computer,
                    DivaExperInfo.Year, DivaExperInfo.DateYYYYMMDD, DivaExperInfo.ExperDate, item, "", DivaExperInfo.Checksum, DivaExperInfo.ExperDiskSpace, True, True, DivaExperInfo.UserAssignedFlag)
                End If
            Catch ex As Exception

            End Try
        Next

        For Each item In DVDLocalUploadCheck.MissingFromServerList
            Try
                RaiseEvent RecordingDBEvent(item)
                Dim DivaExperInfo = New DivaExperModel.DivaExperInfo(item)

                If DVDLocalDivaTableTableAdapter.ScalarQueryChecksumCount(DVDLocalController.Computer, DivaExperInfo.Checksum) = 0 Then
                    DVDLocalDivaTableTableAdapter.Insert(DivaExperInfo.NciUser, DivaExperInfo.Rxxxxx, DivaExperInfo.RunNum, DivaExperInfo.SerialNumber, DVDLocalController.Computer,
                        DivaExperInfo.Year, DivaExperInfo.DateYYYYMMDD, DivaExperInfo.ExperDate, item, "", DivaExperInfo.Checksum, DivaExperInfo.ExperDiskSpace, False, True, DivaExperInfo.UserAssignedFlag)
                End If
            Catch ex As Exception

            End Try
        Next

        DVDLocalUploadCheck = New DVDLocalUploadCheck(CurrentDivaDBList)
        DVDLocalUploadCheck.ScanForUpload()
        For Each item In DVDLocalUploadCheck.ValidUploadList
            Try
                RaiseEvent RecordingDBEvent(item)
                Dim DivaExperInfo = New DivaExperModel.DivaExperInfo(item)
                If DVDLocalDivaTableTableAdapter.ScalarQueryChecksumCount(DVDLocalController.Computer, DivaExperInfo.Checksum) = 0 Then
                    DVDLocalDivaTableTableAdapter.Insert(DivaExperInfo.NciUser, DivaExperInfo.Rxxxxx, DivaExperInfo.RunNum, DivaExperInfo.SerialNumber, DVDLocalController.Computer,
                    DivaExperInfo.Year, DivaExperInfo.DateYYYYMMDD, DivaExperInfo.ExperDate, item, "", DivaExperInfo.Checksum, DivaExperInfo.ExperDiskSpace, True, False, DivaExperInfo.UserAssignedFlag)
                End If
            Catch ex As Exception

            End Try
        Next

        For Each item In DVDLocalUploadCheck.MissingFromServerList
            Try
                RaiseEvent RecordingDBEvent(item)
                Dim DivaExperInfo = New DivaExperModel.DivaExperInfo(item)
                If DVDLocalDivaTableTableAdapter.ScalarQueryChecksumCount(DVDLocalController.Computer, DivaExperInfo.Checksum) = 0 Then
                    DVDLocalDivaTableTableAdapter.Insert(DivaExperInfo.NciUser, DivaExperInfo.Rxxxxx, DivaExperInfo.RunNum, DivaExperInfo.SerialNumber, DVDLocalController.Computer,
                    DivaExperInfo.Year, DivaExperInfo.DateYYYYMMDD, DivaExperInfo.ExperDate, item, "", DivaExperInfo.Checksum, DivaExperInfo.ExperDiskSpace, False, False, DivaExperInfo.UserAssignedFlag)
                End If
            Catch ex As Exception

            End Try
        Next


    End Sub



    Public Sub DeletePathRecords()

        For Each item In DBDivaMissingOnline
            Try
                DVDLocalDivaTableTableAdapter.DeleteRecordQuery(DVDLocalController.Computer, item)
            Catch ex As Exception

            End Try
        Next

    End Sub

    Private mDBUnRecordList = Nothing
    Public ReadOnly Property DBUnRecordList() As List(Of String)
        Get
            '            If mDBUnRecordList Is Nothing Then
            '                mDBUnRecordList = DVDScanList.Except(RealtimeDVDFlagList).ToList
            mDBUnRecordList = DVDScanList.Where(Function(p) Not RealtimeDVDFlagList.Any(Function(p2) p2.Trim = p.Trim)).ToList
            '            End If
            Return mDBUnRecordList
        End Get
    End Property

    Private mDVDAssignedUserList = Nothing
    Public ReadOnly Property DVDAssignedUserList() As List(Of String)
        Get
            If mDVDAssignedUserList Is Nothing Then
                Dim rows = DVDLocalDivaTableTableAdapter.GetDataByDateOrder(DVDLocalController.Computer)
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

    Private mDVDLocalUploadCheck = DVDLocalUploadCheck
    Public Property DVDLocalUploadCheck() As DVDLocalUploadCheck
        Get
            Return mDVDLocalUploadCheck
        End Get
        Set(value As DVDLocalUploadCheck)
            mDVDLocalUploadCheck = value
        End Set
    End Property


    Private mDVDUploadedRunList = Nothing
    Public ReadOnly Property DVDUploadedRunList() As List(Of String)
        Get
            DVDLocalUploadCheck = New DVDLocalUploadCheck(DVDScanList)
            DVDLocalUploadCheck.ScanForUpload()
            Return DVDLocalUploadCheck.ValidUploadList
        End Get
    End Property

    Public Sub Prune(pruneDVDFlag As Boolean)

        If pruneDVDFlag Then
            Dim prune = RealtimeDVDFlagList.Where(Function(p) Not DVDScanList.Any(Function(p2) p2.Trim = p.Trim)).ToList
            For Each item In prune
                DVDLocalDivaTableTableAdapter.DeleteRecordQuery(DVDLocalController.Computer, item)
            Next
        End If


    End Sub
End Class
