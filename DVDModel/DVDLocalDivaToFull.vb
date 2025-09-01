Public Class DVDLocalDivaToFull

    Private mDVDLocalDivaTableDataTable = Nothing
    Public ReadOnly Property DVDLocalDivaTableDataTable() As DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
        Get
            If mDVDLocalDivaTableDataTable Is Nothing Then mDVDLocalDivaTableDataTable = New DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
            Return mDVDLocalDivaTableDataTable
        End Get
    End Property

    Private mDVDLocalScanTableTableAdapter = Nothing
    Public ReadOnly Property DVDLocalScanTableTableAdapter() As DVDLocalDataSetTableAdapters.DVDLocalScanTableTableAdapter
        Get
            If mDVDLocalScanTableTableAdapter Is Nothing Then mDVDLocalScanTableTableAdapter = New DVDLocalDataSetTableAdapters.DVDLocalScanTableTableAdapter
            Return mDVDLocalScanTableTableAdapter
        End Get
    End Property

    Public Sub CullFullDatabase()

        Dim rows = DVDLocalDivaTableDataTable.GetDataByDateOrder(DVDLocalController.Computer)
        Dim paths = (From row In rows Select row.LocalDivaPath).ToList
        For Each item In paths
            If Not System.IO.Directory.Exists(item) Then
                DVDLocalDivaTableDataTable.DeleteRecordQuery(DVDLocalController.Computer, item)
            End If
        Next

    End Sub

    Public Sub UpdateDatabase()

        'Dim fullrows = DVDLocalDivaTableDataTable.GetDataByDateOrder(DVDLocalController.Computer)
        'Dim allpaths = (From row In fullrows Select row.LocalDivaPath).ToList
        'Dim divarows = DVDLocalScanTableTableAdapter.GetDataByDateOrder(DVDLocalController.Computer)
        'Dim divapaths = (From row In divarows Select row.LocalDivaPath).ToList

        'Dim movetofull = divapaths.Except(allpaths).ToList

        ' DVDLocalDivaTableDataTable.InsertQueryFromScan(DVDLocalController.Computer)

    End Sub

End Class
