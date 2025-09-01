Public Class FcsRunRootsView

    Private mForm As frmFcsRunRoots
    Public Property Form() As frmFcsRunRoots
        Get
            Return mForm
        End Get
        Set(ByVal value As frmFcsRunRoots)
            mForm = value
        End Set
    End Property

    Private mMyDataTable As DataTable
    Public Property MyDataTable As DataTable
        Get
            Return mMyDataTable
        End Get
        Set(value As DataTable)
            mMyDataTable = value
        End Set
    End Property

    Public Sub OpenForm()

        If Form.IsDisposed Then mForm = New frmFcsRunRoots(Me)
        Form.Show()

    End Sub

    Public Sub New()

        mForm = New frmFcsRunRoots(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub



End Class
