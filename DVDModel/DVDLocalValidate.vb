Public Class DVDLocalValidate

    Private mDVDLocalDivaTableTableAdapter = Nothing
    Public ReadOnly Property DVDLocalDivaTableTableAdapter() As DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
        Get
            If mDVDLocalDivaTableTableAdapter Is Nothing Then mDVDLocalDivaTableTableAdapter = New DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
            Return mDVDLocalDivaTableTableAdapter
        End Get
    End Property

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Public Property CurrentData As DVDLocalDataSet.DVDLocalDivaTableDataTable

    Public Sub ValidateDB()

        CurrentData = DVDLocalDivaTableTableAdapter.GetDataByDateOrder(Computer)

        For Each row In CurrentData
            If Not System.IO.Directory.Exists(row.LocalDivaPath.Trim) Then
                ' path is now gone - modify DB
                If System.IO.Directory.Exists(row.DVDPath.Trim) Then
                    ' successfully moved to DVD - update record
                    DVDLocalDivaTableTableAdapter.UpdateLocalToDVDTarget(Computer, row.LocalDivaPath.Trim)
                Else
                    ' data no longer exists - delete
                    DVDLocalDivaTableTableAdapter.DeleteRecordQuery(Computer, row.LocalDivaPath.Trim)
                End If
            End If
        Next

    End Sub


End Class
