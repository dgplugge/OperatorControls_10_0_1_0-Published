Public Class AuthorizeView

    Private mForm As frmAuthorize
    Public Property Form() As frmAuthorize
        Get
            Return mForm
        End Get
        Set(ByVal value As frmAuthorize)
            mForm = value
        End Set
    End Property

    Public Property CurrentOperator As Object
    Public Property CurrentPassword As String
    Public Property Operators As List(Of String)

    Public Property Status As String

    Private mValidatedUserFlag As Boolean = False
    Public Property ValidatedUserFlag() As Boolean
        Get
            Return mValidatedUserFlag
        End Get
        Set(ByVal value As Boolean)
            mValidatedUserFlag = value
        End Set
    End Property

    Private mValidOperatorFlag As Boolean = False
    Public Property ValidOperatorFlag() As Boolean
        Get
            Return mValidOperatorFlag
        End Get
        Set(ByVal value As Boolean)
            mValidOperatorFlag = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmAuthorize(Me)

    End Sub

    Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event AuthorizeEvent()
    Public Sub TriggerAuthorizeEvent()

        RaiseEvent AuthorizeEvent()

    End Sub


End Class
