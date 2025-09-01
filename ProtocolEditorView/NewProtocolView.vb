Public Class NewProtocolView

    Private mForm As frmNewProtocol
    Public Property Form() As frmNewProtocol
        Get
            Return mForm
        End Get
        Set(ByVal value As frmNewProtocol)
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

        mForm = New frmNewProtocol(Me)

    End Sub



End Class
