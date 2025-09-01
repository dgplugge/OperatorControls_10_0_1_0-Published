Public Class GlobalLocateDivaView

    Private mForm As frmGlobalLocateDiva
    Public Property Form() As frmGlobalLocateDiva
        Get
            Return mForm
        End Get
        Set(ByVal value As frmGlobalLocateDiva)
            mForm = value
        End Set
    End Property

    Public Property UserList As List(Of String)

    Private mCurrentUser As String = Environment.UserName
    Public Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
        Set(ByVal value As String)
            mCurrentUser = value
        End Set
    End Property

    Public Property CurrentRun As Object
    Public Property RunList As List(Of String)
    Public Property DatabaseList As String()
    Public Property DatabaseListIndex As Integer = 0
    Public Property PathList As List(Of String)

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmGlobalLocateDiva(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event SearchEvent()
    Friend Sub TriggerSearchEvent()

        RaiseEvent SearchEvent()

    End Sub

    Public Event SelectRunEvent()
    Friend Sub TriggerSelectRunEvent()

        RaiseEvent SelectRunEvent()

    End Sub
End Class
