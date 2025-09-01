Imports HelperClasses

Public Class DivaExperConfig

    Private Shared mLocalRoot = Nothing
    Public Shared ReadOnly Property LocalRoot() As String
        Get
            If mLocalRoot Is Nothing Then InitializeLocal()
            Return mLocalRoot
        End Get
    End Property

    Private Shared mLocalConfigPath = Nothing
    Public Shared ReadOnly Property LocalConfigPath() As String
        Get
            If mLocalConfigPath Is Nothing Then InitializeLocal()
            Return mLocalConfigPath
        End Get
    End Property

    Private Shared Sub InitializeLocal()

        mLocalRoot = System.IO.Path.Combine(LocalFlowRootConfig.LocalFlowRoot.FlowRoot, "Configuration")
        mLocalConfigPath = System.IO.Path.Combine(LocalRoot, "Upload")
        mLocalConfigFileSpec = System.IO.Path.Combine(LocalConfigPath, "DivaConfiguration.xml")

    End Sub

    Private Shared mLocalConfigFileSpec = Nothing
    Public Shared ReadOnly Property LocalConfigFileSpec() As String
        Get
            If mLocalConfigFileSpec Is Nothing Then InitializeLocal()
            Return mLocalConfigFileSpec
        End Get
    End Property


    Private Shared mDivaExperLocalConfigXmlStore As ConfigXMLStore
    Public Shared Property DivaExperLocalConfigXmlStore() As ConfigXMLStore
        Get
            Return mDivaExperLocalConfigXmlStore
        End Get
        Set(ByVal value As ConfigXMLStore)
            mDivaExperLocalConfigXmlStore = value
        End Set
    End Property

    Private Shared mDivaExperServerConfigXmlStore As ConfigXMLStore
    Public Shared Property DivaExperServerConfigXmlStore() As ConfigXMLStore
        Get
            Return mDivaExperServerConfigXmlStore
        End Get
        Set(ByVal value As ConfigXMLStore)
            mDivaExperServerConfigXmlStore = value
        End Set
    End Property

    Private Shared mServerDatabaseList = Nothing
    Public Shared ReadOnly Property ServerDatabaseList As List(Of String)
        Get
            If mServerDatabaseList Is Nothing Then InitializeConfig()
            Return mServerDatabaseList
        End Get
    End Property

    Private Shared mServerDivaExperProtentialList = Nothing
    Public Shared ReadOnly Property ServerDivaExperProtentialList As List(Of String)
        Get
            If mServerDivaExperProtentialList Is Nothing Then InitializeConfig()
            Return mServerDivaExperProtentialList
        End Get
    End Property

    Private Shared mServerDivaExperList = Nothing
    Public Shared ReadOnly Property ServerDivaExperList As List(Of String)
        Get
            If mServerDivaExperList Is Nothing Then
                mServerDivaExperList = New List(Of String)
                For Each item In ServerDivaExperProtentialList
                    If System.IO.Directory.Exists(item) Then mServerDivaExperList.add(item)
                Next
            End If
            Return mServerDivaExperList
        End Get
    End Property

    Public Shared Sub ScanServerDatabaseInfo()

        mServerDatabaseList = New List(Of String)
        mServerDivaExperProtentialList = New List(Of String)
        DivaExperServerConfigXmlStore.ConfigInfoList = New List(Of ConfigInfo)

        For Each item In ServerShareConfigModel.ServerPaths.ServerDatabaseList
            mServerDatabaseList.Add(item)
        Next
        DivaExperServerConfigXmlStore.CurrentConfigInfo = New ConfigInfo("ServerDatabaseList", mServerDatabaseList)
        DivaExperServerConfigXmlStore.ConfigInfoList.Add(DivaExperServerConfigXmlStore.CurrentConfigInfo)

        For Each item In ServerShareConfigModel.ServerPaths.ServerExperimentsList
            mServerDivaExperProtentialList.Add(item)
        Next
        DivaExperServerConfigXmlStore.CurrentConfigInfo = New ConfigInfo("ServerExperimentList", mServerDivaExperProtentialList)
        DivaExperServerConfigXmlStore.ConfigInfoList.Add(DivaExperServerConfigXmlStore.CurrentConfigInfo)

    End Sub

    Private Shared mServerConfigUsersPath = Nothing
    Public Shared ReadOnly Property ServerConfigUsersPath() As String
        Get
            If mServerConfigUsersPath Is Nothing Then AssignCreateServerConfigPath()
            Return mServerConfigUsersPath
        End Get
    End Property

    Private Shared mServerConfigRootPath = Nothing
    Public Shared ReadOnly Property ServerConfigRootPath() As String
        Get
            If mServerConfigRootPath Is Nothing Then AssignCreateServerConfigPath()
            Return mServerConfigRootPath
        End Get
    End Property

    Private Shared Sub AssignServerRoot()

        mServerRoot = ""
        If Not ServerDatabaseList.Count = 0 Then
            Dim tmp = ""
            For Each item In ServerDatabaseList
                If System.IO.Directory.Exists(System.IO.Path.Combine(item, "Configuration")) Then
                    tmp = System.IO.Path.Combine(item, "Configuration")
                    If System.IO.Directory.Exists(System.IO.Path.Combine(tmp, "Upload")) Then
                        mServerRoot = item
                        Exit Sub
                    End If
                End If
            Next
            mServerRoot = ServerDatabaseList(0)
        End If

    End Sub

    Private Shared mServerRoot = Nothing
    Public Shared ReadOnly Property ServerRoot() As String
        Get
            If mServerRoot Is Nothing Then AssignServerRoot()
            Return mServerRoot
        End Get
    End Property

    Private Shared Sub AssignCreateServerConfigPath()

        mServerConfigUploadPath = ""
        mServerConfigUsersPath = ""
        mServerConfigRootPath = ""
        mServerConfigRootPath = System.IO.Path.Combine(ServerRoot, "Configuration")
        mServerConfigUploadPath = System.IO.Path.Combine(mServerConfigRootPath, "Upload")
        mServerConfigUsersPath = System.IO.Path.Combine(mServerConfigRootPath, "Users")
        If Utility.Create_Tree(mServerConfigUploadPath) Then

        End If
        If Utility.Create_Tree(mServerConfigUsersPath) Then

        End If

    End Sub

    Private Shared mServerConfigUploadPath = Nothing
    Public Shared ReadOnly Property ServerConfigUploadPath() As String
        Get
            If mServerConfigUploadPath Is Nothing Then AssignCreateServerConfigPath()
            Return mServerConfigUploadPath
        End Get
    End Property

    Private Shared mServerConfigFileSpec = Nothing
    Public Shared ReadOnly Property ServerConfigFileSpec() As String
        Get
            If mServerConfigFileSpec Is Nothing Then mServerConfigFileSpec = System.IO.Path.Combine(ServerConfigUploadPath, "DivaConfiguration.xml")
            Return mServerConfigFileSpec
        End Get
    End Property

    Private Shared Sub CreateLocalConfigFile()

        ' dgp rev 2020/1/16 Create local config file
        DivaExperLocalConfigXmlStore = New ConfigXMLStore(LocalConfigFileSpec)
        DivaExperLocalConfigXmlStore.ConfigInfoList = New List(Of ConfigInfo)
        DivaExperLocalConfigXmlStore.AppendServerConfigPath("ServerConfigXml", ServerConfigFileSpec)
        DivaExperLocalConfigXmlStore.Serializing()

    End Sub

    Private Shared Sub CreateServerConfigFile()

        DivaExperServerConfigXmlStore.CurrentConfigSpec = ServerConfigFileSpec
        ScanServerDatabaseInfo()
        DivaExperServerConfigXmlStore.Serializing()

    End Sub

    Private Shared Sub ExtractDivaExperUploadConfigInfoFromServer()

        mCurrentServerDivaExperUpload = ServerDivaExperList(0)
        DivaExperServerConfigXmlStore = New ConfigXMLStore(ServerDivaExperUploadFileSpec)
        If System.IO.File.Exists(ServerDivaExperUploadFileSpec) Then
            DivaExperServerConfigXmlStore.Deserialize()
            For Each item In DivaExperServerConfigXmlStore.ConfigInfoList
                Select Case item.Keyword.ToString.ToLower
                    Case "uploadlocation"
                        For Each path In item.ValueList
                            mCurrentServerDivaExperUpload = path
                        Next
                End Select
            Next
        End If

    End Sub

    Private Shared mDivaExperUploadServerConfigXmlStore As ConfigXMLStore
    Public Shared Property DivaExperUploadServerConfigXmlStore() As ConfigXMLStore
        Get
            Return mDivaExperUploadServerConfigXmlStore
        End Get
        Set(ByVal value As ConfigXMLStore)
            mDivaExperUploadServerConfigXmlStore = value
        End Set
    End Property

    Private Shared mServerDivaExperUploadFileSpec = Nothing
    Public Shared ReadOnly Property ServerDivaExperUploadFileSpec() As String
        Get
            If mServerDivaExperUploadFileSpec Is Nothing Then mServerDivaExperUploadFileSpec = System.IO.Path.Combine(ServerConfigUploadPath, "DivaExperUpload.xml")
            Return mServerDivaExperUploadFileSpec
        End Get
    End Property

    Public Shared Sub WriteDivaExperUploadFile(newlocation As String)

        ' dgp rev 2020/1/31 Create server config fil
        ' dgp rev 7/28/2020 
        Try
            DivaExperUploadServerConfigXmlStore = New ConfigXMLStore(ServerDivaExperUploadFileSpec)
            DivaExperUploadServerConfigXmlStore.ConfigInfoList = New List(Of ConfigInfo)
            DivaExperUploadServerConfigXmlStore.AppendServerConfigPath("UploadLocation", newlocation)
            DivaExperUploadServerConfigXmlStore.Serializing()
            ExtractDivaExperUploadConfigInfoFromServer()
        Catch ex As Exception

        End Try

    End Sub
    Private Shared Sub CreateUploadConfigFile()

        WriteDivaExperUploadFile(ServerDivaExperList(0))

    End Sub

    Private Shared Sub FcsRunUploadConfigInfo()

        If System.IO.File.Exists(ServerDivaExperUploadFileSpec) Then
            ExtractDivaExperUploadConfigInfoFromServer()
        Else
            CreateUploadConfigFile()
        End If

    End Sub

    Private Shared mCurrentServerDivaExperUpload = Nothing
    Public Shared ReadOnly Property CurrentServerDivaExperUpload() As String
        Get
            If mCurrentServerDivaExperUpload Is Nothing Then FcsRunUploadConfigInfo()
            Return mCurrentServerDivaExperUpload
        End Get
    End Property

    Private Shared Sub OneTimeInitialization()

        If Utility.Create_Tree(LocalConfigPath) Then

            DivaExperServerConfigXmlStore = New ConfigXMLStore("tmp")
            ScanServerDatabaseInfo()

            CreateLocalConfigFile()
            ' dgp rev 2020/1/16 Create server config file if config file already exits, read it, otherwise create it
            If Not System.IO.File.Exists(ServerConfigFileSpec) Then CreateServerConfigFile()

        End If

    End Sub

    Private Shared Sub ExtractServerSpecFromLocal()

        DivaExperServerConfigXmlStore = New ConfigXMLStore(LocalConfigFileSpec)
        DivaExperServerConfigXmlStore.Deserialize()
        mServerConfigFileSpec = DivaExperServerConfigXmlStore.ConfigInfoList(0).ValueList(0)

    End Sub

    Private Shared Sub InitializeConfigServerPaths()

        mServerDatabaseList = New List(Of String)
        mServerDivaExperProtentialList = New List(Of String)
        For Each item In DivaExperServerConfigXmlStore.ConfigInfoList
            Select Case item.Keyword.ToString.ToLower
                Case "serverdatabaselist"
                    For Each path In item.ValueList
                        mServerDatabaseList.add(path)
                    Next
                Case "serverexperimentlist"
                    For Each path In item.ValueList
                        mServerDivaExperProtentialList.add(path)
                    Next
            End Select
        Next

    End Sub


    Private Shared Sub ExtractConfigInfoFromServer()

        DivaExperServerConfigXmlStore = New ConfigXMLStore(ServerConfigFileSpec)
        If Not System.IO.File.Exists(ServerConfigFileSpec) Then
            CreateServerConfigFile()
        Else
            DivaExperServerConfigXmlStore.Deserialize()
            InitializeConfigServerPaths()
        End If

    End Sub

    Private Shared Sub InitializeConfigDeserialize()

        If System.IO.Directory.Exists(LocalConfigPath) Then
            ExtractServerSpecFromLocal()
            ExtractConfigInfoFromServer()
        End If

    End Sub

    Private Shared mValidationFlag As Boolean = False
    Public Shared Property ValidationFlag() As Boolean
        Get
            Return mValidationFlag
        End Get
        Set(ByVal value As Boolean)
            mValidationFlag = value
        End Set
    End Property

    Public Shared Sub InitializeConfig()

        If Not System.IO.File.Exists(LocalConfigFileSpec) Then
            OneTimeInitialization()
        End If

        InitializeConfigDeserialize()

        mValidationFlag = True

    End Sub


End Class
