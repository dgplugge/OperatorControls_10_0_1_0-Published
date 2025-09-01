Imports DVDModel
Imports DVDView
Imports LocalConfigModel
Imports RemovableExperInfoModel

Public Class DeleteLocalPresenter

    Private mDeleteLocalView As DVDView.DeleteLocalView
    Public Property DeleteLocalView() As DVDView.DeleteLocalView
        Get
            Return mDeleteLocalView
        End Get
        Set(ByVal value As DVDView.DeleteLocalView)
            mDeleteLocalView = value
        End Set
    End Property

    Public Sub OpenPresenter()

        DeleteLocalView = New DVDView.DeleteLocalView
        AddHandler DeleteLocalView.LoadEvent, AddressOf DeleteLocalViewLoadEventHandler
        AddHandler DeleteLocalView.ValidateDVDEvent, AddressOf DeleteLocalViewValidateDVDEventHandler
        AddHandler DeleteLocalView.DVDSettingEvent, AddressOf DeleteLocalViewDVDSettingEventHandler
        AddHandler DeleteLocalView.DeleteLocalEvent, AddressOf DeleteLocalViewDeleteLocalEventHandler
        AddHandler DeleteLocalView.DeleteOnlyFlagEvent, AddressOf DeleteLocalViewDeleteOnlyFlagEventHandler
        AddHandler DeleteLocalView.ReadMediaEvent, AddressOf DeleteLocalViewReadMediaEventHandler

        DeleteLocalView.OpenForm()

    End Sub

    Private Sub ValidationToView()

        If DeleteLocalView.DeleteOnlyFlag Then
            DeleteLocalView.LocalDisplayMatchIndexList = DVDLocalController.DVDLocalDVDValidation.LocalDeleteIndexList
            DeleteLocalView.LocalDisplayList = DVDLocalController.DVDLocalDVDValidation.LocalDeleteList

            DeleteLocalView.RemovableMatchDisplayIndexList = DVDLocalController.DVDLocalDVDValidation.RemovableMatchIndexList
            DeleteLocalView.RemovableDisplayList = DVDLocalController.DVDLocalDVDValidation.RemovableMatchList
        Else
            DeleteLocalView.LocalDisplayMatchIndexList = DVDLocalController.DVDLocalDVDValidation.LocalAllIndexList
            DeleteLocalView.LocalDisplayList = DVDLocalController.DVDLocalDVDValidation.LocalAllList

            DeleteLocalView.RemovableMatchDisplayIndexList = DVDLocalController.DVDLocalDVDValidation.RemovableAllIndexList
            DeleteLocalView.RemovableDisplayList = DVDLocalController.DVDLocalDVDValidation.RemovableAllList
        End If

        DeleteLocalView.Form.ReflectRemovableList()
        DeleteLocalView.Form.ReflectLocalList()

    End Sub

    Private Sub DeleteLocalViewDeleteOnlyFlagEventHandler()

        ValidationToView()

        DeleteLocalView.DeleteDVDButtonOn = Not DVDLocalController.DVDLocalDVDValidation.LocalDeleteList.Count = 0
        DeleteLocalView.Form.ReflectDVDControls()

    End Sub

    Private Sub DeleteLocalViewReadMediaEventHandler()

        ReadRemovable()

    End Sub

    Private Sub DeleteLocalViewDeleteLocalEventHandler()

        ' xyzzy chk
        DVDLocalController.DVDLocalDelete = New DVDLocalDelete(DVDLocalController.DVDLocalDVDValidation.LocalDeleteList)

        DVDLocalController.DVDLocalDelete.DeleteProcessLaunch()

        DeleteLocalView.DeleteDVDButtonOn = False
        DeleteLocalView.ValidateDVDButtonOn = False

        DeleteLocalView.Form.ReflectDVDControls()

        CleanupAndDisplay()

    End Sub

    Private mDriveSettingView = Nothing
    Public ReadOnly Property DriveSettingView() As DVDView.DriveSettingView
        Get
            If mDriveSettingView Is Nothing Then mDriveSettingView = New DVDView.DriveSettingView
            Return mDriveSettingView
        End Get
    End Property
    Private Sub DriveSettingViewSetDVDEventHandler()

        DriveSettingView.CurrentRemovableDevice = LocalDrives.DVDDrive
        LocalDrives.CurrentRemovableDevice = LocalDrives.DVDDrive
        DriveSettingView.CurrentInfo = LocalDrives.DVDInfo

        DriveSettingView.Form.ReflectDrives()

    End Sub

    Private Sub DeleteLocalViewDVDSettingEventHandler()

        AddHandler DriveSettingView.LoadEvent, AddressOf DriveSettingViewLoadEventHandler
        AddHandler DriveSettingView.SetRemovableEvent, AddressOf DriveSettingViewSetRemovableEventHandler
        AddHandler DriveSettingView.SetDVDEvent, AddressOf DriveSettingViewSetDVDEventHandler
        AddHandler DriveSettingView.NewConfigEvent, AddressOf DriveSettingViewNewConfigEventHandler
        AddHandler DriveSettingView.SelectConfigEvent, AddressOf DriveSettingViewSelectConfigEventHandler
        AddHandler DriveSettingView.SetMediaEvent, AddressOf DriveSettingViewSetMediaEventHandler
        AddHandler DriveSettingView.ScanEvent, AddressOf DriveSettingViewScanEventHandler

        DriveSettingView.OpenForm()

    End Sub

    Private Sub DriveSettingViewScanEventHandler()



    End Sub

    Private mCheckMediaInfo As RemovableMediaInfo
    Public Property CheckMediaInfo() As RemovableMediaInfo
        Get
            Return mCheckMediaInfo
        End Get
        Set(ByVal value As RemovableMediaInfo)
            mCheckMediaInfo = value
        End Set
    End Property

    ' xyzzy removable
    Private Sub DriveSettingViewSetMediaEventHandler()

        DriveSettingView.MediaConfigSpec = System.IO.Path.Combine(DriveSettingView.CurrentRootPath, "MediaConfig.xml")
        If System.IO.File.Exists(DriveSettingView.MediaConfigSpec) Then
            RemoveableConfigStore = New RemovableExperInfoModel.RemovableConfigStore(DriveSettingView.MediaConfigSpec)
            RemoveableConfigStore.Deserialize()
            CurrentRemovableConfigInfo = RemoveableConfigStore.CurrentConfigInfo()
            If CurrentRemovableConfigInfo.Ident = DriveSettingView.CurrentMediaIdent Then
                DriveSettingView.Status = String.Format("{0} set", DriveSettingView.MediaLabel)
                DriveSettingView.CurrentRemovableDevice = CurrentRemovableConfigInfo.RootPath
                LocalDrives.CurrentRemovableDevice = CurrentRemovableConfigInfo.RootPath
                DriveSettingView.CurrentInfo = LocalDrives.RemovableInfo

                DriveSettingView.Form.ReflectDrives()

            Else
                DriveSettingView.Status = String.Format("{0} loaded, {1} required", CurrentRemovableConfigInfo.Ident, DriveSettingView.CurrentMediaIdent)
            End If
        Else
            DriveSettingView.Status = String.Format("{0} not ready", DriveSettingView.MediaConfigSpec)
        End If
        DriveSettingView.Form.ReflectStatus()

    End Sub

    Private mRemovableMediaInfo As RemovableMediaInfo
    Public Property RemovableMediaInfo() As RemovableMediaInfo
        Get
            Return mRemovableMediaInfo
        End Get
        Set(ByVal value As RemovableMediaInfo)
            mRemovableMediaInfo = value
        End Set
    End Property
    Private Sub DriveSettingViewSelectConfigEventHandler()

        If DriveSettingView.CurrentPathIndex = 0 Then
            DriveSettingView.CurrentRootPath = ""
            DriveSettingView.CurrentMediaLabel = String.Format("New Label")
        Else
            RemovableMediaInfo = New RemovableMediaInfo(DriveSettingView.CurrentMediaIdent)
            RemovableMediaInfo.GetInfo()
            DriveSettingView.CurrentRootPath = RemovableMediaInfo.RemovableInfo.RootPath
            DriveSettingView.CurrentMediaLabel = RemovableMediaInfo.RemovableInfo.MediaLabel
        End If
        DriveSettingView.Form.ReflectMediaInfo()

    End Sub

    Private mRemoveableConfigStore As RemovableExperInfoModel.RemovableConfigStore
    Public Property RemoveableConfigStore() As RemovableExperInfoModel.RemovableConfigStore
        Get
            Return mRemoveableConfigStore
        End Get
        Set(ByVal value As RemovableExperInfoModel.RemovableConfigStore)
            mRemoveableConfigStore = value
        End Set
    End Property

    Private mCurrentRemovableConfigInfo As RemovableExperInfoModel.RemovableConfigInfo
    Public Property CurrentRemovableConfigInfo() As RemovableExperInfoModel.RemovableConfigInfo
        Get
            Return mCurrentRemovableConfigInfo
        End Get
        Set(ByVal value As RemovableExperInfoModel.RemovableConfigInfo)
            mCurrentRemovableConfigInfo = value
        End Set
    End Property

    Private mRemovableConfigTableAdapter = Nothing
    Public ReadOnly Property RemovableConfigTableAdapter() As RemovableExperInfoDatabase.RemovableDataSetTableAdapters.RemovableConfigInfoTableAdapter
        Get
            If mRemovableConfigTableAdapter Is Nothing Then mRemovableConfigTableAdapter = New RemovableExperInfoDatabase.RemovableDataSetTableAdapters.RemovableConfigInfoTableAdapter
            Return mRemovableConfigTableAdapter
        End Get
    End Property

    Private Sub DriveSettingViewNewConfigEventHandler()

        DriveSettingView.MediaConfigSpec = System.IO.Path.Combine(DriveSettingView.SelectedPath, "MediaConfig.xml")
        If System.IO.File.Exists(DriveSettingView.MediaConfigSpec) Then
            RemoveableConfigStore = New RemovableExperInfoModel.RemovableConfigStore(DriveSettingView.MediaConfigSpec)
            RemoveableConfigStore.Deserialize()
            CurrentRemovableConfigInfo = RemoveableConfigStore.CurrentConfigInfo()
            DriveSettingView.Status = String.Format("{0} {1} already defined", CurrentRemovableConfigInfo.Ident, CurrentRemovableConfigInfo.MediaLabel)
        Else
            DriveSettingView.CurrentMediaIdent = String.Format("{0}", Format(Now(), "yyMMddhhmmss"))
            RemoveableConfigStore = New RemovableExperInfoModel.RemovableConfigStore(DriveSettingView.MediaConfigSpec)
            CurrentRemovableConfigInfo = New RemovableExperInfoModel.RemovableConfigInfo(DriveSettingView.CurrentMediaIdent, "", DriveSettingView.MediaLabel, DriveSettingView.SelectedPath)
            RemoveableConfigStore.CurrentConfigInfo = CurrentRemovableConfigInfo
            RemoveableConfigStore.Serializing()
            Try
                RemovableConfigTableAdapter.InsertQuery(CurrentRemovableConfigInfo.Ident, "", CurrentRemovableConfigInfo.MediaLabel, CurrentRemovableConfigInfo.MachineName, CurrentRemovableConfigInfo.RootPath, CurrentRemovableConfigInfo.ConfigFileSpec)
                DriveSettingView.Status = String.Format("{0} {1} Recorded", CurrentRemovableConfigInfo.Ident, CurrentRemovableConfigInfo.MediaLabel)

            Catch ex As Exception
                DriveSettingView.Status = String.Format("Error recording {0} {1}", CurrentRemovableConfigInfo.Ident, CurrentRemovableConfigInfo.MediaLabel)

            End Try
            RemovableMediaList = New RemovableMediaList
        End If
        DriveSettingView.Form.ReflectStatus()

        DriveSettingView.MediaIdentList = RemovableMediaList.MediaIdentList
        DriveSettingView.CurrentPathIndex = RemovableMediaList.MediaIdentList.IndexOf(CurrentRemovableConfigInfo.Ident) + 1
        DriveSettingView.Form.ReflectMediaIdentList()

    End Sub

    Private Sub DriveSettingViewSetRemovableEventHandler()

        DriveSettingView.CurrentRemovableDevice = LocalDrives.RemovableDrive
        LocalDrives.CurrentRemovableDevice = LocalDrives.RemovableDrive
        DriveSettingView.CurrentInfo = LocalDrives.RemovableInfo

        DriveSettingView.Form.ReflectDrives()

    End Sub


    Private Sub DriveSettingViewLoadEventHandler()

        DriveSettingView.DVDDriveExists = LocalDrives.DVDDriveExists
        DriveSettingView.DVDDrive = LocalDrives.DVDDrive
        DriveSettingView.RemovableDriveExists = LocalDrives.RemovableDriveExists
        DriveSettingView.RemovableDrive = LocalDrives.RemovableDrive
        DriveSettingView.CurrentRemovableReady = LocalDrives.CurrentRemovableInfo.IsReady
        DriveSettingView.CurrentRemovableDevice = LocalDrives.CurrentRemovableDevice

        RemovableMediaList = New RemovableMediaList
        DriveSettingView.MediaIdentList = RemovableMediaList.MediaIdentList
        DriveSettingView.Form.ReflectMediaIdentList()

        DriveSettingView.Form.ReflectDrives()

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

    Private Sub ReadRemovable()

        If DeleteLocalView.AltDown Then DVDModel.DVDLocalDrive.TestSetup()
        ' xyzzy chk
        DeleteLocalView.LocalPathList = DVDLocalController.DVDLocalDVD.RealtimeDBDVDFlagList

        DeleteLocalView.LocalDisplayList = DeleteLocalView.LocalPathList
        DeleteLocalView.Form.ReflectLocalList()

        If System.IO.Directory.Exists(LocalDrives.CurrentRemovableDevice) Then
            If LocalDrives.CurrentRemovableInfo.IsReady Then
                DeleteLocalView.Status = String.Format("Reading from {0}", LocalDrives.CurrentRemovableDevice)
                DeleteLocalView.Form.ReflectStatus()
                MsgBox("Ready to read...", MsgBoxStyle.Information)
                DVDLocalController.DVDLocalScan = New DVDModel.DVDLocalScan
                DVDLocalController.DVDLocalScan.SourceRoot = LocalDrives.CurrentRemovableDevice
                AddHandler DVDLocalController.DVDLocalScan.DivaPathFoundEvent, AddressOf DVDLocalScanDVDDrivePathFoundEventHandler
                AddHandler DVDLocalController.DVDLocalScan.DivaScanDoneEvent, AddressOf DVDLocalScanDVDDriveScanDoneEventHandler

                DVDLocalController.DVDLocalScan.LaunchScanDivaThread()

            Else
                MsgBox("DVD not loaded", MsgBoxStyle.Information)
            End If
        Else
            MsgBox("No DVD Drive Found", MsgBoxStyle.Information)
        End If


    End Sub

    Private mRemovableMediaList As RemovableMediaList
    Public Property RemovableMediaList() As RemovableMediaList
        Get
            Return mRemovableMediaList
        End Get
        Set(ByVal value As RemovableMediaList)
            mRemovableMediaList = value
        End Set
    End Property
    Private Sub DeleteLocalViewLoadEventHandler()

        ReadRemovable()

    End Sub

    ' xyzzy removable
    Private Sub RemovableProcessing()

        DriveSettingView.MediaConfigSpec = System.IO.Path.Combine(DriveSettingView.CurrentRootPath, "MediaConfig.xml")
        If System.IO.File.Exists(DriveSettingView.MediaConfigSpec) Then
            RemoveableConfigStore = New RemovableExperInfoModel.RemovableConfigStore(DriveSettingView.MediaConfigSpec)
            RemoveableConfigStore.Deserialize()
            CurrentRemovableConfigInfo = RemoveableConfigStore.CurrentConfigInfo()
            If CurrentRemovableConfigInfo.Ident = DriveSettingView.CurrentMediaIdent Then
                DriveSettingView.Status = String.Format("{0} set", DriveSettingView.MediaLabel)
                DriveSettingView.CurrentRemovableDevice = CurrentRemovableConfigInfo.RootPath
                LocalDrives.CurrentRemovableDevice = CurrentRemovableConfigInfo.RootPath
                DriveSettingView.CurrentInfo = LocalDrives.RemovableInfo

                DriveSettingView.Form.ReflectDrives()

            Else
                DriveSettingView.Status = String.Format("{0} loaded, {1} required", CurrentRemovableConfigInfo.Ident, DriveSettingView.CurrentMediaIdent)
            End If
        Else
            DriveSettingView.Status = String.Format("{0} not ready", DriveSettingView.MediaConfigSpec)
        End If
        DriveSettingView.Form.ReflectStatus()

    End Sub

    ' xyzzy removable
    Private Sub RemovableConfigFileProcessing()

        Try
            DriveSettingView.MediaConfigSpec = System.IO.Path.Combine(LocalDrives.CurrentRemovableDevice, "MediaConfig.xml")
            If System.IO.File.Exists(DriveSettingView.MediaConfigSpec) Then
                RemoveableConfigStore = New RemovableExperInfoModel.RemovableConfigStore(DriveSettingView.MediaConfigSpec)
                RemoveableConfigStore.Deserialize()
                CurrentRemovableConfigInfo = RemoveableConfigStore.CurrentConfigInfo()
                DriveSettingView.Status = String.Format("{0} set", CurrentRemovableConfigInfo.MediaLabel)
                DriveSettingView.CurrentRemovableDevice = CurrentRemovableConfigInfo.RootPath
            Else
                DriveSettingView.Status = String.Format("{0} not ready", DriveSettingView.MediaConfigSpec)
            End If
            DriveSettingView.Form.ReflectStatus()

            DVDLocalController.RemovableRecordData = New RemovableRecordData(CurrentRemovableConfigInfo, DVDLocalController.DVDLocalScan.FullScanPathList)
            AddHandler DVDLocalController.RemovableRecordData.RecordRemovablePathEvent, AddressOf RecordRemovablePathEventHandler
            AddHandler DVDLocalController.RemovableRecordData.RecordRemovablePathListBeginEvent, AddressOf RecordRemovablePathListBeginEventHandler
            AddHandler DVDLocalController.RemovableRecordData.RecordRemovablePathListDoneEvent, AddressOf RecordRemovablePathListDoneEventHandler
            DVDLocalController.RemovableRecordData.RecordRemovablePathList()

            DVDLocalController.RemovableDataList = New RemovableDataList(DVDLocalController.RemovableRecordData.RemovableConfigInfo)

            DVDLocalController.DVDLocalDVDValidation = New DVDLocalDVDValidation(DVDLocalController.RemovableRecordData.RemovableConfigInfo)

            ' xyzzy chk

            DeleteLocalView.ValidateDVDButtonOn = Not DVDLocalController.DVDLocalDVDValidation.RemovableChecksumInfoList.Count = 0
            DeleteLocalView.Form.ReflectDVDControls()

            DeleteLocalView.RemovablePathList = DVDLocalController.RemovableDataList.RemovablePathDBList
            DeleteLocalView.RemovableDisplayList = DeleteLocalView.RemovablePathList
            DeleteLocalView.Form.ReflectRemovableList()

        Catch ex As Exception
            DriveSettingView.Status = String.Format("{0}", ex.Message)
            DriveSettingView.Form.ReflectStatus()

        End Try

    End Sub

    Private Sub RecordRemovablePathListBeginEventHandler(all As Integer)

        DeleteLocalView.Status = String.Format("{0} records to log", all)
        DeleteLocalView.Form.ReflectStatus()

    End Sub

    Private Sub RecordRemovablePathListDoneEventHandler(all As Integer, valid As Integer)

        DeleteLocalView.Status = String.Format("{0} attempts, {1} successful", all, valid)
        DeleteLocalView.Form.ReflectStatus()

    End Sub

    Private Sub RecordRemovablePathEventHandler(path As String)

        DeleteLocalView.Status = String.Format("{0} recorded", path)
        DeleteLocalView.Form.ReflectStatus()

    End Sub

    ' xyzzy dvd
    Private Sub DVDBackupConfigFileProcessing()

        DVDLocalController.DVDLocalDVDValidation.RemovableChecksumInfoList = DVDLocalController.RemovableDataList.RemovableChecksumInfoList

        ' xyzzy chk

        DeleteLocalView.ValidateDVDButtonOn = Not DVDLocalController.DVDLocalDVDValidation.RemovableChecksumInfoList.Count = 0
        DeleteLocalView.Form.ReflectDVDControls()

        DriveSettingView.Status = String.Format("{0} DVD ident", CurrentRemovableConfigInfo.MediaLabel)
        DriveSettingView.Form.ReflectStatus()

        CurrentRemovableConfigInfo = New RemovableConfigInfo
        CurrentRemovableConfigInfo.MediaLabel = ""
        CurrentRemovableConfigInfo.Ident = ""

        DVDLocalController.RemovableRecordData = New RemovableRecordData(CurrentRemovableConfigInfo, DVDLocalController.DVDLocalScan.FullScanPathList)
        AddHandler DVDLocalController.RemovableRecordData.RecordRemovablePathEvent, AddressOf RecordRemovablePathEventHandler
        AddHandler DVDLocalController.RemovableRecordData.RecordRemovablePathListBeginEvent, AddressOf RecordRemovablePathListBeginEventHandler
        AddHandler DVDLocalController.RemovableRecordData.RecordRemovablePathListDoneEvent, AddressOf RecordRemovablePathListDoneEventHandler
        DVDLocalController.RemovableRecordData.RecordRemovablePathList()

        DVDLocalController.RemovableDataList = New RemovableDataList(DVDLocalController.RemovableRecordData.RemovableConfigInfo)

        DVDLocalController.DVDLocalDVDValidation = New DVDLocalDVDValidation(DVDLocalController.RemovableRecordData.RemovableConfigInfo)

        ' xyzzy chk

        DeleteLocalView.ValidateDVDButtonOn = Not DVDLocalController.DVDLocalDVDValidation.RemovableChecksumInfoList.Count = 0
        DeleteLocalView.Form.ReflectDVDControls()

        DeleteLocalView.RemovablePathList = DVDLocalController.RemovableDataList.RemovablePathDBList
        DeleteLocalView.RemovableDisplayList = DeleteLocalView.RemovablePathList
        DeleteLocalView.Form.ReflectRemovableList()


    End Sub

    ' xyzzy removable
    Private Sub DVDLocalScanDVDDriveScanDoneEventHandler(flag As Boolean)

        Dim info = LocalDrives.CurrentSerialNumber
        If LocalDrives.CurrentRemovableInfo.DriveType = IO.DriveType.CDRom Then
            DVDBackupConfigFileProcessing()
        Else
            RemovableConfigFileProcessing()
        End If

    End Sub

    Private Sub DVDLocalScanDVDDrivePathFoundEventHandler(path As String)

        DeleteLocalView.Status = path
        DeleteLocalView.Form.ReflectStatus()

    End Sub

    Public Sub CleanupAndDisplay()

        DVDLocalController.StartupClean()

        DVDLocalController.DVDLocalDVDValidation = New DVDLocalDVDValidation(CurrentRemovableConfigInfo)

        ValidationToView()

        DeleteLocalView.DeleteDVDButtonOn = Not DVDLocalController.DVDLocalDVDValidation.LocalDeleteList.Count = 0
        DeleteLocalView.Form.ReflectDVDControls()

    End Sub

    Private Sub DVDLocalDVDValidationDivaScanDoneEventHandler(flag As Boolean)

        DeleteLocalView.Status = String.Format("Validation complete.  {0} experiments to delete", DVDLocalController.DVDLocalDVDValidation.LocalDeleteList.Count)
        DeleteLocalView.Form.ReflectStatus()
        ' xyzzy chk
        '        DVDLocalController.DVDLocalDVDValidation.FindRemovableDeleteMatches()
        DeleteLocalView.ValidationFlag = True
        DeleteLocalView.Form.ReflectValidation

        ValidationToView()

        DeleteLocalView.DeleteDVDButtonOn = Not DVDLocalController.DVDLocalDVDValidation.LocalDeleteList.Count = 0
        DeleteLocalView.Form.ReflectDVDControls()

    End Sub

    Private Sub DeleteLocalViewValidateDVDEventHandler()

        DVDLocalController.DVDLocalDVDValidation = New DVDLocalDVDValidation(CurrentRemovableConfigInfo)

        AddHandler DVDLocalController.DVDLocalDVDValidation.DVDPathCheckEvent, AddressOf DVDLocalDVDValidationDVDPathCheckEventHandler
        AddHandler DVDLocalController.DVDLocalDVDValidation.DVDPathValidEvent, AddressOf DVDLocalDVDValidationDVDPathValidEventHandler
        AddHandler DVDLocalController.DVDLocalDVDValidation.DivaScanDoneEvent, AddressOf DVDLocalDVDValidationDivaScanDoneEventHandler

        DVDLocalController.DVDLocalDVDValidation.LaunchValidation()

    End Sub

    Private Sub DVDLocalDVDValidationDVDPathValidEventHandler(path As String)

        DeleteLocalView.Status = path
        DeleteLocalView.Form.ReflectStatus()

    End Sub

    Private Sub DVDLocalDVDValidationDVDPathCheckEventHandler(path As String)

        DeleteLocalView.Status = path
        DeleteLocalView.Form.ReflectStatus()

    End Sub


End Class
