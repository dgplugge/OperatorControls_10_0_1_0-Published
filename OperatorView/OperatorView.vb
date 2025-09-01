Public Class OperatorView

    Private mForm As frmOperator
    Public ReadOnly Property Form() As frmOperator
        Get
            Return mForm
        End Get
    End Property

    Public Property CurrentOperator As Object
    Public Property NIHUserList As List(Of String)

    Private mOperatorList As List(Of String)
    Public Property OperatorList() As List(Of String)
        Get
            Return mOperatorList
        End Get
        Set(ByVal value As List(Of String))
            mOperatorList = value
        End Set
    End Property

    Private mUsername As String = Environment.UserName
    Public Property Username() As String
        Get
            Return mUsername
        End Get
        Set(ByVal value As String)
            mUsername = value
        End Set
    End Property

    Public Property CurrentUser As Object
    Public Property OperatorFlag As Boolean

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmOperator(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event AddEvent()
    Friend Sub TriggerAddEvent()

        RaiseEvent AddEvent()

    End Sub

    Public Event RemoveEvent()
    Friend Sub TriggerRemoveEvent()

        RaiseEvent RemoveEvent()

    End Sub

    Public Event LeaveEvent()
    Friend Sub TriggerLeaveEvent()

        RaiseEvent LeaveEvent()

    End Sub
End Class
