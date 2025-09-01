Public Class ClearRunView

    Private mForm As frmClearRun
    Public Property Form() As frmClearRun
        Get
            Return mForm
        End Get
        Set(ByVal value As frmClearRun)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmClearRun(Me)

    End Sub

    Private mServerUserRunList As ArrayList
    Public Property ServerUserRunList() As ArrayList
        Get
            Return mServerUserRunList
        End Get
        Set(ByVal value As ArrayList)
            mServerUserRunList = value
        End Set
    End Property

    Private mNciUserList As List(Of String)
    Public Property NciUserList() As List(Of String)
        Get
            Return mNciUserList
        End Get
        Set(ByVal value As List(Of String))
            mNciUserList = value
        End Set
    End Property

    Private mCurrentUser As String = ""
    Public Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property

    Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Private mCurrentRun As String
    Public Property CurrentRun() As String
        Get
            Return mCurrentRun
        End Get
        Set(ByVal value As String)
            mCurrentRun = value
        End Set
    End Property

    Public Property RecentRunsList As List(Of String)
    Public Property DistinctClearRunPathList As List(Of String)
    Public Property UserRunList As List(Of String)

    Public Event RemoveEvent()
    Public Sub TriggerRemoveEvent()

        RaiseEvent RemoveEvent()

    End Sub

    Public Event ClearEvent()
    Public Sub TriggerClearEvent()

        RaiseEvent ClearEvent()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event NewUserEvent()
    Public Sub TriggerNewUserEvent()

        RaiseEvent NewUserEvent()

    End Sub

    Public Event SelectRunEvent()
    Friend Sub TriggerSelectRunEvent()

        RaiseEvent SelectRunEvent()

    End Sub

    Private mInfoList As List(Of String)
    Public Property InfoList() As List(Of String)
        Get
            Return mInfoList
        End Get
        Set(value As List(Of String))
            mInfoList = value
        End Set
    End Property

    Private mProgressList As List(Of String)
    Public Property ProgressList() As List(Of String)
        Get
            Return mProgressList
        End Get
        Set(ByVal value As List(Of String))
            mProgressList = value
        End Set
    End Property

    Public Property CurrentFullRunName As String
End Class
