Public Class EditProtocolView

    Private mForm As frmEditProtocol
    Public Property Form() As frmEditProtocol
        Get
            Return mForm
        End Get
        Set(ByVal value As frmEditProtocol)
            mForm = value
        End Set
    End Property

    Private mProtocolName As String
    Public Property ProtocolName() As String
        Get
            Return mProtocolName
        End Get
        Set(ByVal value As String)
            mProtocolName = value
        End Set
    End Property

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmEditProtocol(Me)

    End Sub

    Private mViewDataTable As DataTable
    Public Property ViewDataTable() As DataTable
        Get
            Return mViewDataTable
        End Get
        Set(ByVal value As DataTable)
            mViewDataTable = value
        End Set
    End Property

    Public Event SaveProtocolEvent()
    Public Sub TriggerSaveProtocolEvent()

        RaiseEvent SaveProtocolEvent()

    End Sub

End Class
