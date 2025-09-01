Public Class ReportView

    Private mForm = Nothing
    Public ReadOnly Property Form() As frmReport
        Get
            If mForm Is Nothing Then mForm = New frmReport
            Return mForm
        End Get
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmReport(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mRunOrder As List(Of String)
    Public Property RunOrder() As List(Of String)
        Get
            Return mRunOrder
        End Get
        Set(ByVal value As List(Of String))
            mRunOrder = value
        End Set
    End Property

    Private mData_Root As String
    Public Property Data_Root() As String
        Get
            Return mData_Root
        End Get
        Set(ByVal value As String)
            mData_Root = value
        End Set
    End Property


End Class
