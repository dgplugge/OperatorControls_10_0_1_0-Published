
Public Class AnalysisHubPresenter

    Private mAnalysisHubView = Nothing
    Public ReadOnly Property AnalysisHubView() As AnalysisHubView.AnalysisHubView
        Get
            If mAnalysisHubView Is Nothing Then mAnalysisHubView = New AnalysisHubView.AnalysisHubView
            Return mAnalysisHubView
        End Get
    End Property

    Public Sub OpenForm()

        AddHandler AnalysisHubView.LoadEvent, AddressOf AnalysisHubViewLoadEventHandler
        'AddHandler AnalysisHubView.FlowControlEvent, AddressOf AnalysisHubViewFlowControlEventHandler
        AddHandler AnalysisHubView.ProtocolEditorEvent, AddressOf AnalysisHubViewProtocolEditorEventHandler
        'AddHandler AnalysisHubView.CropperEvent, AddressOf AnalysisHubViewCropperEventHandler
        'AddHandler AnalysisHubView.EnvironmentEvent, AddressOf AnalysisHubViewEnvironmentEventHandler
        'AddHandler AnalysisHubView.WorkSyncEvent, AddressOf AnalysisHubViewWorkSyncEventHandler
        'AddHandler AnalysisHubView.DataSyncEvent, AddressOf AnalysisHubViewDataSyncEventHandler
        'AddHandler AnalysisHubView.DataDownloadEvent, AddressOf AnalysisHubViewDataDownloadEventHandler

        AnalysisHubView.Version = String.Format("{0} - {1}", HelperClasses.VerInfo.AssemblyName, HelperClasses.VerInfo.AssemblyVersion)
        AnalysisHubView.OpenForm()

    End Sub

    'Private mServerDataPresenter = Nothing
    'Public ReadOnly Property ServerDataPresenter() As ServerShareConfigPresenter.ServerDataPresenter
    '    Get
    '        If mServerDataPresenter Is Nothing Then mServerDataPresenter = New ServerShareConfigPresenter.ServerDataPresenter
    '        Return mServerDataPresenter
    '    End Get
    'End Property


    'Private Sub AnalysisHubViewDataDownloadEventHandler()

    '    ServerDataPresenter.OpenServerDataForm()

    'End Sub

    'Private mDataSyncPresenter As WorkSynPresenter.DataSyncPresenter
    'Public ReadOnly Property DataSyncPresenter() As WorkSynPresenter.DataSyncPresenter
    '    Get
    '        If mDataSyncPresenter Is Nothing Then mDataSyncPresenter = New WorkSynPresenter.DataSyncPresenter
    '        Return mDataSyncPresenter
    '    End Get
    'End Property

    'Private mUniqueRunScanPresenter As WorkSynPresenter.UniqueRunScanPresenter
    'Public ReadOnly Property UniqueRunScanPresenter() As WorkSynPresenter.UniqueRunScanPresenter
    '    Get
    '        If mUniqueRunScanPresenter Is Nothing Then mUniqueRunScanPresenter = New WorkSynPresenter.UniqueRunScanPresenter
    '        Return mUniqueRunScanPresenter
    '    End Get
    'End Property

    'Private Sub AnalysisHubViewDataSyncEventHandler()

    '    UniqueRunScanPresenter.OpenPresenter()

    '    '        DataSyncPresenter.OpenPresenter()

    'End Sub

    'Private mWorkSyncPresenter As WorkSynPresenter.WorkSyncPresenter
    'Public ReadOnly Property WorkSyncPresenter() As WorkSynPresenter.WorkSyncPresenter
    '    Get
    '        If mWorkSyncPresenter Is Nothing Then mWorkSyncPresenter = New WorkSynPresenter.WorkSyncPresenter
    '        Return mWorkSyncPresenter
    '    End Get
    'End Property

    'Private Sub AnalysisHubViewWorkSyncEventHandler()

    '    WorkSyncPresenter.OpenFormWorkSyncMain()

    'End Sub

    'Private mLicenseWorkPresenter = Nothing
    'Public ReadOnly Property LicenseWorkPresenter() As LicenseWorkPresenter.LicenseWorkPresenter
    '    Get
    '        If mLicenseWorkPresenter Is Nothing Then mLicenseWorkPresenter = New LicenseWorkPresenter.LicenseWorkPresenter
    '        Return mLicenseWorkPresenter
    '    End Get
    'End Property

    'Private Sub AnalysisHubViewEnvironmentEventHandler()

    '    LicenseWorkPresenter.OpenForm()

    'End Sub

    Private mProtocolEditorPresenter = Nothing
    Public ReadOnly Property ProtocolEditorPresenter() As ProtocolEditorPresenter.ProtocolEditorPresenter
        Get
            If mProtocolEditorPresenter Is Nothing Then mProtocolEditorPresenter = New ProtocolEditorPresenter.ProtocolEditorPresenter
            Return mProtocolEditorPresenter
        End Get
    End Property

    'Private mFlowControlPresenter = Nothing
    'Public ReadOnly Property FlowControlPresenter() As FlowControl.FlowControlPresenter
    '    Get
    '        If mFlowControlPresenter Is Nothing Then mFlowControlPresenter = New FlowControl.FlowControlPresenter
    '        Return mFlowControlPresenter
    '    End Get
    'End Property

    'Private Sub AnalysisHubViewFcsUploadEventHandler()

    '    FlowControlPresenter.OpenForm()

    'End Sub

    'Private mOriginalFormPresenter = Nothing
    'Public ReadOnly Property OriginalFormPresenter() As PowerPointPresenter.OriginalFormPresenter
    '    Get
    '        If mOriginalFormPresenter Is Nothing Then mOriginalFormPresenter = New PowerPointPresenter.OriginalFormPresenter
    '        Return mOriginalFormPresenter
    '    End Get
    'End Property

    Public Sub Main()

        '        Dim info = ServerConfigLibrary.ServerPaths.ServerDatabaseList

        'OriginalFormPresenter.OpenForm()

        'MainPPTTestPresenter = New PowerPointPresenter.PPTTestPresenter
        'MainPPTTestPresenter.OpenForm()

    End Sub


    'Private Sub AnalysisHubViewCropperEventHandler()

    '    OriginalFormPresenter.OpenForm()

    '    '        CropperPresenter.OpenForm()

    'End Sub

    'Private mCropperPresenter = Nothing
    'Public ReadOnly Property CropperPresenter() As CropperPresenter.CropperPresenter
    '    Get
    '        If mCropperPresenter Is Nothing Then mCropperPresenter = New CropperPresenter.CropperPresenter
    '        Return mCropperPresenter
    '    End Get
    'End Property

    Private mSoftwareUsage As SoftwareDatabase.SoftwareUsage
    Public Property SoftwareUsage() As SoftwareDatabase.SoftwareUsage
        Get
            Return mSoftwareUsage
        End Get
        Set(ByVal value As SoftwareDatabase.SoftwareUsage)
            mSoftwareUsage = value
        End Set
    End Property

    Private Sub AnalysisHubViewProtocolEditorEventHandler()

        SoftwareUsage = New SoftwareDatabase.SoftwareUsage
        SoftwareUsage.RecordRoutine("Protocol Editor", SoftwarePackages.VerInfo.AssemblyFullInfo)

        ProtocolEditorPresenter.OpenPresenter()

    End Sub

    'Private Sub AnalysisHubViewFlowControlEventHandler()

    '    FlowControlPresenter.OpenForm()

    'End Sub

    Private Sub AnalysisHubViewLoadEventHandler()



    End Sub

End Class
