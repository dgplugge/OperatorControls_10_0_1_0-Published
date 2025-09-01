Public Class IsilonTransferQueueView

    Private mForm As frmIsilonTransferQueue
    Public Property Form() As frmIsilonTransferQueue
        Get
            Return mForm
        End Get
        Set(ByVal value As frmIsilonTransferQueue)
            mForm = value
        End Set
    End Property

    Public Sub New()

        mForm = New frmIsilonTransferQueue(Me)

    End Sub

    Public Sub OpenForm()

        Form.ShowDialog()

    End Sub

    Private mSourceExper As String
    Public Property SourceExper() As String
        Get
            Return mSourceExper
        End Get
        Set(ByVal value As String)
            mSourceExper = value
        End Set
    End Property
    Private mQueueTable As DataTable
    Public Property QueueTable() As DataTable
        Get
            Return mQueueTable
        End Get
        Set(ByVal value As DataTable)
            mQueueTable = value
        End Set
    End Property

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event ValidateEvent()
    Public Sub TriggerValidateEvent()

        RaiseEvent ValidateEvent()

    End Sub

    Public Property RecordFlag As Boolean = False
    Public Property Status As String
    Public Event QueueExperEvent()
    Friend Sub TriggerQueueExperEvent()

        RaiseEvent QueueExperEvent()

    End Sub

    Public Event TransferExperEvent()
    Friend Sub TriggerTransferExperEvent()

        RaiseEvent TransferExperEvent()

    End Sub
End Class
