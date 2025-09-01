Public Class FcsRunUserConfig

    Private mCurrentUser As String
    Public Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property

    Public Sub New(user As String)

        mCurrentUser = user

    End Sub

    Private mFcsRunScanList As List(Of String)
    Public ReadOnly Property FcsRunScanList() As List(Of String)
        Get
            mFcsRunScanList = FcsRunConfig.ServerFcsRunList
            If FcsRunConfig.NciisFlag Then
                For Each item In FcsRunConfig.NciisServerFcsRunList
                    mFcsRunScanList.Add(item)
                Next
            End If
            Return mFcsRunScanList
        End Get
    End Property

    Private Sub ScanRuns()

        mRunInfoList = New ArrayList
        ' dgp rev 2020/1/13 user roots, need to add in nciis
        For Each item In FcsRunScanList
            Try
                Dim path = System.IO.Path.Combine(item, CurrentUser)
                If (System.IO.Directory.Exists(path)) Then mRunInfoList.add(path)
            Catch ex As Exception

            End Try
        Next

    End Sub

    Private mRunInfoList = Nothing
    Public ReadOnly Property RunInfoList As ArrayList
        Get
            If mRunInfoList Is Nothing Then ScanRuns()
            Return mRunInfoList
        End Get
    End Property

    Private mFcsRunUserXmlStore As FcsRunConfigModel.FcsRunConfigXMLStore
    Public Property FcsRunUserXmlStore() As FcsRunConfigModel.FcsRunConfigXMLStore
        Get
            Return mFcsRunUserXmlStore
        End Get
        Set(ByVal value As FcsRunConfigModel.FcsRunConfigXMLStore)
            mFcsRunUserXmlStore = value
        End Set
    End Property

    Private mFcsRunConfigPath = Nothing
    Public ReadOnly Property FcsRunConfigPath() As String
        Get
            If mFcsRunConfigPath Is Nothing Then
                '                FcsRunConfig = New FcsRunConfigModel.FcsRunConfig
                If Not FcsRunConfigModel.FcsRunConfig.ValidationFlag Then
                    FcsRunConfigModel.FcsRunConfig.InitializeConfig()
                End If
                mFcsRunConfigPath = System.IO.Path.Combine(FcsRunConfigModel.FcsRunConfig.ServerConfigUsersPath, CurrentUser)
            End If
            Return mFcsRunConfigPath
        End Get
    End Property

    Private mFcsRunConfigXmlSpec = Nothing
    Public ReadOnly Property FcsRunConfigXmlSpec() As String
        Get
            If mFcsRunConfigXmlSpec Is Nothing Then
                mFcsRunConfigXmlSpec = System.IO.Path.Combine(FcsRunConfigPath, "Paths.xml")
            End If
            Return mFcsRunConfigXmlSpec
        End Get
    End Property

    Private mFcsRunConfigInfo = Nothing
    Public Property FcsRunConfigInfo() As FcsRunConfigModel.FcsRunConfigInfo
        Get
            If mFcsRunConfigInfo Is Nothing Then mFcsRunConfigInfo = New FcsRunConfigModel.FcsRunConfigInfo("UserRuns", FcsRunSimpleList)
            Return mFcsRunConfigInfo
        End Get
        Set(ByVal value As FcsRunConfigModel.FcsRunConfigInfo)
            mFcsRunConfigInfo = value
        End Set
    End Property

    Private mFcsRunSimpleList = Nothing
    Public Property FcsRunSimpleList() As List(Of String)
        Get
            If mFcsRunSimpleList Is Nothing Then LoadUserRunList()
            Return mFcsRunSimpleList
        End Get
        Set(ByVal value As List(Of String))
            mFcsRunSimpleList = value
        End Set
    End Property

    Public Sub LoadUserRunList()

        mFcsRunSimpleList = New List(Of String)
        If System.IO.File.Exists(FcsRunConfigXmlSpec) Then
            FcsRunUserXmlStore = New FcsRunConfigModel.FcsRunConfigXMLStore(FcsRunConfigXmlSpec)
            FcsRunUserXmlStore.Deserialize()
            If FcsRunUserXmlStore.ConfigInfoList IsNot Nothing Then
                mFcsRunSimpleList = FcsRunUserXmlStore.ConfigInfoList(0).ValueList
            End If
        End If

    End Sub

    Public Sub SaveUserRunList()

        '        FcsRunConfig = New FcsRunConfigModel.FcsRunConfig
        If HelperClasses.Utility.Create_Tree(FcsRunConfigPath) Then
            FcsRunUserXmlStore = New FcsRunConfigModel.FcsRunConfigXMLStore(FcsRunConfigXmlSpec)
            FcsRunUserXmlStore.ConfigInfoList = New List(Of FcsRunConfigModel.FcsRunConfigInfo)
            FcsRunUserXmlStore.ConfigInfoList.Add(FcsRunConfigInfo)
            FcsRunUserXmlStore.Serializing()
        End If

    End Sub



End Class
