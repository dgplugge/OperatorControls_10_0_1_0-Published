Imports DVDModel
Imports DVDView
Imports LocalConfigModel
Imports RemovableExperInfoModel

Public Class DriveSettingPresenter

    Private mDriveSettingView = Nothing
    Public ReadOnly Property DriveSettingView() As DVDView.DriveSettingView
        Get
            If mDriveSettingView Is Nothing Then mDriveSettingView = New DVDView.DriveSettingView
            Return mDriveSettingView
        End Get
    End Property

    Public Sub OpenPresenter()

        AddHandler DriveSettingView.LoadEvent, AddressOf DriveSettingViewLoadEventHandler
        AddHandler DriveSettingView.SelectConfigEvent, AddressOf DriveSettingViewSelectConfigEventHandler
        AddHandler DriveSettingView.ScanEvent, AddressOf DriveSettingViewScanEventHandler
        AddHandler DriveSettingView.ScanFullDriveEvent, AddressOf DriveSettingViewScanFullDriveEventHandler
        AddHandler DriveSettingView.RecordEvent, AddressOf DriveSettingViewRecordEventHandler
        AddHandler DriveSettingView.IdentEvent, AddressOf DriveSettingViewIdentEventHandler
        AddHandler DriveSettingView.SelectDriveEvent, AddressOf DriveSettingViewSelectDriveEventHandler

        DriveSettingView.OpenForm()

    End Sub

    Private Sub DriveSettingViewScanFullDriveEventHandler()

        CurrentDriveInfo = LocalDrives.AllDrives(DriveSettingView.SelectDriveIndex)

        '        DriveSettingView.CurrentPathIndex
        '        RemovablePathInfo = New RemovablePathInfo(DriveSettingView.SelectedPath)
        DVDLocalController = New DVDLocalController()
        ' xyzzy chk
        '        DriveSettingView.LocalPathList = DVDLocalController.DVDLocalDVD.RealtimeDBDVDFlagList

        'DriveSettingView.LocalDisplayList = DriveSettingView.LocalPathList
        'DriveSettingView.Form.ReflectLocalList()

        '        If System.IO.Directory.Exists(DriveSettingView.SelectedPath) Then
        '            RemovablePathInfo = New RemovablePathInfo(DriveSettingView.SelectedPath)
        If CurrentDriveInfo.CurrentDriveInfo.IsReady Then
            DriveSettingView.Status = String.Format("Reading from {0}", DriveSettingView.SelectedPath)
            DriveSettingView.Form.ReflectStatus()
            MsgBox("Ready to read...", MsgBoxStyle.Information)
            DVDLocalController.DVDLocalScan = New DVDModel.DVDLocalScan
            DVDLocalController.DVDLocalScan.SourceRoot = DriveSettingView.SelectedPath
            AddHandler DVDLocalController.DVDLocalScan.DivaPathFoundEvent, AddressOf DVDLocalScanDVDDrivePathFoundEventHandler
            AddHandler DVDLocalController.DVDLocalScan.DivaScanDoneEvent, AddressOf DVDLocalScanDVDDriveScanFullDeviceDoneEventHandler

            DVDLocalController.DVDLocalScan.LaunchScanDivaThread()
        Else
            DriveSettingView.Status = String.Format("Path {0} not ready", DriveSettingView.SelectedPath)
            DriveSettingView.Form.ReflectStatus()
        End If

    End Sub

    Private Sub DVDLocalScanDVDDriveScanFullDeviceDoneEventHandler(flag As Boolean)

        DriveSettingView.Status = String.Format("{0} paths found", DVDLocalController.DVDLocalScan.FullScanPathList.Count)
        DriveSettingView.Form.ReflectStatus()

        If Not DVDLocalController.DVDLocalScan.FullScanPathList.Count = 0 Then

            ' compare new scan to database entries



        End If


    End Sub

    Private mCurrentDriveInfo As DriveInfoClass
    Public Property CurrentDriveInfo() As DriveInfoClass
        Get
            Return mCurrentDriveInfo
        End Get
        Set(ByVal value As DriveInfoClass)
            mCurrentDriveInfo = value
        End Set
    End Property
    Private Sub DriveSettingViewSelectDriveEventHandler()

        Try
            CurrentDriveInfo = LocalDrives.AllDrives(DriveSettingView.SelectDriveIndex)
            If CurrentDriveInfo.ErrorFlag Then
                DriveSettingView.Status = String.Format("{0} {1} {2}", CurrentDriveInfo.DriveLetter, CurrentDriveInfo.CurrentDriveInfo.DriveType.ToString, CurrentDriveInfo.ErrorMessage)
            Else
                DriveSettingView.Status = String.Format("{0} {1}", CurrentDriveInfo.DriveLetter, CurrentDriveInfo.CurrentDriveInfo.DriveType.ToString)
            End If
        Catch ex As Exception
            DriveSettingView.Status = String.Format("{0}", ex.Message)
        End Try
        DriveSettingView.Form.ReflectStatus()

    End Sub

    Private Sub DriveSettingViewIdentEventHandler()

        RemovablePathInfo = New RemovablePathInfo(DriveSettingView.SelectedPath)

        If RemovablePathInfo.CurrentDriveInfo.IsReady Then
            DriveSettingView.Status = String.Format("{0} type {1}, label {2}, sn {3}", RemovablePathInfo.CurrentPath, RemovablePathInfo.CurrentDriveInfo.DriveType.ToString, RemovablePathInfo.CurrentIdent, RemovablePathInfo.SerialNumber)
        Else
            DriveSettingView.Status = String.Format("{0} type {1} not ready", RemovablePathInfo.CurrentPath, RemovablePathInfo.CurrentDriveInfo.DriveType.ToString)
        End If
        DriveSettingView.Form.ReflectStatus()

    End Sub

    Private Sub DriveSettingViewRecordEventHandler()

        DVDLocalController.RemovableRecordData = New RemovableRecordData(CurrentRemovableConfigInfo, DVDLocalController.DVDLocalScan.FullScanPathList)
        AddHandler DVDLocalController.RemovableRecordData.RecordRemovablePathEvent, AddressOf RecordRemovablePathEventHandler
        AddHandler DVDLocalController.RemovableRecordData.RecordRemovablePathListBeginEvent, AddressOf RecordRemovablePathListBeginEventHandler
        AddHandler DVDLocalController.RemovableRecordData.RecordRemovablePathListDoneEvent, AddressOf RecordRemovablePathListDoneEventHandler
        DVDLocalController.RemovableRecordData.RecordRemovablePathList()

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

    Private mRemovablePathInfo As RemovablePathInfo
    Public Property RemovablePathInfo() As RemovablePathInfo
        Get
            Return mRemovablePathInfo
        End Get
        Set(ByVal value As RemovablePathInfo)
            mRemovablePathInfo = value
        End Set
    End Property

    Private Sub ReadRemovable()

        DVDLocalController = New DVDLocalController()
        ' xyzzy chk
        '        DriveSettingView.LocalPathList = DVDLocalController.DVDLocalDVD.RealtimeDBDVDFlagList

        'DriveSettingView.LocalDisplayList = DriveSettingView.LocalPathList
        'DriveSettingView.Form.ReflectLocalList()

        '        If System.IO.Directory.Exists(DriveSettingView.SelectedPath) Then
        '            RemovablePathInfo = New RemovablePathInfo(DriveSettingView.SelectedPath)
        If RemovablePathInfo.CurrentDriveInfo.IsReady Then
            DriveSettingView.Status = String.Format("Reading from {0}", DriveSettingView.SelectedPath)
            DriveSettingView.Form.ReflectStatus()
            MsgBox("Ready to read...", MsgBoxStyle.Information)
            DVDLocalController.DVDLocalScan = New DVDModel.DVDLocalScan
            DVDLocalController.DVDLocalScan.SourceRoot = DriveSettingView.SelectedPath
            AddHandler DVDLocalController.DVDLocalScan.DivaPathFoundEvent, AddressOf DVDLocalScanDVDDrivePathFoundEventHandler
            AddHandler DVDLocalController.DVDLocalScan.DivaScanDoneEvent, AddressOf DVDLocalScanDVDDriveScanDoneEventHandler

            DVDLocalController.DVDLocalScan.LaunchScanDivaThread()
        Else
            DriveSettingView.Status = String.Format("Path {0} not ready", DriveSettingView.SelectedPath)
            DriveSettingView.Form.ReflectStatus()
        End If
        'Else
        '    DriveSettingView.Status = String.Format("Path {0} not found", DriveSettingView.SelectedPath)
        '    DriveSettingView.Form.ReflectStatus()
        'End If

    End Sub

    Private mCurrentRemovableConfigInfo As RemovableExperInfoModel.RemovableConfigInfo
    Public Property CurrentRemovableConfigInfo() As RemovableExperInfoModel.RemovableConfigInfo
        Get
            Return mCurrentRemovableConfigInfo
        End Get
        Set(ByVal value As RemovableExperInfoModel.RemovableConfigInfo)
            mCurrentRemovableConfigInfo = value
        End Set
    End Property

    Private Sub DVDProcessNewScan()

    End Sub

    Private mMissingPaths As List(Of String)
    Public Property MissingPaths() As List(Of String)
        Get
            Return mMissingPaths
        End Get
        Set(ByVal value As List(Of String))
            mMissingPaths = value
        End Set
    End Property

    Private mRemoveableConfigStore As RemovableExperInfoModel.RemovableConfigStore
    Public Property RemoveableConfigStore() As RemovableExperInfoModel.RemovableConfigStore
        Get
            Return mRemoveableConfigStore
        End Get
        Set(ByVal value As RemovableExperInfoModel.RemovableConfigStore)
            mRemoveableConfigStore = value
        End Set
    End Property



    Private Sub RemovableProcessNewScan()

        If RemovablePathInfo.CurrentIdent IsNot Nothing Then
            RemovableDataList = New RemovableDataList(RemovablePathInfo.CurrentIdent)
            MissingPaths = DVDLocalController.DVDLocalScan.FullScanPathList.Except(RemovableDataList.RemovablePathDBList).ToList
        Else
            MissingPaths = DVDLocalController.DVDLocalScan.FullScanPathList
        End If

        If MissingPaths.Count = 0 Then Exit Sub


        ' create mediaconfig.xml if missing and not CDRom.  If CDRom log in config database
        DriveSettingView.CurrentMediaIdent = String.Format("{0}", Format(Now(), "yyMMddhhmmss"))
        DriveSettingView.MediaConfigSpec = System.IO.Path.Combine(DriveSettingView.SelectedPath, "MediaConfig.xml")

        RemoveableConfigStore = New RemovableExperInfoModel.RemovableConfigStore(DriveSettingView.MediaConfigSpec)
        CurrentRemovableConfigInfo = New RemovableExperInfoModel.RemovableConfigInfo(DriveSettingView.CurrentMediaIdent, RemovablePathInfo.SerialNumber, RemovablePathInfo.CurrentDriveInfo.VolumeLabel, DriveSettingView.SelectedPath)
        RemoveableConfigStore.CurrentConfigInfo = CurrentRemovableConfigInfo
        RemoveableConfigStore.Serializing()


        CurrentRemovableConfigInfo = New RemovableConfigInfo()


        If DriveSettingView.AnythingMissingFlag Then

        End If

    End Sub

    Private Sub DVDLocalScanDVDDriveScanDoneEventHandler(flag As Boolean)

        DriveSettingView.Status = String.Format("{0} paths found", DVDLocalController.DVDLocalScan.FullScanPathList.Count)
        DriveSettingView.Form.ReflectStatus()

        If Not DVDLocalController.DVDLocalScan.FullScanPathList.Count = 0 Then
            If RemovablePathInfo.CurrentDriveInfo.DriveType = IO.DriveType.CDRom Then
                DVDProcessNewScan()
            Else
                RemovableProcessNewScan()
            End If
        End If

    End Sub

    Private Sub RecordRemovablePathListDoneEventHandler(all As Integer, valid As Integer)

        DriveSettingView.Status = String.Format("{0} attempts, {1} successful", all, valid)
        DriveSettingView.Form.ReflectStatus()

    End Sub
    Private Sub RecordRemovablePathListBeginEventHandler(all As Integer)

        DriveSettingView.Status = String.Format("{0} records to log", all)
        DriveSettingView.Form.ReflectStatus()

    End Sub

    Private Sub RecordRemovablePathEventHandler(path As String)

        DriveSettingView.Status = String.Format("{0}", path)
        DriveSettingView.Form.ReflectStatus()

    End Sub


    Private Sub DVDLocalScanDVDDrivePathFoundEventHandler(path As String)

        DriveSettingView.Status = String.Format("{0}", path)
        DriveSettingView.Form.ReflectStatus()

    End Sub

    Private Sub DriveSettingViewScanEventHandler()

        '        DriveSettingView.CurrentPathIndex
        RemovablePathInfo = New RemovablePathInfo(DriveSettingView.SelectedPath)
        ReadRemovable()

    End Sub

    Private mRemovableDataList As RemovableDataList
    Public Property RemovableDataList() As RemovableDataList
        Get
            Return mRemovableDataList
        End Get
        Set(ByVal value As RemovableDataList)
            mRemovableDataList = value
        End Set
    End Property

    Private mAvailableIdentsList As List(Of String) = New List(Of String)
    Public Property AvailableIndentsList() As List(Of String)
        Get
            Return mAvailableIdentsList
        End Get
        Set(ByVal value As List(Of String))
            mAvailableIdentsList = value
        End Set
    End Property

    Private Sub DriveSettingViewSelectConfigEventHandler()

        DriveSettingView.ScanFlag = False
        If Not DriveSettingView.CurrentPathIndex = 0 Then
            Dim info = RemovableMediaList.RemovableDriveList(DriveSettingView.CurrentPathIndex - 1)
            If info.CurrentDriveInfo.IsReady Then
                DriveSettingView.ScanFlag = True
                If info.CurrentConfigInfo IsNot Nothing Then
                    DriveSettingView.CurrentMediaIdent = info.CurrentIdent
                    If Not AvailableIndentsList.Contains(DriveSettingView.CurrentMediaIdent) Then
                        AvailableIndentsList.Add(DriveSettingView.CurrentMediaIdent)
                        Dim idx = DriveSettingView.MediaIdentList.IndexOf(DriveSettingView.CurrentMediaIdent)
                        DriveSettingView.MappingToPath(idx + 1) = DriveSettingView.CurrentPathIndex
                    End If
                    RemovableDataList = New RemovableDataList(DriveSettingView.CurrentMediaIdent)
                    DriveSettingView.Status = String.Format("{0} entries in database", RemovableDataList.RemovablePathDBList.Count)
                    DriveSettingView.Form.ReflectStatus()

                    DriveSettingView.AvailableIndentsList = AvailableIndentsList
                    DriveSettingView.Form.ReflectMediaIdentList()
                Else
                    DriveSettingView.Status = String.Format("no config for {0}", info.CurrentPath)
                    DriveSettingView.Form.ReflectStatus()
                End If
            Else
                DriveSettingView.Status = String.Format("{0} not ready", info.CurrentPath)
                DriveSettingView.Form.ReflectStatus()
            End If
        Else
            DriveSettingView.Status = String.Format("No selection")
            DriveSettingView.Form.ReflectStatus()
        End If
        DriveSettingView.Form.ReflectScanFlag()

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

    Private Sub DriveSettingViewLoadEventHandler()

        Try

            DriveSettingView.DVDDriveExists = LocalDrives.DVDDriveExists
            DriveSettingView.DVDDrive = LocalDrives.DVDDrive
            DriveSettingView.RemovableDriveExists = LocalDrives.RemovableDriveExists
            DriveSettingView.RemovableDrive = LocalDrives.RemovableDrive
            DriveSettingView.CurrentRemovableReady = LocalDrives.CurrentRemovableInfo.IsReady
            DriveSettingView.CurrentRemovableDevice = LocalDrives.CurrentRemovableDevice

            RemovableMediaList = New RemovableMediaList
            DriveSettingView.MediaIdentList = RemovableMediaList.MediaIdentList
            DriveSettingView.MappingToPath = New List(Of Integer)
            DriveSettingView.MappingToPath.Add(0)
            For Each item In DriveSettingView.MediaIdentList
                DriveSettingView.MappingToPath.Add(0)
            Next

            DriveSettingView.AvailableIndentsList = AvailableIndentsList

            '        DriveSettingView.RemovableDriveList = (From row In LocalDrives.AllDrives Select row.).ToList
            DriveSettingView.RemovableDriveList = (From row In LocalDrives.AllDrives Select row.DriveLetter).ToList
            DriveSettingView.Form.ReflectDrives()

            DriveSettingView.PathList = (From row In RemovableMediaList.RemovableDriveList Select row.CurrentPath).ToList

            DriveSettingView.Form.ReflectMediaIdentList()
            DriveSettingView.Form.ReflectPathList()

        Catch ex As Exception

        End Try

    End Sub

End Class
