Public Class AdminHubView

    Private mForm As frmAdminHub
    Public Property Form() As frmAdminHub
        Get
            Return mForm
        End Get
        Set(ByVal value As frmAdminHub)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmAdminHub(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event FcsConfigEvent()
    Public Sub TriggerFcsConfigEvent()

        RaiseEvent FcsConfigEvent()

    End Sub

    Public Event DivaConfigEvent()
    Public Sub TriggerDivaConfigEvent()

        RaiseEvent DivaConfigEvent()

    End Sub

    Public Event TrackerConfigEvent()
    Public Sub TriggerTrackerConfigEvent()

        RaiseEvent TrackerConfigEvent()

    End Sub

    Public Event DatabaseConfigEvent()
    Public Sub TriggerDatabaseConfigEvent()

        RaiseEvent DatabaseConfigEvent()

    End Sub

    Public Event UserAdminEvent()
    Friend Sub TriggerUserAdminEvent()

        RaiseEvent UserAdminEvent()

    End Sub

    Public Event ScheduleEvent()
    Friend Sub TriggerScheduleEvent()

        RaiseEvent ScheduleEvent()

    End Sub

    Public Event ServersEvent()
    Friend Sub TriggerServersEvent()

        RaiseEvent ServersEvent()

    End Sub

    Public Event ChecksumsEvent()
    Friend Sub TriggerChecksumsEvent()

        RaiseEvent ChecksumsEvent()

    End Sub

    Private mVersion As String
    Public Property Version() As String
        Get
            Return mVersion
        End Get
        Set(ByVal value As String)
            mVersion = value
        End Set
    End Property

    Private mCurrentUser As String
    Public Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property

    Public Property ServerFlag As Boolean
End Class
