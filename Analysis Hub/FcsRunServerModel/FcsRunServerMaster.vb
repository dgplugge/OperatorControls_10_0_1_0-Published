Public Class FcsRunServerMaster

    Private mCurrentUser As String
    Public ReadOnly Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
    End Property

    Public Sub New(user As String)

        mCurrentUser = user

    End Sub

    Private mFcsRunUserConfig = Nothing
    Public ReadOnly Property FcsRunUserConfig() As FcsRunConfigModel.FcsRunUserConfig
        Get
            If mFcsRunUserConfig Is Nothing Then mFcsRunUserConfig = New FcsRunConfigModel.FcsRunUserConfig(CurrentUser)
            Return mFcsRunUserConfig
        End Get
    End Property

    Private mSimpleFcsRunList = Nothing
    Public ReadOnly Property SimpleRunRunList() As List(Of String)
        Get
            If mSimpleFcsRunList Is Nothing Then mSimpleFcsRunList = FcsRunUserConfig.FcsRunSimpleList
            Return mSimpleFcsRunList
        End Get
    End Property

    Private mRunList As RunList
    Public Property RunList() As RunList
        Get
            Return mRunList
        End Get
        Set(ByVal value As RunList)
            mRunList = value
        End Set
    End Property

End Class
