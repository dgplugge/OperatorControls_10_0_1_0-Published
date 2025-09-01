Public Class ValidateArchiveView

    Private mForm As frmValidateArchive
    Public Property Form() As frmValidateArchive
        Get
            Return mForm
        End Get
        Set(ByVal value As frmValidateArchive)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmValidateArchive(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub


    Private mOrderedUserList As List(Of String)
    Public Property OrderedUserList() As List(Of String)
        Get
            Return mOrderedUserList
        End Get
        Set(ByVal value As List(Of String))
            mOrderedUserList = value
        End Set
    End Property

    Private mOrderedDateList As List(Of DateTime)
    Public Property OrderedDateList() As List(Of DateTime)
        Get
            Return mOrderedDateList
        End Get
        Set(ByVal value As List(Of DateTime))
            mOrderedDateList = value
        End Set
    End Property

    Private mOrderedRunList As List(Of String)
    Public Property OrderedRunList() As List(Of String)
        Get
            Return mOrderedRunList
        End Get
        Set(ByVal value As List(Of String))
            mOrderedRunList = value
        End Set
    End Property

    Public Property CurrentUser As String
    Public Property CurrentUserIndex As Integer
    Public Property CurrentRun As String
    Public Property SynchFlag As Boolean
    Public Property ValidateMessage As String
    Public Property FlowPath As String
    Public Property IsilonPath As String

    Private mReporting As List(Of String) = New List(Of String)
    Public Property Reporting() As List(Of String)
        Get
            Return mReporting
        End Get
        Set(ByVal value As List(Of String))
            mReporting = value
        End Set
    End Property


    Public Event SelectUserEvent()
    Friend Sub TriggerSelectUserEvent()

        RaiseEvent SelectUserEvent()

    End Sub

    Public Event SyncEvent()
    Friend Sub TriggerSyncEvent()

        RaiseEvent SyncEvent()

    End Sub
End Class
