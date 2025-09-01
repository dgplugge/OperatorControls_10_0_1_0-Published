Imports System.Management

Public Class ServerDataPresenter

    Private mServerDataView = Nothing
    Public ReadOnly Property ServerDataView() As ServerDataView.ServerDataView
        Get
            If mServerDataView Is Nothing Then mServerDataView = New ServerDataView.ServerDataView
            Return mServerDataView
        End Get
    End Property

    Private mServerDataModel = Nothing
    Public ReadOnly Property ServerDataModel() As ServerDataModel.ServerDataModel
        Get
            If mServerDataModel Is Nothing Then mServerDataModel = New ServerDataModel.ServerDataModel
            Return mServerDataModel
        End Get
    End Property

    Private mDVDUploadView = Nothing
    Public ReadOnly Property DVDUploadView() As ServerDataView.DVDUploadView
        Get
            If mDVDUploadView Is Nothing Then mDVDUploadView = New ServerDataView.DVDUploadView
            Return mDVDUploadView
        End Get
    End Property

    Private Sub PluggedInWatcher_EventArrived(sender As Object, e As EventArrivedEventArgs) Handles pluggedInWatcher.EventArrived
        MsgBox("Plugged In")
    End Sub

    Private Sub PluggedOutWatcher_EventArrived(sender As Object, e As EventArrivedEventArgs) Handles pluggedOutWatcher.EventArrived
        MsgBox("Plugged Out")
    End Sub

    Public WithEvents pluggedInWatcher As ManagementEventWatcher
    Public WithEvents pluggedOutWatcher As ManagementEventWatcher
    Public pluggedInQuery As WqlEventQuery
    Public pluggedOutQuery As WqlEventQuery

    Public watcherDeletion As ManagementEventWatcher
    Public watcherCreation As ManagementEventWatcher


    Public Sub OpenFormDVDUpload()

        AddHandler DVDUploadView.LoadEvent, AddressOf ProtocolEditorViewLoadEventHandler

        Dim w As ManagementEventWatcher = Nothing
        Dim q As WqlEventQuery
        Dim observer As New ManagementOperationObserver

        ' Bind to local machine
        Dim opt As New ConnectionOptions
        opt.EnablePrivileges = True 'sets required privilege
        Dim scope As New ManagementScope("root\CIMV2", opt)

        Dim queryCreation As WqlEventQuery =
           New WqlEventQuery("__InstanceModificationEvent",
           New TimeSpan(0, 0, 1), "TargetInstance isa ""Win32_LogicalDisk""")
        watcherCreation = New _
           ManagementEventWatcher(queryCreation)
        AddHandler watcherCreation.EventArrived, AddressOf HandleCreationEvent

        'Watcher for Deletion
        Dim queryDeletion As WqlEventQuery = New _
           WqlEventQuery("__InstanceModificationEvent",
           New TimeSpan(0, 0, 1), "TargetInstance isa ""Win32_LogicalDisk""")
        watcherDeletion = New _
           ManagementEventWatcher(queryDeletion)
        AddHandler watcherDeletion.EventArrived, AddressOf HandleDeletionEvent

        ' Start listening
        watcherCreation.Start()
        watcherDeletion.Start()


        Try
            q = New WqlEventQuery
            q.EventClassName = "__InstanceModificationEvent"
            q.WithinInterval = New TimeSpan(0, 0, 1)

            ' DriveType - 5: CDROM
            q.Condition = "TargetInstance ISA 'Win32_LogicalDisk'" &
                " and TargetInstance.DriveType = 5"
            w = New ManagementEventWatcher(scope, q)

            ' register async. event handler
            AddHandler w.EventArrived, AddressOf CDREventArrived
            w.Start()

            ' Do something usefull,block thread for testing
            Console.ReadLine()
        Catch e As Exception
            Console.WriteLine(e.Message)
        Finally
            w.Stop()
        End Try

        Try
            pluggedInQuery = New WqlEventQuery
            '            pluggedInQuery.QueryString = "SELECT * FROM Win32_VolumeChangeEvent WHERE EventType = 2"
            pluggedInQuery.QueryString = "SELECT * FROM Win32_VolumeChangeEvent"
            pluggedInWatcher = New ManagementEventWatcher(pluggedInQuery)
            AddHandler pluggedInWatcher.EventArrived, AddressOf pluggedInWatcherEventArrivedHandler
            pluggedInWatcher.Start()

            pluggedOutQuery = New WqlEventQuery
            '            pluggedOutQuery.QueryString = "SELECT * FROM Win32_VolumeChangeEvent WHERE EventType = 3"
            pluggedOutQuery.QueryString = "SELECT * FROM Win32_VolumeChangeEvent"
            pluggedOutWatcher = New ManagementEventWatcher(pluggedOutQuery)
            AddHandler pluggedOutWatcher.EventArrived, AddressOf pluggedOutWatcherEventArrivedHandler

            pluggedOutWatcher.Start()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try



        DVDUploadView.SourceRoot = "\\nci-02115264.nci.nih.gov\Diva Experiments\DVD"

        Dim cdDrives = From d In IO.DriveInfo.GetDrives()
                       Where d.DriveType = IO.DriveType.CDRom
                       Select d

        For Each drive In cdDrives
            If System.IO.Directory.Exists(drive.Name) Then
                DVDUploadView.SourceRoot = drive.Name
            End If
        Next

        DVDUploadView.OpenForm()


    End Sub

    Private Sub CDREventArrived(sender As Object, e As EventArrivedEventArgs)


    End Sub

    Private Sub HandleDeletionEvent(sender As Object, e As EventArrivedEventArgs)

    End Sub

    Private Sub HandleCreationEvent(sender As Object, e As EventArrivedEventArgs)


    End Sub

    Private Sub pluggedInWatcherEventArrivedHandler(sender As Object, e As EventArrivedEventArgs)


    End Sub

    Private Sub pluggedOutWatcherEventArrivedHandler(sender As Object, e As EventArrivedEventArgs)



    End Sub

    Public Sub OpenForm()

        SoftwarePackages.InstallInfo.Analytics()

        AddHandler ServerDataView.LoadEvent, AddressOf ProtocolEditorViewLoadEventHandler
        AddHandler ServerDataView.SourceScanEvent, AddressOf ProtocolEditorViewSourceScanEventHandler
        AddHandler ServerDataView.TargetScanEVent, AddressOf ProtocolEditorViewTargetScanEventHandler
        AddHandler ServerDataView.CurrentExperEvent, AddressOf ProtocolEditorViewCurrentExperEventHandler
        AddHandler ServerDataView.VerifyEvent, AddressOf ProtocolEditorViewVerifyEventHandler
        ServerDataView.SourceRoot = "\\nci-02115264.nci.nih.gov\Diva Experiments\DVD"

        ServerDataView.OpenForm()

    End Sub

    Private mDivaVerify As ServerDataModel.DivaVerify
    Public Property DivaVerify() As ServerDataModel.DivaVerify
        Get
            Return mDivaVerify
        End Get
        Set(ByVal value As ServerDataModel.DivaVerify)
            mDivaVerify = value
        End Set
    End Property

    Private Sub ProtocolEditorViewVerifyEventHandler()

        DivaVerify = New ServerDataModel.DivaVerify(ServerDataView.CurrentSpec)
        DivaVerify.DistinationPath = DivaSearch.DivaPathList(0)
        AddHandler DivaVerify.ScanFullSpecFoundEvent, AddressOf DivaVerifyScanFullSpecFoundEventHandler
        AddHandler DivaVerify.ScanDoneEvent, AddressOf DivaVerifyScanDoneEventHandler

        DivaVerify.LaunchVerifyThread()

    End Sub

    Private Sub DivaVerifyScanDoneEventHandler(cnt As Integer)



    End Sub

    Private Sub DivaVerifyScanFullSpecFoundEventHandler(path As String)



    End Sub

    Private Sub ProtocolEditorViewCurrentExperEventHandler()

        CurrentExper = New ServerDataModel.DivaNaming(ServerDataView.CurrentExperiment)
        ServerDataView.ExperSubPath = CurrentExper.ExperSubPath
        ServerDataView.Form.ReflectCurrentExper()

    End Sub

    Private mCurrentExper As ServerDataModel.DivaNaming
    Public Property CurrentExper() As ServerDataModel.DivaNaming
        Get
            Return mCurrentExper
        End Get
        Set(ByVal value As ServerDataModel.DivaNaming)
            mCurrentExper = value
        End Set
    End Property

    Private mDivaSearch As ServerDataModel.DivaServerSearch
    Public Property DivaSearch() As ServerDataModel.DivaServerSearch
        Get
            Return mDivaSearch
        End Get
        Set(ByVal value As ServerDataModel.DivaServerSearch)
            mDivaSearch = value
        End Set
    End Property
    Private Sub ProtocolEditorViewTargetScanEventHandler()

        CurrentExper = New ServerDataModel.DivaNaming(ServerDataView.CurrentExperiment)

        DivaSearch = New ServerDataModel.DivaServerSearch(CurrentExper.ExperSubPath)
        AddHandler DivaSearch.ScanDoneEvent, AddressOf DivaSearchScanDoneEventHandler
        AddHandler DivaSearch.ScanFullSpecFoundEmptyEvent, AddressOf DivaSearchScanFullSpecFoundEmptyEventHandler
        AddHandler DivaSearch.ScanFullSpecFoundEvent, AddressOf DivaSearchScanFullSpecFoundEventHandler
        DivaSearch.LaunchDivaScan()

    End Sub

    Private Sub DivaSearchScanFullSpecFoundEventHandler(path As String)

        ServerDataView.CurrentExisting = path
        ServerDataView.Form.ReflectExisting()

    End Sub

    Private Sub DivaSearchScanFullSpecFoundEmptyEventHandler(path As String)

        ServerDataView.CurrentEmpty = path
        ServerDataView.Form.ReflectEmpty()

    End Sub

    Private Sub DivaSearchScanDoneEventHandler(cnt As Integer)

        ServerDataView.VerifyFlag = Not DivaSearch.DivaPathList.Count = 0
        ServerDataView.Form.ReflectVerifyCommand()

    End Sub

    Private mServerData As ServerDataModel.ServerDataSource
    Public Property ServerData() As ServerDataModel.ServerDataSource
        Get
            Return mServerData
        End Get
        Set(ByVal value As ServerDataModel.ServerDataSource)
            mServerData = value
        End Set
    End Property

    Private Sub ProtocolEditorViewSourceScanEventHandler()

        ServerData = New ServerDataModel.ServerDataSource(ServerDataView.SourceRoot)
        AddHandler ServerData.ScanDoneEvent, AddressOf FolderScanListScanDoneEventHandler
        AddHandler ServerData.ScanFullSpecFoundEvent, AddressOf FolderScanListScanFullSpecFoundEventHandler
        ServerData.LaunchDivaScan()

    End Sub

    Private Sub FolderScanListScanFullSpecFoundEventHandler(path As String)

        ServerDataView.CurrentSpec = path
        ServerDataView.Form.ReflectListItem()

    End Sub

    Private Sub FolderScanListScanDoneEventHandler(cnt As Integer)


    End Sub

    Private Sub ProtocolEditorViewLoadEventHandler()


    End Sub

End Class
