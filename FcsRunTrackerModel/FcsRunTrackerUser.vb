Public Class FcsRunTrackerUser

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

    Public Sub New(user As String, lst As List(Of String))

        mCurrentUser = user
        mFcsRunFullSpecList = lst

    End Sub

    Private mFcsRunUserConfig = Nothing
    Public ReadOnly Property FcsRunUserConfig() As FcsRunConfigModel.FcsRunUserConfig
        Get
            If mFcsRunUserConfig Is Nothing Then mFcsRunUserConfig = New FcsRunConfigModel.FcsRunUserConfig(CurrentUser)
            Return mFcsRunUserConfig
        End Get
    End Property

    Private Sub ParseRunList()

        mFcsRunNameList = New List(Of String)
        For Each item In FcsRunFullSpecList
            mFcsRunNameList.add(System.IO.Path.GetFileName(item))
        Next

    End Sub

    Private mFcsFullRunSpecInfoList = Nothing
    Public ReadOnly Property FcsFullRunSpecInfoList() As FcsFullRunSpecInfoList
        Get
            If mFcsFullRunSpecInfoList Is Nothing Then mFcsFullRunSpecInfoList = New FcsFullRunSpecInfoList(FcsRunFullSpecList)
            Return mFcsFullRunSpecInfoList
        End Get
    End Property

    Private mFcsRunNameInfoList = Nothing
    Public ReadOnly Property FcsRunNameInfoList() As FcsRunNameInfoList
        Get
            If mFcsRunNameInfoList Is Nothing Then mFcsRunNameInfoList = New FcsRunNameInfoList(FcsRunNameList)
            Return mFcsRunNameInfoList
        End Get
    End Property

    Private mFcsRunNameList = Nothing
    Public ReadOnly Property FcsRunNameList() As List(Of String)
        Get
            If mFcsRunNameList Is Nothing Then ParseRunList()
            Return mFcsRunNameList
        End Get
    End Property

    Private mFcsRunFullSpecList = Nothing
    Public Property FcsRunFullSpecList() As List(Of String)
        Get
            If mFcsRunFullSpecList Is Nothing Then LoadUserRunList()
            Return mFcsRunFullSpecList
        End Get
        Set(ByVal value As List(Of String))
            mFcsRunFullSpecList = value
        End Set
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

    Private mFcsRunConfigInfo As FcsRunConfigModel.FcsRunConfigInfo
    Private fcsRunPathList As List(Of String)

    Public Property FcsRunConfigInfo() As FcsRunConfigModel.FcsRunConfigInfo
        Get
            Return mFcsRunConfigInfo
        End Get
        Set(ByVal value As FcsRunConfigModel.FcsRunConfigInfo)
            mFcsRunConfigInfo = value
        End Set
    End Property

    Public Sub SaveUserRunList()

        If HelperClasses.Utility.Create_Tree(FcsRunUserConfig.FcsRunConfigPath) Then
            FcsRunUserXmlStore = New FcsRunConfigModel.FcsRunConfigXMLStore(FcsRunUserConfig.FcsRunConfigXmlSpec)
            FcsRunUserXmlStore.ConfigInfoList = New List(Of FcsRunConfigModel.FcsRunConfigInfo)
            FcsRunConfigInfo = New FcsRunConfigModel.FcsRunConfigInfo("UserRuns", FcsRunFullSpecList)
            FcsRunUserXmlStore.ConfigInfoList.Add(FcsRunConfigInfo)
            FcsRunUserXmlStore.Serializing()
        End If

    End Sub

    Public Sub LoadUserRunList()

        mFcsRunFullSpecList = FcsRunUserConfig.FcsRunSimpleList

    End Sub

End Class
