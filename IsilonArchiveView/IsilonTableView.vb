Public Class IsilonTableView

    Private mForm As frmIsilonTable
    Public Property Form() As frmIsilonTable
        Get
            Return mForm
        End Get
        Set(ByVal value As frmIsilonTable)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        If Form.IsDisposed Then mForm = New frmIsilonTable(Me)
        Form.Show()

    End Sub

    Public Sub New()

        mForm = New frmIsilonTable(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Private mMyDataTable As DataTable
    Public Property MyDataTable() As DataTable
        Get
            Return mMyDataTable
        End Get
        Set(ByVal value As DataTable)
            mMyDataTable = value
        End Set
    End Property



End Class
