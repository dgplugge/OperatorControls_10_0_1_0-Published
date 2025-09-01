Public Class IsilonTransferQueueStatusView

    Private mForm As frmIsilonTransferQueueStatus
    Public Property Form() As frmIsilonTransferQueueStatus
        Get
            Return mForm
        End Get
        Set(ByVal value As frmIsilonTransferQueueStatus)
            mForm = value
        End Set
    End Property

    Public Property Status As String
    Public Property Path As String
    Public Property File As String

    Public Sub New()

        mForm = New frmIsilonTransferQueueStatus(Me)

    End Sub

    Public Sub OpenForm()

        Form.Show()

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub


End Class
