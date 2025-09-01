Public Class ExcelExportView


    Private mForm As frmExcelExpor
    Public Property Form() As frmExcelExpor
        Get
            Return mForm
        End Get
        Set(ByVal value As frmExcelExpor)
            mForm = value
        End Set
    End Property

    Public Sub OpenForm()

        'If Form.IsDisposed Then mForm = New frmDataGridTable(Me)
        Form.ShowDialog()

    End Sub

    Public Sub New()

        mForm = New frmExcelExpor(Me)

    End Sub

    Public Event LoadEvent()
    Public Sub TriggerLoadEvent()

        RaiseEvent LoadEvent()

    End Sub

    Public Event ExportEvent()
    Friend Sub TriggerExportEvent()

        RaiseEvent ExportEvent()

    End Sub

    Public Event SelectYearEvent()
    Friend Sub TriggerSelectYearEvent()

        RaiseEvent SelectYearEvent()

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

    Private mFilename As String = "Diva Table"
    Public Property Filename() As String
        Get
            Return mFilename
        End Get
        Set(ByVal value As String)
            mFilename = value
        End Set
    End Property

    Private mStatus As List(Of String)
    Public Property Status() As List(Of String)
        Get
            Return mStatus
        End Get
        Set(ByVal value As List(Of String))
            mStatus = value
        End Set
    End Property

    Public Property YearList As List(Of String)
    Public Property CurrentYear As Object
End Class
