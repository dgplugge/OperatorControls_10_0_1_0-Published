Public Class DVDLocalPrune

    Private mDVDLocalDivaTableDataTable = Nothing
    Public ReadOnly Property DVDLocalDivaTableDataTable() As DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
        Get
            If mDVDLocalDivaTableDataTable Is Nothing Then mDVDLocalDivaTableDataTable = New DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
            Return mDVDLocalDivaTableDataTable
        End Get
    End Property

    Public Sub ClearDVDDatatbase()

        DVDLocalDivaTableDataTable.DeleteQueryAllComputer(DVDLocalController.Computer)

    End Sub

    Private mDVDLocalScanTableTableAdapter = Nothing
    Public ReadOnly Property DVDLocalScanTableTableAdapter() As DVDLocalDataSetTableAdapters.DVDLocalScanTableTableAdapter
        Get
            If mDVDLocalScanTableTableAdapter Is Nothing Then mDVDLocalScanTableTableAdapter = New DVDLocalDataSetTableAdapters.DVDLocalScanTableTableAdapter
            Return mDVDLocalScanTableTableAdapter
        End Get
    End Property

    Public Sub ClearScanDatatbase()

        DVDLocalScanTableTableAdapter.DeleteQueryAllScanComputer(DVDLocalController.Computer)

    End Sub



End Class
