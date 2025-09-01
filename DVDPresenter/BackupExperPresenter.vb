Imports DVDModel
Imports DVDView
Imports LocalConfigModel
Imports RemovableExperInfoDatabase.RemovableDataSetTableAdapters
Imports RemovableExperInfoModel

Public Class BackupExperPresenter

    Private mBackupExperView = Nothing
    Public ReadOnly Property BackupExperView() As DVDView.BackupExperView
        Get
            If mBackupExperView Is Nothing Then mBackupExperView = New DVDView.BackupExperView
            Return mBackupExperView
        End Get
    End Property

    Public Sub OpenPresenter()

        AddHandler BackupExperView.LoadEvent, AddressOf BackupExperViewLoadEventHandler
        AddHandler BackupExperView.SelectDriveEvent, AddressOf BackupExperViewSelectDriveEventHandler
        AddHandler BackupExperView.RecheckDrivesEvent, AddressOf BackupExperViewRecheckDrivesEventHandler
        AddHandler BackupExperView.LookupDriveEvent, AddressOf BackupExperViewLookupDriveEventHandler
        AddHandler BackupExperView.ScanDriveEvent, AddressOf BackupExperViewScanDriveEventHandler
        AddHandler BackupExperView.AbortScanEvent, AddressOf BackupExperViewAbortScanEventHandler
        AddHandler BackupExperView.RecordNewDataEvent, AddressOf BackupExperViewRecordNewDataEventHandler

        BackupExperView.OpenForm()

    End Sub

    Private Sub BackupExperViewRecheckDrivesEventHandler()

        BackupExperView.Status = String.Format("Checking status of local drives")
        BackupExperView.Form.ReflectStatus()

        DriveInfoLocal.RescanLocal()

        BackupExperView.RemovableDriveList = (From row In DriveInfoLocal.DriveInfoList Select row.DriveLetter).ToList
        BackupExperView.Form.ReflectDrives()

    End Sub

    Private Sub BackupExperViewAbortScanEventHandler()

        DVDLocalController.DVDLocalScan.AbortScanFlag = True

    End Sub

    Private mBackupInfoView As BackupInfoView
    Public Property BackupInfoView() As BackupInfoView
        Get
            Return mBackupInfoView
        End Get
        Set(ByVal value As BackupInfoView)
            mBackupInfoView = value
        End Set
    End Property

    Private mBackupExperInfo As BackupExperModel.BackupExperInfo
    Public Property BackupExperInfo() As BackupExperModel.BackupExperInfo
        Get
            Return mBackupExperInfo
        End Get
        Set(ByVal value As BackupExperModel.BackupExperInfo)
            mBackupExperInfo = value
        End Set
    End Property

    Public Event RecordBackupPathEvent(file As String)

    Private mBackupRecord As BackupExperModel.BackupRecord
    Public Property BackupRecord() As BackupExperModel.BackupRecord
        Get
            Return mBackupRecord
        End Get
        Set(ByVal value As BackupExperModel.BackupRecord)
            mBackupRecord = value
        End Set
    End Property

    Private Sub BackupExperViewRecordNewDataEventHandler()

        BackupExperView.Status = String.Format("Recording {0} paths", BackupExperView.MissingPathLists.Count)
        BackupExperView.Form.ReflectStatus()

        If BackupExperConfigTableAdapter.GetDataBySerial(CurrentDriveInfo.DriveSerialNumber).Count = 0 Then
            BackupInfoView = New BackupInfoView
            AddHandler BackupInfoView.LoadEvent, AddressOf BackupInfoViewLoadEventHandler
            BackupInfoView.OpenForm()
            Try
                BackupExperConfigTableAdapter.Insert(CurrentDriveInfo.DriveSerialNumber, CurrentDriveInfo.DriveInfo.VolumeLabel,
                                                 BackupInfoView.Description, CurrentDriveInfo.DriveInfo.DriveType,
                                                 CurrentDriveInfo.DriveInfo.DriveFormat,
                                                 CurrentDriveInfo.DriveInfo.TotalSize)
            Catch ex As Exception

            End Try
        End If

        BackupRecord = New BackupExperModel.BackupRecord(CurrentDriveInfo.DriveSerialNumber, BackupExperView.MissingPathLists)
        AddHandler BackupRecord.RecordBackupPathEvent, AddressOf BackupRecordRecordBackupPathEventHandler

        BackupRecord.RecordList()

        BackupExperViewLookupDriveEventHandler()

    End Sub

    Private Sub BackupRecordRecordBackupPathEventHandler(file As String)

        BackupExperView.Status = String.Format("Recording {0} ", file)
        BackupExperView.Form.ReflectStatus()


    End Sub

    Private Sub BackupInfoViewLoadEventHandler()

        BackupInfoView.SerialNumber = CurrentDriveInfo.DriveSerialNumber
        BackupInfoView.VolumeLabel = CurrentDriveInfo.DriveInfo.VolumeLabel
        BackupInfoView.DriveType = CurrentDriveInfo.DriveInfo.DriveType
        BackupInfoView.DriveFormat = CurrentDriveInfo.DriveInfo.DriveFormat
        BackupInfoView.TotalSize = CurrentDriveInfo.DriveInfo.TotalSize
        BackupInfoView.Form.ReflectInfo()

    End Sub

    Private mDVDLocalController As DVDModel.DVDLocalController
    Public Property DVDLocalController() As DVDModel.DVDLocalController
        Get
            Return mDVDLocalController
        End Get
        Set(ByVal value As DVDModel.DVDLocalController)
            mDVDLocalController = value
        End Set
    End Property

    Private Sub BackupExperViewScanDriveEventHandler()

        CurrentDriveInfo = DriveInfoLocal.DriveInfoList(BackupExperView.SelectDriveIndex)
        BackupExperView.SelectedPath = CurrentDriveInfo.DriveInfo.Name
        If Environment.MachineName = "NCIDT-P180-V" Then BackupExperView.SelectedPath = "D:\TestDivaExper"

        '        BackupExperView.CurrentPathIndex
        '        RemovablePathInfo = New RemovablePathInfo(BackupExperView.SelectedPath)
        DVDLocalController = New DVDLocalController()
        ' xyzzy chk
        '        BackupExperView.LocalPathList = DVDLocalController.DVDLocalDVD.RealtimeDBDVDFlagList

        'BackupExperView.LocalDisplayList = BackupExperView.LocalPathList
        'BackupExperView.Form.ReflectLocalList()

        '        If System.IO.Directory.Exists(BackupExperView.SelectedPath) Then
        '            RemovablePathInfo = New RemovablePathInfo(BackupExperView.SelectedPath)
        If CurrentDriveInfo.DriveInfo.IsReady Then
            BackupExperView.Status = String.Format("Reading from {0}", BackupExperView.SelectedPath)
            BackupExperView.Form.ReflectStatus()
            MsgBox("Ready to read...", MsgBoxStyle.Information)
            DVDLocalController.DVDLocalScan = New DVDModel.DVDLocalScan
            DVDLocalController.DVDLocalScan.SourceRoot = BackupExperView.SelectedPath
            AddHandler DVDLocalController.DVDLocalScan.DivaPathFoundEvent, AddressOf DVDLocalScanDVDDrivePathFoundEventHandler
            AddHandler DVDLocalController.DVDLocalScan.DivaPathScanEvent, AddressOf DVDLocalScanDVDDrivePathScanEventHandler
            AddHandler DVDLocalController.DVDLocalScan.DivaScanDoneEvent, AddressOf DVDLocalScanDVDDriveScanFullDeviceDoneEventHandler

            DVDLocalController.DVDLocalScan.LaunchScanDivaThread()
        Else
            BackupExperView.Status = String.Format("Path {0} not ready", BackupExperView.SelectedPath)
            BackupExperView.Form.ReflectStatus()
        End If

    End Sub

    Private Sub DVDLocalScanDVDDrivePathScanEventHandler(path As String)

        BackupExperView.Status = String.Format("{0}", path)
        BackupExperView.Form.ReflectStatus()

    End Sub

    Private mBackupExperInfoTableAdapter = Nothing
    Public ReadOnly Property BackupExperInfoTableAdapter() As BackupExperDatabase.BackupExperDataSetTableAdapters.BackupExperInfoTableAdapter
        Get
            If mBackupExperInfoTableAdapter Is Nothing Then mBackupExperInfoTableAdapter = New BackupExperDatabase.BackupExperDataSetTableAdapters.BackupExperInfoTableAdapter
            Return mBackupExperInfoTableAdapter
        End Get
    End Property


    Private mBackupExperConfigTableAdapter = Nothing
    Public ReadOnly Property BackupExperConfigTableAdapter() As BackupExperDatabase.BackupExperDataSetTableAdapters.BackupExperConfigTableAdapter
        Get
            If mBackupExperConfigTableAdapter Is Nothing Then mBackupExperConfigTableAdapter = New BackupExperDatabase.BackupExperDataSetTableAdapters.BackupExperConfigTableAdapter
            Return mBackupExperConfigTableAdapter
        End Get
    End Property

    Private Sub DVDLocalScanDVDDriveScanFullDeviceDoneEventHandler(flag As Boolean)

        BackupExperView.Status = String.Format("{0} paths found", DVDLocalController.DVDLocalScan.FullScanPathList.Count)
        BackupExperView.Form.ReflectStatus()

        BackupExperView.RecordReadyFlag = False
        If Not DVDLocalController.DVDLocalScan.FullScanPathList.Count = 0 Then

            ' compare new scan to database entries
            BackupExperView.FullScanPathList = DVDLocalController.DVDLocalScan.FullScanPathList
            BackupExperView.Form.ReflectFullScanPathList()

            BackupExperView.MissingPathLists = DVDLocalController.DVDLocalScan.FullScanPathList.Except(BackupExperView.DBPathList).ToList

            BackupExperView.Status = String.Format("{0} to record", BackupExperView.MissingPathLists.Count)
            BackupExperView.Form.ReflectStatus()

            BackupExperView.RecordReadyFlag = Not BackupExperView.MissingPathLists.Count = 0

        End If
        BackupExperView.Form.ReflectCommands()

    End Sub


    Private Sub DVDLocalScanDVDDrivePathFoundEventHandler(path As String)

        BackupExperView.Status = String.Format("Found {0}", path)
        BackupExperView.Form.ReflectStatus()

    End Sub

    Private Sub BackupExperViewLookupDriveEventHandler()

        BackupExperView.DBPathList = New List(Of String)

        If CurrentDriveInfo.DriveInfo.IsReady Then
            If CurrentDriveInfo.DriveSerialNumber = "" Then
                BackupExperView.Status = String.Format("Checking serial number")
                BackupExperView.Form.ReflectStatus()
                CurrentDriveInfo.RecalcSN()
            End If
            BackupExperView.Status = String.Format("{0} SN", CurrentDriveInfo.DriveSerialNumber)
            BackupExperView.Form.ReflectStatus()
            BackupExperView.ScanReadyFlag = True
            BackupExperView.Form.ReflectCommands()

            Dim info = (From row In BackupExperConfigTableAdapter.GetDataBySerial(CurrentDriveInfo.DriveSerialNumber)).ToList
            If info.Count = 0 Then
                BackupExperView.Status = String.Format("{0} Not recorded", CurrentDriveInfo.DriveSerialNumber)
                BackupExperView.Form.ReflectStatus()
            Else
                BackupExperView.DBPathList = (From row In BackupExperInfoTableAdapter.GetDataBySerial(CurrentDriveInfo.DriveSerialNumber) Select row.LocalDivaPath).ToList
                BackupExperView.Status = String.Format("{0} experiments found", BackupExperView.DBPathList.Count)
                BackupExperView.Form.ReflectStatus()
            End If
        Else
            BackupExperView.Status = String.Format("{0} not ready", CurrentDriveInfo.DriveLetter)
            BackupExperView.Form.ReflectStatus()
        End If

        BackupExperView.Form.ReflectDBPathList()

    End Sub

    Private mCurrentDriveInfo As DriveInfoLocal.DriveInfoClass
    Public Property CurrentDriveInfo() As DriveInfoLocal.DriveInfoClass
        Get
            Return mCurrentDriveInfo
        End Get
        Set(ByVal value As DriveInfoLocal.DriveInfoClass)
            mCurrentDriveInfo = value
        End Set
    End Property

    Private Sub BackupExperViewSelectDriveEventHandler()

        Try
            CurrentDriveInfo = DriveInfoLocal.DriveInfoList(BackupExperView.SelectDriveIndex)
            If CurrentDriveInfo.DriveInfo.IsReady Then
                BackupExperView.Status = String.Format("{0} {1}", CurrentDriveInfo.DriveLetter, CurrentDriveInfo.DriveInfo.DriveType.ToString, CurrentDriveInfo.DriveSerialNumber)
            Else
                BackupExperView.Status = String.Format("Not ready {0} {1}", CurrentDriveInfo.DriveLetter, CurrentDriveInfo.DriveInfo.DriveType.ToString)
            End If
        Catch ex As Exception
            BackupExperView.Status = String.Format("{0}", ex.Message)
        End Try
        BackupExperView.Form.ReflectStatus()


    End Sub

    Private Sub BackupExperViewLoadEventHandler()

        BackupExperView.RemovableDriveList = (From row In DriveInfoLocal.DriveInfoList Select row.DriveLetter).ToList
        BackupExperView.Form.ReflectDrives()

    End Sub

End Class
