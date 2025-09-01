Public Class ServerShareManageView

    Private mForm As frmServerShareManage
    Public Property Form() As frmServerShareManage
        Get
            Return mForm
        End Get
        Set(ByVal value As frmServerShareManage)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmServerShareManage(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event DeleteEvent()
    Public Sub TriggerDeleteEvent()

        RaiseEvent DeleteEvent()

    End Sub

    Private mLocalConfigList As List(Of String)
    Public Property LocalConfigList() As List(Of String)
        Get
            Return mLocalConfigList
        End Get
        Set(ByVal value As List(Of String))
            mLocalConfigList = value
        End Set
    End Property

    Private mServerConfigList As List(Of String)
    Public Property ServerConfigList() As List(Of String)
        Get
            Return mServerConfigList
        End Get
        Set(ByVal value As List(Of String))
            mServerConfigList = value
        End Set
    End Property

    Private mLocalConfigPath As String
    Public Property LocalConfigPath() As String
        Get
            Return mLocalConfigPath
        End Get
        Set(ByVal value As String)
            mLocalConfigPath = value
        End Set
    End Property

    Private mServerConfigPath As String
    Public Property ServerConfigPath() As String
        Get
            Return mServerConfigPath
        End Get
        Set(ByVal value As String)
            mServerConfigPath = value
        End Set
    End Property

    Private mCurrentServerConfig As String
    Public Property CurrentServerConfig() As String
        Get
            Return mCurrentServerConfig
        End Get
        Set(ByVal value As String)
            mCurrentServerConfig = value
        End Set
    End Property

    Private mCurrentLocalConfig As String
    Public Property CurrentLocalConfig() As String
        Get
            Return mCurrentLocalConfig
        End Get
        Set(ByVal value As String)
            mCurrentLocalConfig = value
        End Set
    End Property

End Class
