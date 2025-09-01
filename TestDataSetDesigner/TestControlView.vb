Public Class TestControlView

    Private mForm As frmTestControl
    Public Property Form() As frmTestControl
        Get
            Return mForm
        End Get
        Set(ByVal value As frmTestControl)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        'If Form.IsDisposed Then mForm = New frmDataGridTable(Me)
        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmTestControl(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Friend WithEvents FcsRunRootInfoTableAdapter As FcsRunTransferModel.DataSetFlowControlTableAdapters.FcsRunRootInfoTableAdapter
    Friend WithEvents DataSetFlowControl As FcsRunTransferModel.DataSetFlowControl


End Class
