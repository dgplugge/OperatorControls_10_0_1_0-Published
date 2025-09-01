
Imports System.IO
Imports DVDModel.DVDLocalDataSetTableAdapters

Public Class LocalDivaPresenter

    Private mLocalDivaView As LocalDivaView.LocalDivaView
    Public Property LocalDivaView() As LocalDivaView.LocalDivaView
        Get
            Return mLocalDivaView
        End Get
        Set(ByVal value As LocalDivaView.LocalDivaView)
            mLocalDivaView = value
        End Set
    End Property

    Public Sub OpenPresenter()

        LocalDivaView = New LocalDivaView.LocalDivaView
        AddHandler LocalDivaView.LoadEvent, AddressOf LocalDivaViewLoadEventHandler
        AddHandler LocalDivaView.ScanDivaEvent, AddressOf LocalDivaViewScanDivaEventHandler
        AddHandler LocalDivaView.ScanRootsEvent, AddressOf LocalDivaViewScanRootsEventHandler
        AddHandler LocalDivaView.LookupDriveEvent, AddressOf LocalDivaViewLookupDriveEventHandler
        AddHandler LocalDivaView.AbortScanEvent, AddressOf LocalDivaViewAbortScanEventHandler
        AddHandler LocalDivaView.RecordNewDataEvent, AddressOf LocalDivaViewRecordNewDataEventHandler
        AddHandler LocalDivaView.ChangeDVDRootEvent, AddressOf LocalDivaViewChangeDVDRootEventHandler

        LocalDivaView.OpenForm()

    End Sub

    Private Sub LocalDivaViewScanRootsEventHandler()

        LocalDivaView.RootList = New List(Of String)

        For Each item In LocalDivaView.DBPathList
            Dim infoarr = item.Split("\")
            If infoarr.Count > 1 Then
                Dim info = String.Format("{0}\{1}", infoarr(0).Trim, infoarr(1).Trim)
                If Not LocalDivaView.RootList.Contains(info) Then LocalDivaView.RootList.Add(info)
            End If
        Next

        DVDLocalController = New DVDModel.DVDLocalController
        DVDLocalController.DVDLocalScan = New DVDModel.DVDLocalScan
        DVDLocalController.DVDLocalScan.SourceRootList = LocalDivaView.RootList
        DVDLocalController.DVDLocalScan.ScanAllFlag = False
        AddHandler DVDLocalController.DVDLocalScan.DivaPathScanEvent, AddressOf DVDLocalScanDVDDriveDivaPathScanEventHandler
        AddHandler DVDLocalController.DVDLocalScan.DivaPathFoundEvent, AddressOf DVDLocalScanDVDDrivePathFoundEventHandler
        AddHandler DVDLocalController.DVDLocalScan.DivaScanDoneEvent, AddressOf DVDLocalScanDVDDriveScanFullDeviceDoneEventHandler

        DVDLocalController.DVDLocalScan.LaunchScanDivaThread()


    End Sub

    Private Sub LocalDivaViewChangeDVDRootEventHandler()

        LocalDivaModel.LocalDivaConfig.DVDRoot = LocalDivaView.DVDRootPath

    End Sub

    Private mCurrentDivaExperInfo As DivaExperModel.DivaExperInfo
    Public Property CurrentDivaExperInfo() As DivaExperModel.DivaExperInfo
        Get
            Return mCurrentDivaExperInfo
        End Get
        Set(ByVal value As DivaExperModel.DivaExperInfo)
            mCurrentDivaExperInfo = value
        End Set
    End Property

    Public Shared Event RecordingDBEvent(txt As String)

    Public Sub RecordLocalDiva(pathlist As List(Of String))

        Dim computer = Environment.MachineName
        For Each item In pathlist
            Try
                RaiseEvent RecordingDBEvent(item)

                CurrentDivaExperInfo = New DivaExperModel.DivaExperInfo(item)
                If LocalDivaInfoTableAdapter.ScalarQueryChecksumCount(CurrentDivaExperInfo.Checksum) = 0 Then
                    LocalDivaInfoTableAdapter.Insert(computer, CurrentDivaExperInfo.NciUser, CurrentDivaExperInfo.Rxxxxx, CurrentDivaExperInfo.RunNum, CurrentDivaExperInfo.SerialNumber,
                    CurrentDivaExperInfo.Year, CurrentDivaExperInfo.DateYYYYMMDD, CurrentDivaExperInfo.ExperDate, item, CurrentDivaExperInfo.Checksum, CurrentDivaExperInfo.ExperDiskSpace, False, False, CurrentDivaExperInfo.UserAssignedFlag)
                End If
            Catch ex As Exception

            End Try
        Next

    End Sub


    Private Sub LocalDivaViewRecordNewDataEventHandler()

        LocalDivaView.StatusList = String.Format("Recording {0} paths", LocalDivaView.MissingPathLists.Count)
        LocalDivaView.Form.ReflectStatusList()

        AddHandler RecordingDBEvent, AddressOf RecordingDBEventHandler
        RecordLocalDiva(LocalDivaView.MissingPathLists)

        'BackupRecord = New BackupExperModel.BackupRecord(CurrentDriveInfo.SerialNumber, LocalDivaView.MissingPathLists)
        'AddHandler BackupRecord.RecordBackupPathEvent, AddressOf BackupRecordRecordBackupPathEventHandler

        'BackupRecord.RecordList()

        'LocalDivaViewLookupDriveEventHandler()

    End Sub

    Private Sub RecordingDBEventHandler(path As String)

        LocalDivaView.StatusList = String.Format("{0} Recorded", path)
        LocalDivaView.Form.ReflectStatusList()

    End Sub

    Private Sub LocalDivaViewAbortScanEventHandler()

        DVDLocalController.DVDLocalScan.AbortScanFlag = True

    End Sub

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private mLocalDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalDivaInfoTableAdapter() As LocalDivaDatabase.LocalDivaDataSetTableAdapters.LocalDivaInfoTableAdapter
        Get
            If mLocalDivaInfoTableAdapter Is Nothing Then mLocalDivaInfoTableAdapter = New LocalDivaDatabase.LocalDivaDataSetTableAdapters.LocalDivaInfoTableAdapter
            Return mLocalDivaInfoTableAdapter
        End Get
    End Property

    Private Sub LocalDivaViewLookupDriveEventHandler()

        LocalDivaView.DBPathList = New List(Of String)

        If System.IO.Directory.Exists(LocalDivaView.DVDRootPath) Then
            LocalDivaView.StatusList = String.Format("{0} SN", Computer)
            LocalDivaView.Form.ReflectStatusList()
            LocalDivaView.ScanReadyFlag = True
            LocalDivaView.Form.ReflectCommands()

            Dim info = (From row In LocalDivaInfoTableAdapter.GetDataByComputer(Computer)).ToList
            If info.Count = 0 Then
                LocalDivaView.StatusList = String.Format("{0} Not recorded", Computer)
                LocalDivaView.Form.ReflectStatusList()
            Else
                LocalDivaView.DBPathList = (From row In LocalDivaInfoTableAdapter.GetDataByComputer(Computer) Select row.LocalDivaPath).ToList
                LocalDivaView.ExperSum = (From row In LocalDivaInfoTableAdapter.GetDataByComputer(Computer) Select row.ExperSize).Sum
                LocalDivaView.StatusList = String.Format("{0} experiments found", LocalDivaView.DBPathList.Count)
                LocalDivaView.Form.ReflectStatusList()
                LocalDivaView.StatusList = String.Format("Total Space: {0:0.00} GB", LocalDivaView.ExperSum)
                LocalDivaView.Form.ReflectStatusList()
            End If
        Else
            LocalDivaView.StatusList = String.Format("{0} not ready", LocalDivaView.DVDRootPath)
            LocalDivaView.Form.ReflectStatusList()
        End If

        LocalDivaView.Form.ReflectDBPathList()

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

    Private Sub LocalDivaViewScanDivaEventHandler()

        DVDLocalController = New DVDModel.DVDLocalController
        DVDLocalController.DVDLocalScan = New DVDModel.DVDLocalScan
        If LocalDivaView.ScanAllFlag Then
            DVDLocalController.DVDLocalScan.AllFixedDrives = (From row In LocalConfigModel.LocalDrives.AllFixedDrives Select row.CurrentDriveInfo.Name).ToList
        Else
            DVDLocalController.DVDLocalScan.SourceRoot = LocalDivaView.DVDRootPath
        End If
        DVDLocalController.DVDLocalScan.ScanAllFlag = LocalDivaView.ScanAllFlag
        AddHandler DVDLocalController.DVDLocalScan.DivaPathScanEvent, AddressOf DVDLocalScanDVDDriveDivaPathScanEventHandler
        AddHandler DVDLocalController.DVDLocalScan.DivaPathFoundEvent, AddressOf DVDLocalScanDVDDrivePathFoundEventHandler
        AddHandler DVDLocalController.DVDLocalScan.DivaScanDoneEvent, AddressOf DVDLocalScanDVDDriveScanFullDeviceDoneEventHandler

        DVDLocalController.DVDLocalScan.LaunchScanDivaThread()

    End Sub

    Private Sub DVDLocalScanDVDDriveDivaPathScanEventHandler(path As String)

        LocalDivaView.Status = String.Format("{0}", path)
        LocalDivaView.Form.ReflectStatus()

    End Sub

    Private Sub DVDLocalScanDVDDriveScanFullDeviceDoneEventHandler(flag As Boolean)

        LocalDivaView.StatusList = String.Format("Scan Done")
        LocalDivaView.Form.ReflectStatusList()

        LocalDivaView.FullScanPathList = DVDLocalController.DVDLocalScan.FullScanPathList
        LocalDivaView.Form.ReflectFullScanPathList()

        LocalDivaView.StatusList = String.Format("{0} paths found", DVDLocalController.DVDLocalScan.FullScanPathList.Count)
        LocalDivaView.Form.ReflectStatusList()

        LocalDivaView.RecordReadyFlag = False
        If Not DVDLocalController.DVDLocalScan.FullScanPathList.Count = 0 Then

            ' compare new scan to database entries
            LocalDivaView.FullScanPathList = DVDLocalController.DVDLocalScan.FullScanPathList
            LocalDivaView.Form.ReflectFullScanPathList()

            LocalDivaView.MissingPathLists = DVDLocalController.DVDLocalScan.FullScanPathList.Except(LocalDivaView.DBPathList).ToList

            LocalDivaView.StatusList = String.Format("{0} to record", LocalDivaView.MissingPathLists.Count)
            LocalDivaView.Form.ReflectStatusList()

            LocalDivaView.RecordReadyFlag = Not LocalDivaView.MissingPathLists.Count = 0

        End If
        LocalDivaView.Form.ReflectCommands()


    End Sub

    Private Sub DVDLocalScanDVDDrivePathFoundEventHandler(path As String)

        LocalDivaView.StatusList = String.Format("{0}", path)
        LocalDivaView.Form.ReflectStatusList()

    End Sub

    Private Sub LocalDivaViewLoadEventHandler()

        LocalDivaView.DVDRootPath = LocalDivaModel.LocalDivaConfig.DVDRoot
        LocalDivaView.StatusList = String.Format("DVD Root {0}", LocalDivaView.DVDRootPath)
        LocalDivaView.Form.ReflectStatusList()
        LocalDivaView.Form.ReflectDVDRoot()
        LocalDivaView.Form.ReflectCommands()

    End Sub

End Class
