Imports DivaLibrary
Imports HelperClasses

Public Class DivaRestorePresenterHold

    Private mLocateView = Nothing
    Public Property LocateView() As DivaRestoreView.LocateView
        Get
            If mLocateView Is Nothing Then mLocateView = New DivaRestoreView.LocateView
            Return mLocateView
        End Get
        Set(ByVal value As DivaRestoreView.LocateView)
            mLocateView = value
        End Set
    End Property

    Public Sub OpenForm()

        AddHandler LocateView.LoadEvent, AddressOf LoadEventHandler
        LocateView.OpenForm()

    End Sub

    Private mServerConfig = Nothing
    Public Property ServerConfig() As DivaServerLibrary.DivaServerConfig
        Get
            If mServerConfig Is Nothing Then mServerConfig = New DivaServerLibrary.DivaServerConfig
            Return mServerConfig
        End Get
        Set(ByVal value As DivaServerLibrary.DivaServerConfig)
            mServerConfig = value
        End Set
    End Property

    ' dgp rev 11/18/2014
    Public Sub PrepFirstTimeOverview()



    End Sub

    Private mDivaRestoreFiltering = Nothing
    Public Property DivaRestoreFiltering() As DivaServerLibrary.DivaRestoreFiltering
        Get
            If mDivaRestoreFiltering Is Nothing Then mDivaRestoreFiltering = New DivaServerLibrary.DivaRestoreFiltering
            Return mDivaRestoreFiltering
        End Get
        Set(ByVal value As DivaServerLibrary.DivaRestoreFiltering)
            mDivaRestoreFiltering = value
        End Set
    End Property

    Private Sub InitializeApp()


    End Sub

    Private Sub InitializeView()

        LocateView.ArrayFilter.UniqueMachineList = DivaRestoreFiltering.UniqueMachineList
        LocateView.ArrayFilter.UniqueUserList = DivaRestoreFiltering.UniqueUserList
        LocateView.ArrayFilter.UniqueRunList = DivaRestoreFiltering.UniqueRunList
        LocateView.ArrayFilter.UniqueDateList = DivaRestoreFiltering.UniqueDateList

        LocateView.ArrayFilter.FullMachineList = DivaRestoreFiltering.FullMachineList
        LocateView.ArrayFilter.FullUserList = DivaRestoreFiltering.FullUserList
        LocateView.ArrayFilter.FullDateList = DivaRestoreFiltering.FullDateList
        LocateView.ArrayFilter.FullRunList = DivaRestoreFiltering.FullRunList

        LocateView.Form.ReflectUniqueMachines()
        LocateView.Form.ReflectUniqueRuns()
        LocateView.Form.ReflectUniqueUsers()
        LocateView.Form.ReflectUniqueDates()

        LocateView.ArrayFilter.FilterHash = FilterHash

        LocateView.Form.ReflectFullIndices()

        Dim info = DivaExperArchive.RestorePath
        LocateView.RestoreTargetRoot = RestoreRoot
        LocateView.Form.ReflectRestoreRoot()

    End Sub

    Public Event ClientConfigEvent()
    Public Sub TriggerClientConfigEvent()

        RaiseEvent ClientConfigEvent()

    End Sub

    Private Sub InitializeHandlers()

        AddHandler LocateView.ExploreEvent, AddressOf ExploreEventHandler
        AddHandler LocateView.RestoreEvent, AddressOf RestoreEventHandler
        AddHandler LocateView.RootChangeEvent, AddressOf RootChangeEventHandler
        AddHandler LocateView.ConfigEvent, AddressOf ConfigEventHandler

        AddHandler TransferExperimentView.LoadEvent, AddressOf TransferLoadEventHandler
        AddHandler TransferExperimentView.DownloadEvent, AddressOf DownloadEventHandler
        AddHandler DivaExperArchiveII.RestoreDoneEvent, AddressOf RestoreDone
        AddHandler DivaExperArchiveII.RestoreTransferEvent, AddressOf ReflectFileTransfered

    End Sub

    Private Sub LoadEventHandler()

        LocateView.BusyFlag = True
        LocateView.Form.ReflectBusy()

        InitializeHandlers()
        InitializeApp()
        InitializeView()

        LocateView.BusyFlag = False
        LocateView.Form.ReflectBusy()

    End Sub

    Private mFilterHash = Nothing
    Public ReadOnly Property FilterHash() As Hashtable
        Get
            If mFilterHash Is Nothing Then
                mFilterHash = New Hashtable
                mFilterHash.Add("Date", False)
                mFilterHash.Add("User", False)
                mFilterHash.Add("Run", False)
                mFilterHash.Add("Machine", False)
            End If
            Return mFilterHash
        End Get
    End Property

    Private Sub ExploreEventHandler()

        DivaRestoreFiltering.SearchUser = LocateView.ArrayFilter.SearchUser
        DivaRestoreFiltering.SearchDate = LocateView.ArrayFilter.SearchDate
        DivaRestoreFiltering.SearchRun = LocateView.ArrayFilter.SearchRun

        Dim path = DivaRestoreFiltering.SearchMatch

        If System.IO.Directory.Exists(path) Then
            Dim results = Shell("explorer " & path, vbNormalFocus)
        End If

    End Sub

    Private mXmlStore = Nothing
    Public Property XmlStore() As Dynamic
        Get
            If mXmlStore Is Nothing Then mXmlStore = New Dynamic("DivaRestore")
            Return mXmlStore
        End Get
        Set(ByVal value As Dynamic)
            mXmlStore = value
        End Set
    End Property

    Private mRestoreRoot = Nothing
    Public Property RestoreRoot() As String
        Get
            If mRestoreRoot Is Nothing Then
                If XmlStore.GetKeys.Contains("RestoreRoot") Then
                    mRestoreRoot = XmlStore.GetSetting("RestoreRoot")
                Else
                    mRestoreRoot = System.IO.Path.Combine(HelperClasses.Utility.LargestDrive, "RestoreDiva")
                    Dim info = XmlStore.PutSetting("RestoreRoot", mRestoreRoot)
                End If
            End If
            Return mRestoreRoot
        End Get
        Set(ByVal value As String)
            If System.IO.Directory.Exists(value) Then
                mRestoreRoot = value
                Dim info = XmlStore.PutSetting("RestoreRoot", mRestoreRoot)
            End If
        End Set
    End Property


    Private mTransferExperimentView = Nothing
    Public Property TransferExperimentView() As DivaRestoreView.TransferExperimentView
        Get
            If mTransferExperimentView Is Nothing Then mTransferExperimentView = New DivaRestoreView.TransferExperimentView
            Return mTransferExperimentView
        End Get
        Set(ByVal value As DivaRestoreView.TransferExperimentView)
            mTransferExperimentView = value
        End Set
    End Property

    Private Sub RestoreEventHandler()

        DivaRestoreFiltering.SearchUser = LocateView.ArrayFilter.SearchUser
        DivaRestoreFiltering.SearchDate = LocateView.ArrayFilter.SearchDate
        DivaRestoreFiltering.SearchRun = LocateView.ArrayFilter.SearchRun

        TransferExperimentView.OpenForm()

    End Sub

    ' dgp rev 11/6/2014 xyzzy shell to target
    Private Sub RestoreDone(ok As Boolean)

        LocateView.Form.RestoreDone()
        Dim RootPath = System.IO.Path.GetDirectoryName(DivaExperArchiveII.TargetPath)
        If System.IO.Directory.Exists(RootPath) Then
            Dim results = Shell("explorer " & RootPath, vbNormalFocus)
        End If

    End Sub

    Private Sub ReflectFileTransfered(idx As Integer, file As String)

        TransferExperimentView.Form.ReflectFileTransfered(idx, file)

    End Sub

    Private Sub RootChangeEventHandler()

        RestoreRoot = LocateView.RestoreTargetRoot
        LocateView.Form.ReflectRestoreRoot()

    End Sub

    Private Sub TransferDivaExperiment()

        Dim path = DivaRestoreFiltering.SearchMatch

        If System.IO.Directory.Exists(path) Then
            TransferExperimentView.FileCount = System.IO.Directory.GetFiles(path).Count
            TransferExperimentView.Form.ReflectInitRestore()
            If DivaExperArchiveII.DivaExperimentToRestore(path) Then
                DivaExperArchiveII.RestoreTargetRoot = LocateView.RestoreTargetRoot
                DivaExperArchiveII.LaunchRestore()
            End If
        End If

    End Sub

    Private Sub TransferLoadEventHandler()

        TransferExperimentView.SourcePath = DivaRestoreFiltering.SearchMatch

        DivaExperArchiveII.RestoreTargetRoot = RestoreRoot
        If DivaExperArchiveII.DivaExperimentToRestore(TransferExperimentView.SourcePath) Then
            TransferExperimentView.TargetPath = DivaExperArchiveII.TargetPath
            TransferExperimentView.Form.ReflectPaths()
        End If

    End Sub

    Private Sub DownloadEventHandler()

        TransferDivaExperiment()

    End Sub

    Private Sub ConfigEventHandler()

        TriggerClientConfigEvent()

    End Sub

End Class
