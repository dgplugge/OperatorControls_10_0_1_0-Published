Imports System.IO
Imports LocalServerModel
Imports LocalServerView
Imports Microsoft.VisualBasic.Devices
Imports ServerDataStorageModel

Public Class ScanLocalFcsPresenter

    Private mFcsLocalScanView = Nothing
    Public ReadOnly Property FcsLocalScanView() As LocalServerView.FcsLocalScanView
        Get
            If mFcsLocalScanView Is Nothing Then mFcsLocalScanView = New LocalServerView.FcsLocalScanView
            Return mFcsLocalScanView
        End Get
    End Property

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Public Sub OpenPresenter()

        AddHandler FcsLocalScanView.LoadEvent, AddressOf FcsLocalScanViewLoadEventHandler
        AddHandler FcsLocalScanView.ScanDriveEvent, AddressOf FcsLocalScanViewScanDriveEventHandler
        AddHandler FcsLocalScanView.RecordPathOnlyEvent, AddressOf FcsLocalScanViewRecordPathOnlyEventHandler
        AddHandler FcsLocalScanView.RecordInfoEvent, AddressOf FcsRunLocalScanViewRecordInfoEventHandler
        AddHandler FcsLocalScanView.RecordChecksumEvent, AddressOf FcsRunLocalScanViewRecordChecksumEventHandler
        AddHandler FcsLocalScanView.AbortEvent, AddressOf FcsRunLocalScanViewAbortEventHandler
        AddHandler FcsLocalScanView.DriveEvent, AddressOf FcsRunLocalScanViewDriveEventHandler
        AddHandler FcsLocalScanView.FcsInfoEvent, AddressOf DivaLocalScanViewFcsInfoEventHandler
        AddHandler FcsLocalScanView.CalcChecksumEvent, AddressOf FcsRunLocalScanViewCalcChecksumEventHandler
        AddHandler FcsLocalScanView.UserScanEvent, AddressOf FcsRunLocalScanViewUserScanEventHandler
        AddHandler FcsLocalScanView.RecordUserEvent, AddressOf FcsRunLocalScanViewRecordUserEventHandler
        AddHandler FcsLocalScanView.ChangeListEvent, AddressOf FcsRunLocalScanViewChangeListEventHandler
        AddHandler FcsLocalScanView.ValidateDBEvent, AddressOf FcsRunLocalScanViewValidateDBEventHandler
        AddHandler FcsLocalScanView.RecordPurgeDBEvent, AddressOf FcsRunLocalScanViewRecordPurgeDBEventHandler
        FcsLocalScanView.Computer = Computer

        FcsLocalScanView.OpenForm()

    End Sub

    Private Sub FcsRunLocalScanViewRecordPurgeDBEventHandler()

        'LocalServerValidateDB = New LocalServerModel.LocalServerValidateDB

        'AddHandler LocalServerValidateDB.PurgeEvent, AddressOf LocalServerPurgeMissingPurgeEventHandle
        'AddHandler LocalServerValidateDB.PurgeDoneEvent, AddressOf LocalServerPurgeMissingPurgeDoneEventHandle

        'LocalServerValidateDB.ValidateDBPathsExist()


    End Sub

    Private mLocalServerValidateDB As LocalServerModel.LocalServerValidateDB = New LocalServerModel.LocalServerValidateDB
    Public Property LocalServerValidateDB() As LocalServerModel.LocalServerValidateDB
        Get
            Return mLocalServerValidateDB
        End Get
        Set(ByVal value As LocalServerModel.LocalServerValidateDB)
            mLocalServerValidateDB = value
        End Set
    End Property

    Private Sub FcsRunLocalScanViewValidateDBEventHandler()

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.ScanDevice

        LocalServerValidateDB = New LocalServerModel.LocalServerValidateDB

        AddHandler LocalServerValidateDB.ScanDBEvent, AddressOf LocalServerValidateDBScanDBEventHandler
        AddHandler LocalServerValidateDB.ScanDBMissingEntryEvent, AddressOf LocalServerValidateDBScanDBMissingEntryEventHandler
        AddHandler LocalServerValidateDB.ScanDBDoneEvent, AddressOf LocalServerValidateDBScanDBDoneEventHandler

        LocalServerValidateDB.LaunchValidateDBPathsExist()

    End Sub

    Private Sub LocalServerValidateDBScanDBDoneEventHandler(cnt As Integer)

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.NoAction

        FcsLocalScanView.Status = String.Format("Validation Done: Found {0}", cnt)
        FcsLocalScanView.Form.ReflectStatus()

        CommandAndListStatus()

    End Sub

    Private Sub LocalServerValidateDBScanDBMissingEntryEventHandler(path As String)

        FcsLocalScanView.Status = String.Format("Missing {0}", path)
        FcsLocalScanView.Form.ReflectStatus()

    End Sub

    Private Sub LocalServerValidateDBScanDBEventHandler(path As String)

        FcsLocalScanView.Status = String.Format("{0}", path)
        FcsLocalScanView.Form.ReflectStatus()

    End Sub

    Private Sub LocalServerPurgeMissingPurgeDoneEventHandle(cnt As Integer)

        FcsLocalScanView.Status = String.Format("Done purging - {0}", cnt)
        FcsLocalScanView.Form.ReflectStatus()

    End Sub

    Private Sub LocalServerPurgeMissingPurgeEventHandle(path As String)

        FcsLocalScanView.Status = String.Format("Purging {0}", path)
        FcsLocalScanView.Form.ReflectStatus()

    End Sub

    Private Sub FcsRunLocalScanViewRecordUserEventHandler()

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.RecordUser

        AddHandler LocalServerUserInfo.PathInsertedEvent, AddressOf ServerFcsRunRecordUserPathInsertedEventHandler
        AddHandler LocalServerUserInfo.RecordDoneEvent, AddressOf ServerFcsRunRecordUserRecordDoneEventHandler

        LocalServerUserInfo.LaunchRecordUserList()

    End Sub

    Private Sub ServerFcsRunRecordUserRecordDoneEventHandler(cnt As Integer)

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.NoAction

        FcsLocalScanView.Status = String.Format("Done recording {0} users {0}", cnt)
        FcsLocalScanView.Form.ReflectStatus()

        FcsRunInfoFlagsList = New FcsRunInfoFlagsList

        CommandAndListStatus()

    End Sub

    Private Sub ServerFcsRunRecordUserPathInsertedEventHandler(path As String)

        FcsLocalScanView.Status = String.Format("Record User {0}", path)
        FcsLocalScanView.Form.ReflectStatus()

    End Sub

    Private mLocalServerUserInfo As LocalServerModel.LocalServerUserInfo = New LocalServerModel.LocalServerUserInfo
    Public Property LocalServerUserInfo() As LocalServerModel.LocalServerUserInfo
        Get
            Return mLocalServerUserInfo
        End Get
        Set(ByVal value As LocalServerModel.LocalServerUserInfo)
            mLocalServerUserInfo = value
        End Set
    End Property

    Private Sub FcsRunLocalScanViewUserScanEventHandler()

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.ScanUser

        LocalServerUserInfo = New LocalServerModel.LocalServerUserInfo(FcsLocalScanView.CurrentComboFcsPathList)

        AddHandler LocalServerUserInfo.FcsRunPathEvent, AddressOf LocalServerUserInfoFcsRunPathEventHandler
        AddHandler LocalServerUserInfo.FcsRunProcessDoneEvent, AddressOf LocalServerUserInfoFcsRunProcessDoneEventHandler

        FcsLocalScanView.Status = String.Format("Reading {0} Xml Files", FcsLocalScanView.CurrentComboFcsPathList.Count)
        FcsLocalScanView.Form.ReflectStatus()

        LocalServerUserInfo.LaunchFcsUserInfoThread()

    End Sub

    Private Sub LocalServerUserInfoFcsRunProcessDoneEventHandler(cnt As Integer)

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.NoAction

        FcsLocalScanView.Status = String.Format("{0} User Scan Done", cnt)
        FcsLocalScanView.Form.ReflectStatus()

        CommandAndListStatus()

    End Sub

    Private Sub LocalServerUserInfoFcsRunPathEventHandler(mess As String)

        FcsLocalScanView.Status = String.Format("{0}", mess)
        FcsLocalScanView.Form.ReflectStatus()

    End Sub

    Private Sub ServerFcsRunRecordPathInsertedEventHandler(path As String)

        FcsLocalScanView.Status = path
        FcsLocalScanView.Form.ReflectStatus()

    End Sub

    Private mFcsRunInfoFlagsList As FcsRunInfoFlagsList = New FcsRunInfoFlagsList
    Public Property FcsRunInfoFlagsList() As FcsRunInfoFlagsList
        Get
            Return mFcsRunInfoFlagsList
        End Get
        Set(ByVal value As FcsRunInfoFlagsList)
            mFcsRunInfoFlagsList = value
        End Set
    End Property

    Private Sub ServerFcsRunRecordRecordDoneEventHandler(cnt As Integer)

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.NoAction

        FcsRunInfoFlagsList = New FcsRunInfoFlagsList

        FcsLocalScanView.Status = String.Format("{0} Record Done", cnt)
        FcsLocalScanView.Form.ReflectStatus()

        CommandAndListStatus()

    End Sub

    Private Sub FcsLocalScanViewRecordPathOnlyEventHandler()

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.RecordPath

        AddHandler LocalServerPaths.PathInsertedEvent, AddressOf ServerFcsRunRecordPathInsertedEventHandler
        AddHandler LocalServerPaths.RecordDoneEvent, AddressOf ServerFcsRunRecordRecordDoneEventHandler

        If LocalServerPaths.MissingList.Count = 0 Then
            FcsLocalScanView.Status = String.Format("Nothing to record")
            FcsLocalScanView.Form.ReflectStatus()
        Else
            FcsLocalScanView.Status = String.Format("{0} paths to record", LocalServerPaths.MissingList.Count)
            FcsLocalScanView.Form.ReflectStatus()
            LocalServerPaths.LaunchRecordPathList()
        End If

        CommandAndListStatus()

    End Sub

    Private mLocalServerFcsInfo As LocalServerFcsInfo = New LocalServerFcsInfo
    Public Property LocalServerFcsInfo() As LocalServerFcsInfo
        Get
            Return mLocalServerFcsInfo
        End Get
        Set(ByVal value As LocalServerFcsInfo)
            mLocalServerFcsInfo = value
        End Set
    End Property
    Private Sub ServerDivaRecordDivaInfoRecordDoneEventHandler(cnt As Integer)

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.NoAction

        FcsRunInfoFlagsList = New FcsRunInfoFlagsList

        LocalServerFcsInfo = New LocalServerFcsInfo(FcsRunInfoFlagsList.NullFcsRunInfoList(FcsLocalScanView.CurrentDrive))

        FcsLocalScanView.Status = String.Format("Done: {0} Xml Files Read", cnt)
        FcsLocalScanView.Form.ReflectStatus()

        CommandAndListStatus()

    End Sub

    Private Sub ServerDivaRecordDivaInfoPathInsertedEventHandler(path As String)

        FcsLocalScanView.Status = String.Format("{0}", path)
        FcsLocalScanView.Form.ReflectStatus()

    End Sub

    Private Sub FcsRunLocalScanViewRecordInfoEventHandler()

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.RecordFcsInfo

        AddHandler LocalServerFcsInfo.PathInsertedEvent, AddressOf ServerDivaRecordDivaInfoPathInsertedEventHandler
        AddHandler LocalServerFcsInfo.RecordDoneEvent, AddressOf ServerDivaRecordDivaInfoRecordDoneEventHandler

        FcsLocalScanView.Status = String.Format("Recording {0} experiments", LocalServerFcsInfo.UpdateFcsRunInfoList.Count)
        FcsLocalScanView.Form.ReflectStatus()

        LocalServerFcsInfo.LaunchRecordFcsRunInfoList()

    End Sub

    Private Sub ServerFcsRunRecordChecksumPathInsertedEventHandler(path As String)

        FcsLocalScanView.Status = String.Format("{0} checksum record", path)
        FcsLocalScanView.Form.ReflectStatus()

    End Sub

    Private Sub ServerFcsRunRecordChecksumRecordDoneEventHandler(cnt As Integer)

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.NoAction

        FcsRunInfoFlagsList = New FcsRunInfoFlagsList

        LocalServerChecksum = New LocalServerChecksum(FcsRunInfoFlagsList.NullChecksumList(FcsLocalScanView.CurrentDrive))

        FcsLocalScanView.Status = String.Format("{0} Recorded", cnt)
        FcsLocalScanView.Form.ReflectStatus()

        CommandAndListStatus()

    End Sub


    Private Sub FcsRunLocalScanViewRecordChecksumEventHandler()

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.RecordChecksum

        AddHandler LocalServerChecksum.PathInsertedEvent, AddressOf ServerFcsRunRecordChecksumPathInsertedEventHandler
        AddHandler LocalServerChecksum.RecordDoneEvent, AddressOf ServerFcsRunRecordChecksumRecordDoneEventHandler

        FcsLocalScanView.Status = String.Format("Recording {0} experiments", LocalServerChecksum.FcsRunRecordChecksumInfoList.Count)
        FcsLocalScanView.Form.ReflectStatus()

        LocalServerChecksum.LaunchRecordChecksumList()

    End Sub

    Private mLocalServerPaths As LocalServerModel.LocalServerPaths = New LocalServerPaths
    Public Property LocalServerPaths() As LocalServerModel.LocalServerPaths
        Get
            Return mLocalServerPaths
        End Get
        Set(ByVal value As LocalServerModel.LocalServerPaths)
            mLocalServerPaths = value
        End Set
    End Property

    Private Sub FcsRunLocalScanViewAbortEventHandler()

        Dim info = ""
        Select Case FcsLocalScanView.CurrentActionState
            Case TypeLibrary.LocalServerStates.LocalServerState.ScanDevice
                LocalServerPaths.AbortScanFlag = True
            Case TypeLibrary.LocalServerStates.LocalServerState.ScanFcsInfo
                LocalServerFcsInfo.AbortScanFlag = True
            Case TypeLibrary.LocalServerStates.LocalServerState.ScanChecksum
                LocalServerChecksum.AbortScanFlag = True
            Case TypeLibrary.LocalServerStates.LocalServerState.ScanUser
                LocalServerUserInfo.AbortScanFlag = True
            Case TypeLibrary.LocalServerStates.LocalServerState.RecordPath
                LocalServerPaths.AbortScanFlag = True
            Case TypeLibrary.LocalServerStates.LocalServerState.RecordFcsInfo
                LocalServerFcsInfo.AbortScanFlag = True
            Case TypeLibrary.LocalServerStates.LocalServerState.RecordChecksum
                LocalServerChecksum.AbortScanFlag = True
            Case TypeLibrary.LocalServerStates.LocalServerState.RecordUser
                LocalServerUserInfo.AbortScanFlag = True
            Case TypeLibrary.LocalServerStates.LocalServerState.Validate
                LocalServerValidateDB.AbortScanFlag = True
            Case TypeLibrary.LocalServerStates.LocalServerState.PurgeDB
                LocalServerValidateDB.AbortScanFlag = True
            Case TypeLibrary.LocalServerStates.LocalServerState.NoAction
        End Select

    End Sub

    Private Sub FcsRunLocalScanViewDriveEventHandler()

        CommandAndListStatus()

        FcsLocalScanView.Status = String.Format("{0} recorded on drive {1}",
                                           FcsRunInfoFlagsList.FcsRunPathFlagList.Count, FcsLocalScanView.CurrentDrive)
        FcsLocalScanView.Form.ReflectStatus()

    End Sub

    Private mLocalServerChecksum As LocalServerModel.LocalServerChecksum = New LocalServerChecksum
    Public Property LocalServerChecksum() As LocalServerModel.LocalServerChecksum
        Get
            Return mLocalServerChecksum
        End Get
        Set(ByVal value As LocalServerModel.LocalServerChecksum)
            mLocalServerChecksum = value
        End Set
    End Property

    Private Sub LocalServerCalcChecksumFcsRunPathEventHandler(path As String)

        FcsLocalScanView.Status = String.Format("{0} checksum", path)
        FcsLocalScanView.Form.ReflectStatus()

    End Sub

    Private Sub LocalServerCalcChecksumFcsRunProcessDoneEventHandler(cnt As Integer)

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.NoAction

        FcsLocalScanView.Status = String.Format("{0} checksums calculated", cnt)
        FcsLocalScanView.Form.ReflectStatus()

        FcsLocalScanView.RecordChecksumFlag = Not LocalServerChecksum.FcsRunRecordChecksumInfoList.Count = 0
        FcsLocalScanView.Form.ReflectRecordButton()

        CommandAndListStatus()

    End Sub

    Private Sub FcsRunLocalScanViewCalcChecksumEventHandler()

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.ScanChecksum

        LocalServerChecksum = New LocalServerChecksum(FcsLocalScanView.CurrentComboFcsPathList)

        AddHandler LocalServerChecksum.FcsRunPathEvent, AddressOf LocalServerCalcChecksumFcsRunPathEventHandler
        AddHandler LocalServerChecksum.FcsRunProcessDoneEvent, AddressOf LocalServerCalcChecksumFcsRunProcessDoneEventHandler

        FcsLocalScanView.Status = String.Format("Calculate {0} checksums", FcsLocalScanView.CurrentComboFcsPathList.Count)
        FcsLocalScanView.Form.ReflectStatus()

        LocalServerChecksum.LaunchFcsRunCalcChecksumThread()

    End Sub


    Private Sub CommandAndListStatus()

        ' xyzzy
        Select Case FcsLocalScanView.CurrentFlagState
            Case TypeLibrary.LocalServerStates.LocalFlagState.PathFlag
                FcsLocalScanView.CurrentComboFcsPathList = FcsRunInfoFlagsList.MissingList(FcsLocalScanView.CurrentDrive)
                FcsLocalScanView.RecordPathFlag = Not LocalServerPaths.MissingList.Count = 0

            Case TypeLibrary.LocalServerStates.LocalFlagState.FcsInfoFlag
                FcsLocalScanView.CurrentDBFcsPathList = FcsRunInfoFlagsList.NullFcsRunInfoList(FcsLocalScanView.CurrentDrive)
                FcsLocalScanView.CurrentComboFcsPathList = FcsLocalScanView.CurrentDBFcsPathList
                FcsLocalScanView.CurrentAddMissingToDBFcsPathList = New List(Of String)
                FcsLocalScanView.CurrentCullDBFcsPathList = New List(Of String)
                For Each item In LocalServerFcsInfo.UpdateFcsRunInfoList
                    If FcsLocalScanView.CurrentDBFcsPathList.Contains(item.FullRunPath) Then
                        FcsLocalScanView.CurrentAddMissingToDBFcsPathList.Add(item.FullRunPath)
                    End If
                Next
                FcsLocalScanView.RecordFcsInfoFlag = Not LocalServerFcsInfo.UpdateFcsRunInfoList.Count = 0

            Case TypeLibrary.LocalServerStates.LocalFlagState.ChecksumFlag

                FcsLocalScanView.CurrentDBFcsPathList = FcsRunInfoFlagsList.NullChecksumList(FcsLocalScanView.CurrentDrive)
                FcsLocalScanView.CurrentComboFcsPathList = FcsLocalScanView.CurrentDBFcsPathList
                FcsLocalScanView.CurrentAddMissingToDBFcsPathList = New List(Of String)
                FcsLocalScanView.CurrentCullDBFcsPathList = New List(Of String)
                For Each item In LocalServerChecksum.FcsRunRecordChecksumInfoList
                    If FcsLocalScanView.CurrentDBFcsPathList.Contains(item.FcsRunPath) Then
                        FcsLocalScanView.CurrentAddMissingToDBFcsPathList.Add(item.FcsRunPath)
                    End If
                Next

                FcsLocalScanView.RecordChecksumFlag = Not LocalServerChecksum.FcsRunRecordChecksumInfoList.Count = 0

            Case TypeLibrary.LocalServerStates.LocalFlagState.UserFlag

                FcsLocalScanView.CurrentDBFcsPathList = FcsRunInfoFlagsList.NullUserList(FcsLocalScanView.CurrentDrive)
                FcsLocalScanView.CurrentComboFcsPathList = FcsLocalScanView.CurrentDBFcsPathList
                FcsLocalScanView.CurrentAddMissingToDBFcsPathList = New List(Of String)
                FcsLocalScanView.CurrentCullDBFcsPathList = New List(Of String)
                For Each item In LocalServerUserInfo.UpdateFcsRunInfoList
                    If FcsLocalScanView.CurrentDBFcsPathList.Contains(item.FullRunPath) Then
                        FcsLocalScanView.CurrentAddMissingToDBFcsPathList.Add(item.FullRunPath)
                    End If
                Next
                ' Scan results of Null User list
                FcsLocalScanView.RecordUserFlag = Not LocalServerUserInfo.UpdateFcsRunInfoList.Count = 0

            Case TypeLibrary.LocalServerStates.LocalFlagState.NoFlag

                FcsLocalScanView.CurrentDBFcsPathList = FcsRunInfoFlagsList.DriveFcsRunInfoList(FcsLocalScanView.CurrentDrive)
                FcsLocalScanView.CurrentComboFcsPathList = FcsLocalScanView.CurrentDBFcsPathList
                FcsLocalScanView.CurrentAddMissingToDBFcsPathList = New List(Of String)
                FcsLocalScanView.CurrentCullDBFcsPathList = New List(Of String)
                For Each item In FcsRunInfoFlagsList.NewlyScannedFcsRunPathList
                    If Not FcsLocalScanView.CurrentDBFcsPathList.Contains(item) Then
                        FcsLocalScanView.CurrentAddMissingToDBFcsPathList.Add(item)
                        FcsLocalScanView.CurrentComboFcsPathList.Add(item)
                    End If
                Next
                For Each item In LocalServerValidateDB.OffLineRunList
                    If FcsLocalScanView.CurrentDBFcsPathList.Contains(item) Then
                        FcsLocalScanView.CurrentCullDBFcsPathList.Add(item)
                    End If
                Next

                FcsLocalScanView.RecordPathFlag = Not LocalServerPaths.MissingList.Count = 0

        End Select

        FcsLocalScanView.Form.ReflectDivaPathList()
        FcsLocalScanView.Form.ReflectCalcButton()
        FcsLocalScanView.Form.ReflectRecordButton()

    End Sub

    Private Sub FcsRunLocalScanViewChangeListEventHandler()

        CommandAndListStatus()

    End Sub

    Private Sub LocalServerGatherDoneProcessDoneEventHandler(cnt As Integer)

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.NoAction

        FcsLocalScanView.Status = String.Format("Done: {0} Diva Experiments Processed", cnt)
        FcsLocalScanView.Form.ReflectStatus()

        FcsLocalScanView.RecordFcsInfoFlag = Not cnt = 0
        FcsLocalScanView.Form.ReflectRecordButton()

        CommandAndListStatus()

    End Sub

    Private Sub LocalServerGatherFcsInfoPathEventHandler(path As String)

        FcsLocalScanView.Status = String.Format("{0}", path)
        FcsLocalScanView.Form.ReflectStatus()

    End Sub

    Private Sub DivaLocalScanViewFcsInfoEventHandler()

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.ScanFcsInfo

        LocalServerFcsInfo = New LocalServerFcsInfo(FcsLocalScanView.CurrentComboFcsPathList)

        AddHandler LocalServerFcsInfo.FcsRunPathEvent, AddressOf LocalServerGatherFcsInfoPathEventHandler
        AddHandler LocalServerFcsInfo.FcsRunProcessDoneEvent, AddressOf LocalServerGatherDoneProcessDoneEventHandler

        FcsLocalScanView.Status = String.Format("Reading {0} Xml Files", FcsLocalScanView.CurrentComboFcsPathList.Count)
        FcsLocalScanView.Form.ReflectStatus()

        LocalServerFcsInfo.LaunchFcsRunReaderThread()

    End Sub

    Private Sub ServerFcsRunStorageFcsXmlFoundEventHandle(path As String)

        FcsLocalScanView.FcsPath = path
        FcsLocalScanView.Form.ReflectDivaPath()

    End Sub

    Private Sub ServerFcsRunStorageScanDoneEventHandle(cnt As Integer)

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.NoAction

        FcsLocalScanView.Status = String.Format("Scan Done - found {0} paths", cnt)
        FcsLocalScanView.Form.ReflectStatus()

        FcsRunInfoFlagsList.NewlyScannedFcsRunPathList = LocalServerPaths.NewlyScannedFcsRunPathList

        CommandAndListStatus()

    End Sub

    Private Sub ServerFcsRunStorageCurrentScanEventHandle(path As String)

        FcsLocalScanView.Status = path
        FcsLocalScanView.Form.ReflectStatus()

    End Sub

    Private Sub FcsLocalScanViewScanDriveEventHandler()

        FcsLocalScanView.CurrentActionState = TypeLibrary.LocalServerStates.LocalServerState.ScanDevice

        FcsLocalScanView.Form.ReflectClearExperiments()

        FcsLocalScanView.RecordPathFlag = False
        FcsLocalScanView.Form.ReflectRecordButton()

        FcsLocalScanView.EnableAbortFlag = True
        FcsLocalScanView.Form.ReflectEnableAbortFlag()

        If Computer = "NCIDT-P180-V" Then
            '            ServerFcsRunStorage = New ServerDataStorageModel.ServerFcsRunStorage("D:\FcsRuns")
            LocalServerPaths = New LocalServerModel.LocalServerPaths("D:\")
        Else
            LocalServerPaths = New LocalServerModel.LocalServerPaths(String.Format("{0}:\", FcsLocalScanView.CurrentDrive))
        End If
        AddHandler LocalServerPaths.FcsXmlFoundEvent, AddressOf ServerFcsRunStorageFcsXmlFoundEventHandle
        AddHandler LocalServerPaths.CurrentScanEvent, AddressOf ServerFcsRunStorageCurrentScanEventHandle
        AddHandler LocalServerPaths.ScanDoneEvent, AddressOf ServerFcsRunStorageScanDoneEventHandle

        LocalServerPaths.LaunchFcsScanPathOnly()

    End Sub

    Private Sub FcsLocalScanViewLoadEventHandler()

        LocalServerPaths = New LocalServerModel.LocalServerPaths()

        FcsLocalScanView.DriveList = ServerDataStorageModel.ServerDataStorage.LocalDrives
        FcsLocalScanView.Form.ReflectDrives()

    End Sub



End Class
