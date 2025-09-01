Public Class DataGridTableBindingView

    Private mForm As frmDataGridTableBinding
    Public Property Form() As frmDataGridTableBinding
        Get
            Return mForm
        End Get
        Set(ByVal value As frmDataGridTableBinding)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        'If Form.IsDisposed Then mForm = New frmDataGridTable(Me)
        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmDataGridTableBinding(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

End Class
