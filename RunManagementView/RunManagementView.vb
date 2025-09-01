Public Class RunManagementView

    Private mForm As frmRunManagement
    Public Property Form() As frmRunManagement
        Get
            Return mForm
        End Get
        Set(ByVal value As frmRunManagement)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmRunManagement(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mFlowUserPresistentList As List(Of String)
    Public Property FlowUserPresistentList() As List(Of String)
        Get
            Return mFlowUserPresistentList
        End Get
        Set(ByVal value As List(Of String))
            mFlowUserPresistentList = value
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

End Class
