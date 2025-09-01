Public Class DVDLocalRefresh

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

    Private mFullScanPathList As List(Of String)
    Public Property FullScanPathList() As List(Of String)
        Get
            Return mFullScanPathList
        End Get
        Set(ByVal value As List(Of String))
            mFullScanPathList = value
        End Set
    End Property

    Public Property CurrentData As DVDLocalDataSet.DVDLocalDivaTableDataTable

    Public Shared Event RecordingDBEvent(txt As String)

    Public Sub RefreshDB()

        Dim rows = DVDLocalDivaTableTableAdapter.GetDataByDateOrder(Computer)
        FullScanPathList = (From row In rows Select row.LocalDivaPath).ToList

        ' remove missing from Database
        For Each item In FullScanPathList
            Try
                If Not System.IO.Directory.Exists(item) Then
                    DVDLocalDivaTableTableAdapter.DeleteRecordQuery(Computer, item)
                End If
            Catch ex As Exception

            End Try
        Next

    End Sub

    Public Sub RefreshDBX()

        DVDLocalDivaTableTableAdapter.DeleteQueryAllComputer(Computer)

        For Each item In FullScanPathList
            Try
                RaiseEvent RecordingDBEvent(item)
                Dim DivaExperInfo = New DivaExperModel.DivaExperInfo(item)
                DVDLocalDivaTableTableAdapter.Insert(DivaExperInfo.NciUser, DivaExperInfo.Rxxxxx, DivaExperInfo.RunNum, DivaExperInfo.SerialNumber, Computer,
                DivaExperInfo.Year, DivaExperInfo.DateYYYYMMDD, DivaExperInfo.ExperDate, item, "", DivaExperInfo.Checksum, DivaExperInfo.ExperDiskSpace, True, False, DivaExperInfo.UserAssignedFlag)
            Catch ex As Exception

            End Try
        Next

    End Sub

End Class
