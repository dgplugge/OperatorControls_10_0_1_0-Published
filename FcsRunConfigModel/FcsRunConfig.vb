Imports HelperClasses

Public Class FcsRunConfig

    Private Shared Sub InitializeLocal()

        mLocalRoot = System.IO.Path.Combine(LocalFlowRootConfig.LocalFlowRoot.FlowRoot, "Configuration")
        mLocalConfigPath = System.IO.Path.Combine(LocalRoot, "Upload")
        mLocalConfigFileSpec = System.IO.Path.Combine(LocalConfigPath, "Configuration.xml")

    End Sub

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

    Private Shared mLocalConfigFileSpec = Nothing
    Public Shared ReadOnly Property LocalConfigFileSpec() As String
        Get
            If mLocalConfigFileSpec Is Nothing Then InitializeLocal()
            Return mLocalConfigFileSpec
        End Get
    End Property

    Private Shared mLocalToServerPointerSpec = Nothing
    Public Shared ReadOnly Property LocalToServerPointerSpec() As String
        Get
            If mLocalToServerPointerSpec Is Nothing Then InitLocalConfig()
            Return mLocalToServerPointerSpec
        End Get
    End Property

    Private Shared Sub InitServerConfig()



    End Sub

    Private Shared Sub FindServerConfigFile()



    End Sub

    Private Shared Sub DeserializeConfig()

    End Sub

    Private Shared mFcsRunLocalConfigXmlStore As FcsRunConfigXMLStore
    Public Shared Property FcsRunLocalConfigXmlStore() As FcsRunConfigXMLStore
        Get
            Return mFcsRunLocalConfigXmlStore
        End Get
        Set(ByVal value As FcsRunConfigXMLStore)
            mFcsRunLocalConfigXmlStore = value
        End Set
    End Property

    Private Shared mFcsRunServerConfigXmlStore As FcsRunConfigXMLStore
    Public Shared Property FcsRunServerConfigXmlStore() As FcsRunConfigXMLStore
        Get
            Return mFcsRunServerConfigXmlStore
        End Get
        Set(ByVal value As FcsRunConfigXMLStore)
            mFcsRunServerConfigXmlStore = value
        End Set
    End Property

    Private Shared mFcsRunExtendedServerConfigXmlStore As FcsRunConfigXMLStore
    Public Shared Property FcsRunExtendedServerConfigXmlStore() As FcsRunConfigXMLStore
        Get
            Return mFcsRunExtendedServerConfigXmlStore
        End Get
        Set(ByVal value As FcsRunConfigXMLStore)
            mFcsRunExtendedServerConfigXmlStore = value
        End Set
    End Property

    Private Shared mServerDatabaseList = Nothing
    Public Shared ReadOnly Property ServerDatabaseList As List(Of String)
        Get
            If mServerDatabaseList Is Nothing Then InitializeConfig()
            Return mServerDatabaseList
        End Get
    End Property

    Private Shared mServerFcsRunList = Nothing
    Public Shared ReadOnly Property ServerFcsRunList As List(Of String)
        Get
            If mServerFcsRunList Is Nothing Then InitializeConfig()
            Return mServerFcsRunList
        End Get
    End Property

    Private Shared mFcsRunUploadServerConfigXmlStore As FcsRunConfigXMLStore
    Public Shared Property FcsRunUploadServerConfigXmlStore() As FcsRunConfigXMLStore
        Get
            Return mFcsRunUploadServerConfigXmlStore
        End Get
        Set(ByVal value As FcsRunConfigXMLStore)
            mFcsRunUploadServerConfigXmlStore = value
        End Set
    End Property

    Private Shared mCurrentServerFcsRunUpload = Nothing
    Public Shared ReadOnly Property CurrentServerFcsRunUpload() As String
        Get
            If mCurrentServerFcsRunUpload Is Nothing Then ExtractFcsRunUploadConfigInfoFromServer()
            Return mCurrentServerFcsRunUpload
        End Get
    End Property

    Private Shared Sub ExtractFcsRunUploadConfigInfoFromServer()

        mCurrentServerFcsRunUpload = ServerFcsRunList(0)
        FcsRunUploadServerConfigXmlStore = New FcsRunConfigXMLStore(ServerFcsRunUploadFileSpec)
        If System.IO.File.Exists(ServerFcsRunUploadFileSpec) Then
            FcsRunUploadServerConfigXmlStore.Deserialize()
            For Each item In FcsRunUploadServerConfigXmlStore.ConfigInfoList
                Select Case item.Keyword.ToString.ToLower
                    Case "uploadlocation"
                        For Each path In item.ValueList
                            mCurrentServerFcsRunUpload = path
                        Next
                End Select
            Next
        End If

    End Sub

    Private Shared Sub ExtractExtendedConfigInfoFromServer()

        mNciisServerFcsRunList = New List(Of String)
        FcsRunExtendedServerConfigXmlStore = New FcsRunConfigXMLStore(ServerExtendedConfigFileSpec)
        If System.IO.File.Exists(ServerExtendedConfigFileSpec) Then
            FcsRunExtendedServerConfigXmlStore.Deserialize()
            For Each item In FcsRunExtendedServerConfigXmlStore.ConfigInfoList
                Select Case item.Keyword.ToString.ToLower
                    Case "nciisserverlist"
                        For Each path In item.ValueList
                            mNciisServerFcsRunList.add(path)
                        Next
                End Select
            Next
        End If

    End Sub

    Private Shared Sub InitializeExtendedConfigServerPaths()

        mNciisServerFcsRunList = New List(Of String)
        FcsRunExtendedServerConfigXmlStore = New FcsRunConfigXMLStore(ServerExtendedConfigFileSpec)
        If System.IO.File.Exists(ServerExtendedConfigFileSpec) Then
            FcsRunExtendedServerConfigXmlStore.Deserialize()
            InitializeExtendedConfigServerPaths()
            For Each item In FcsRunExtendedServerConfigXmlStore.ConfigInfoList
                Select Case item.Keyword.ToString.ToLower
                    Case "nciisserverlist"
                        For Each path In item.ValueList
                            mNciisServerFcsRunList.add(path)
                        Next
                End Select
            Next
        End If

    End Sub

    Private Shared mNciisServerFcsRunList = Nothing
    Public Shared ReadOnly Property NciisServerFcsRunList As List(Of String)
        Get
            If mNciisServerFcsRunList Is Nothing Then ExtractExtendedConfigInfoFromServer()
            Return mNciisServerFcsRunList
        End Get
    End Property

    Private Shared Sub InitializeConfigServerPaths()

        mServerDatabaseList = New List(Of String)
        mServerFcsRunList = New List(Of String)
        For Each item In FcsRunServerConfigXmlStore.ConfigInfoList
            Select Case item.Keyword.ToString.ToLower
                Case "serverdatabaselist"
                    For Each path In item.ValueList
                        mServerDatabaseList.add(path)
                    Next
                Case "serverfcsrunlist"
                    For Each path In item.ValueList
                        mServerFcsRunList.add(path)
                    Next
            End Select
        Next

    End Sub

    ' dgp rev 2020/1/15 load test data
    Public Shared Sub ScanServerDatabaseInfo()

        mServerDatabaseList = New List(Of String)
        mServerFcsRunList = New List(Of String)
        FcsRunServerConfigXmlStore.ConfigInfoList = New List(Of FcsRunConfigInfo)

        For Each item In ServerConfigLibrary.ServerPaths.ServerDatabaseList
            mServerDatabaseList.Add(item)
        Next
        FcsRunServerConfigXmlStore.CurrentConfigInfo = New FcsRunConfigInfo("ServerDatabaseList", mServerDatabaseList)
        FcsRunServerConfigXmlStore.ConfigInfoList.Add(FcsRunServerConfigXmlStore.CurrentConfigInfo)

        For Each item In ServerConfigLibrary.ServerPaths.ServerFcsRunList
            mServerFcsRunList.Add(item)
        Next
        FcsRunServerConfigXmlStore.CurrentConfigInfo = New FcsRunConfigInfo("ServerFcsRunList", mServerFcsRunList)
        FcsRunServerConfigXmlStore.ConfigInfoList.Add(FcsRunServerConfigXmlStore.CurrentConfigInfo)

    End Sub


    Private Shared Sub ExtractServerSpecFromLocal()

        FcsRunLocalConfigXmlStore = New FcsRunConfigXMLStore(LocalConfigFileSpec)
        FcsRunLocalConfigXmlStore.Deserialize()
        mServerConfigFileSpec = FcsRunLocalConfigXmlStore.ConfigInfoList(0).ValueList(0)

    End Sub

    Private Shared Sub ExtractConfigInfoFromServer()

        FcsRunServerConfigXmlStore = New FcsRunConfigXMLStore(ServerConfigFileSpec)
        If Not System.IO.File.Exists(ServerConfigFileSpec) Then
            CreateServerConfigFile()
        Else
            FcsRunServerConfigXmlStore.Deserialize()
            InitializeConfigServerPaths()
        End If


    End Sub

    Private Shared mNciisFlag As Boolean = False
    Public Shared Property NciisFlag() As Boolean
        Get
            Return mNciisFlag
        End Get
        Set(ByVal value As Boolean)
            mNciisFlag = value
        End Set
    End Property

    Private Shared Sub InitializeConfigDeserialize()

        If System.IO.Directory.Exists(LocalConfigPath) Then
            ExtractServerSpecFromLocal()
            ExtractConfigInfoFromServer()
        End If

    End Sub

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

    Private Shared mServerConfigRootPath = Nothing
    Public Shared ReadOnly Property ServerConfigRootPath() As String
        Get
            If mServerConfigRootPath Is Nothing Then AssignCreateServerConfigPath()
            Return mServerConfigRootPath
        End Get
    End Property

    Private Shared mServerConfigUsersPath = Nothing
    Public Shared ReadOnly Property ServerConfigUsersPath() As String
        Get
            If mServerConfigUsersPath Is Nothing Then AssignCreateServerConfigPath()
            Return mServerConfigUsersPath
        End Get
    End Property

    Private Shared mServerConfigUploadPath = Nothing
    Public Shared ReadOnly Property ServerConfigUploadPath() As String
        Get
            If mServerConfigUploadPath Is Nothing Then AssignCreateServerConfigPath()
            Return mServerConfigUploadPath
        End Get
    End Property

    Private Shared mServerFcsRunUploadFileSpec = Nothing
    Public Shared ReadOnly Property ServerFcsRunUploadFileSpec() As String
        Get
            If mServerFcsRunUploadFileSpec Is Nothing Then mServerFcsRunUploadFileSpec = System.IO.Path.Combine(ServerConfigUploadPath, "FcsRunUpload.xml")
            Return mServerFcsRunUploadFileSpec
        End Get
    End Property

    Private Shared mServerExtendedConfigFileSpec = Nothing
    Public Shared ReadOnly Property ServerExtendedConfigFileSpec() As String
        Get
            If mServerExtendedConfigFileSpec Is Nothing Then mServerExtendedConfigFileSpec = System.IO.Path.Combine(ServerConfigUploadPath, "ExtendedConfig.xml")
            Return mServerExtendedConfigFileSpec
        End Get
    End Property

    Private Shared mServerConfigFileSpec = Nothing
    Public Shared ReadOnly Property ServerConfigFileSpec() As String
        Get
            If mServerConfigFileSpec Is Nothing Then mServerConfigFileSpec = System.IO.Path.Combine(ServerConfigUploadPath, "Configuration.xml")
            Return mServerConfigFileSpec
        End Get
    End Property


    Private Shared Sub WriteConfigFile()

        FcsRunLocalConfigXmlStore = New FcsRunConfigXMLStore(LocalConfigFileSpec)
        FcsRunLocalConfigXmlStore.Serializing()
        FcsRunLocalConfigXmlStore.AppendServerConfigPath("Configuration.xml", ServerRoot)

    End Sub

    Public Shared Sub WriteFcsRunUploadFile(newlocation As String)

        ' dgp rev 2020/1/31 Create server config file
        Try
            FcsRunUploadServerConfigXmlStore = New FcsRunConfigXMLStore(ServerFcsRunUploadFileSpec)
            FcsRunUploadServerConfigXmlStore.ConfigInfoList = New List(Of FcsRunConfigInfo)
            FcsRunUploadServerConfigXmlStore.AppendServerConfigPath("UploadLocation", newlocation)
            FcsRunUploadServerConfigXmlStore.Serializing()
            ExtractFcsRunUploadConfigInfoFromServer()
        Catch ex As Exception

        End Try

    End Sub

    Private Shared Sub CreateLocalConfigFile()

        ' dgp rev 2020/1/16 Create local config file
        FcsRunLocalConfigXmlStore = New FcsRunConfigXMLStore(LocalConfigFileSpec)
        FcsRunLocalConfigXmlStore.ConfigInfoList = New List(Of FcsRunConfigInfo)
        FcsRunLocalConfigXmlStore.AppendServerConfigPath("ServerConfigXml", ServerConfigFileSpec)
        FcsRunLocalConfigXmlStore.Serializing()

    End Sub

    Private Shared Sub CreateServerConfigFile()

        FcsRunServerConfigXmlStore.CurrentConfigSpec = ServerConfigFileSpec
        ScanServerDatabaseInfo()
        FcsRunServerConfigXmlStore.Serializing()

    End Sub

    Private Shared Sub OneTimeInitialization()

        If Utility.Create_Tree(LocalConfigPath) Then

            FcsRunServerConfigXmlStore = New FcsRunConfigXMLStore("tmp")
            ScanServerDatabaseInfo()

            CreateLocalConfigFile()
            ' dgp rev 2020/1/16 Create server config file if config file already exits, read it, otherwise create it
            If Not System.IO.File.Exists(ServerConfigFileSpec) Then CreateServerConfigFile()

        End If

    End Sub


    ' dgp rev 2020/1/15 test serialize
    Public Shared Sub InitializeConfig()

        If Not System.IO.File.Exists(LocalConfigFileSpec) Then
            OneTimeInitialization()
        End If

        InitializeConfigDeserialize()

        mValidationFlag = True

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

    Private Shared Sub InitLocalConfig()

        If Not System.IO.Directory.Exists(LocalConfigPath) Then
            If Utility.Create_Tree(LocalConfigPath) Then mValidationFlag = True
        End If

        If ValidationFlag Then
            If System.IO.File.Exists(LocalConfigFileSpec) Then

            Else
            End If
        End If

    End Sub

End Class
