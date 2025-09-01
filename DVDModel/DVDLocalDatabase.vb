Public Class DVDLocalDatabase

    Private mDVDLocalDivaTableTableAdapter = Nothing
    Public ReadOnly Property DVDLocalDivaTableTableAdapter() As DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
        Get
            If mDVDLocalDivaTableTableAdapter Is Nothing Then mDVDLocalDivaTableTableAdapter = New DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
            Return mDVDLocalDivaTableTableAdapter
        End Get
    End Property

    Private mDivaExperInfo As DivaExperModel.DivaExperInfo
    Public Property DivaExperInfo() As DivaExperModel.DivaExperInfo
        Get
            Return mDivaExperInfo
        End Get
        Set(ByVal value As DivaExperModel.DivaExperInfo)
            mDivaExperInfo = value
        End Set
    End Property

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Public Sub DeletePathRecord(path As String)

        Try
            DVDLocalDivaTableTableAdapter.DeleteRecordQuery(Computer, path)
        Catch ex As Exception

        End Try

    End Sub

    Public Sub DeletePathRecords(pathlist As List(Of String))

        For Each item In pathlist
            Try
                DVDLocalDivaTableTableAdapter.DeleteRecordQuery(Computer, item)
            Catch ex As Exception

            End Try
        Next

    End Sub

    Public Shared Event RecordingDBEvent(txt As String)

    Public Sub RecordLocalDiva(pathlist As List(Of String))

        Dim computer = Environment.MachineName
        For Each item In pathlist
            Try
                RaiseEvent RecordingDBEvent(item)

                DivaExperInfo = New DivaExperModel.DivaExperInfo(item)
                DVDLocalDivaTableTableAdapter.Insert(DivaExperInfo.NciUser, DivaExperInfo.Rxxxxx, DivaExperInfo.RunNum, DivaExperInfo.SerialNumber, computer,
                    DivaExperInfo.Year, DivaExperInfo.DateYYYYMMDD, DivaExperInfo.ExperDate, item, "", DivaExperInfo.Checksum, DivaExperInfo.ExperDiskSpace, False, False, DivaExperInfo.UserAssignedFlag)
            Catch ex As Exception

            End Try
        Next

    End Sub


End Class
