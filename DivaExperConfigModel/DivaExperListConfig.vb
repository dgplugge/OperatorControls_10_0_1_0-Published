Imports HelperClasses

Public Class DivaExperListConfig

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

    Private Shared mXmlFilename As String = "DivaExperListRootConfig.xml"
    Public Shared ReadOnly Property XmlFilename() As String
        Get
            Return mXmlFilename
        End Get
    End Property

    Private Shared mLocalKeyword As String = "DivaExperListConfigXml"
    Public Shared ReadOnly Property LocalKeyword() As String
        Get
            Return mLocalKeyword
        End Get
    End Property

    Private Shared mServerKeyword As String = "DivaExperListRoot"
    Public Shared ReadOnly Property ServerKeyword() As String
        Get
            Return mServerKeyword
        End Get
    End Property


    Private Shared Sub InitializeLocal()

        mLocalRoot = System.IO.Path.Combine(LocalFlowRootConfig.LocalFlowRoot.FlowRoot, "Configuration")
        mLocalConfigPath = System.IO.Path.Combine(LocalRoot, "Upload")
        mLocalConfigFileSpec = System.IO.Path.Combine(LocalConfigPath, XmlFilename)

    End Sub

    Private Shared mLocalConfigFileSpec = Nothing
    Public Shared ReadOnly Property LocalConfigFileSpec() As String
        Get
            If mLocalConfigFileSpec Is Nothing Then InitializeLocal()
            Return mLocalConfigFileSpec
        End Get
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

    Private Shared mServerDivaExperListInfo = Nothing
    Public Shared ReadOnly Property ServerDivaExperList As List(Of String)
        Get
            If mServerDivaExperListInfo Is Nothing Then InitializeConfig()
            Return mServerDivaExperListInfo
        End Get
    End Property

    Private Shared mDefaultDivaExperListPath = Nothing
    Public Shared ReadOnly Property DefaultDivaExperListPath() As String
        Get
            If mDefaultDivaExperListPath Is Nothing Then
                mDefaultDivaExperListPath = System.IO.Path.GetDirectoryName(DivaExperConfig.ServerConfigUploadPath)
                mDefaultDivaExperListPath = System.IO.Path.Combine(mDefaultDivaExperListPath, "DivaExperList")
            End If
            Return mDefaultDivaExperListPath
        End Get
    End Property

    Public Shared Sub AssignServerDivaExperRoot()

        mServerDivaExperListInfo = New List(Of String)
        DivaExperServerConfigXmlStore.ConfigInfoList = New List(Of ConfigInfo)

        mServerDivaExperListInfo.add(DefaultDivaExperListPath)
        DivaExperServerConfigXmlStore.CurrentConfigInfo = New ConfigInfo(ServerKeyword, mServerDivaExperListInfo)
        DivaExperServerConfigXmlStore.ConfigInfoList.Add(DivaExperServerConfigXmlStore.CurrentConfigInfo)

    End Sub

    Private Shared mDivaExperLocalConfigXmlStore As ConfigXMLStore
    Public Shared Property DivaExperLocalConfigXmlStore() As ConfigXMLStore
        Get
            Return mDivaExperLocalConfigXmlStore
        End Get
        Set(ByVal value As ConfigXMLStore)
            mDivaExperLocalConfigXmlStore = value
        End Set
    End Property

    Private Shared mServerConfigFileSpec = Nothing
    Public Shared ReadOnly Property ServerConfigFileSpec() As String
        Get
            If mServerConfigFileSpec Is Nothing Then mServerConfigFileSpec = System.IO.Path.Combine(DivaExperConfig.ServerConfigUploadPath, XmlFilename)
            Return mServerConfigFileSpec
        End Get
    End Property

    Private Shared Sub CreateLocalConfigFile()

        ' dgp rev 2020/1/16 Create local config file
        DivaExperLocalConfigXmlStore = New ConfigXMLStore(LocalConfigFileSpec)
        DivaExperLocalConfigXmlStore.ConfigInfoList = New List(Of ConfigInfo)
        DivaExperLocalConfigXmlStore.AppendServerConfigPath(LocalKeyword, ServerConfigFileSpec)
        DivaExperLocalConfigXmlStore.Serializing()

    End Sub

    Private Shared Sub CreateServerConfigFile()

        DivaExperServerConfigXmlStore.CurrentConfigSpec = ServerConfigFileSpec
        AssignServerDivaExperRoot()
        DivaExperServerConfigXmlStore.Serializing()

    End Sub

    Private Shared Sub OneTimeInitialization()

        If Utility.Create_Tree(LocalConfigPath) Then

            DivaExperServerConfigXmlStore = New ConfigXMLStore("tmp")
            AssignServerDivaExperRoot()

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

        mServerDivaExperListRoot = ""
        For Each item In DivaExperServerConfigXmlStore.ConfigInfoList
            Select Case item.Keyword.ToString.ToLower
                Case ServerKeyword.ToLower
                    For Each path In item.ValueList
                        mServerDivaExperListRoot = path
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

    Private Shared mServerDivaExperListRoot = Nothing
    Public Shared ReadOnly Property ServerDivaExperListRoot As String
        Get
            If mServerDivaExperListRoot Is Nothing Then InitializeConfig()
            Return mServerDivaExperListRoot
        End Get
    End Property


End Class
