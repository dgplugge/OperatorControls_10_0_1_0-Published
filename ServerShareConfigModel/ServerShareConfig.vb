Imports HelperClasses

Public Class ServerShareConfig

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
        mLocalConfigFileSpec = System.IO.Path.Combine(LocalConfigPath, "ShareConfiguration.xml")

    End Sub

    Private Shared mLocalConfigFileSpec = Nothing
    Public Shared ReadOnly Property LocalConfigFileSpec() As String
        Get
            If mLocalConfigFileSpec Is Nothing Then InitializeLocal()
            Return mLocalConfigFileSpec
        End Get
    End Property


    Private Shared mServerShareLocalConfigXmlStore As ConfigXMLStore
    Public Shared Property ServerShareLocalConfigXmlStore() As ConfigXMLStore
        Get
            Return mServerShareLocalConfigXmlStore
        End Get
        Set(ByVal value As ConfigXMLStore)
            mServerShareLocalConfigXmlStore = value
        End Set
    End Property

    Private Shared mServerShareList = Nothing
    Public Shared ReadOnly Property ServerShareList As List(Of String)
        Get
            If mServerShareList Is Nothing Then InitializeConfig()
            Return mServerShareList
        End Get
    End Property

    Private Shared Sub ExtractServerSharesFromLocal()

        ServerShareLocalConfigXmlStore = New ConfigXMLStore(LocalConfigFileSpec)
        ServerShareLocalConfigXmlStore.Deserialize()
        mServerShareList = ServerShareLocalConfigXmlStore.ConfigInfoList(0).ValueList

    End Sub

    Private Shared Sub InitializeConfigDeserialize()

        If System.IO.Directory.Exists(LocalConfigPath) Then ExtractServerSharesFromLocal()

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

        InitializeConfigDeserialize()

        mValidationFlag = True

    End Sub

End Class
