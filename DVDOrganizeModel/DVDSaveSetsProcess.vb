Public Class DVDSaveSetsProcess

    Private mLocalDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalDivaInfoTableAdapter() As LocalDivaDatabase.LocalDivaDataSetTableAdapters.LocalDivaInfoTableAdapter
        Get
            If mLocalDivaInfoTableAdapter Is Nothing Then mLocalDivaInfoTableAdapter = New LocalDivaDatabase.LocalDivaDataSetTableAdapters.LocalDivaInfoTableAdapter
            Return mLocalDivaInfoTableAdapter
        End Get
    End Property

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private mDVDSaveSetList = Nothing
    Public ReadOnly Property DVDSaveSetList() As List(Of DVDSaveSets)
        Get
            If mDVDSaveSetList Is Nothing Then LoadList()
            Return mDVDSaveSetList
        End Get
    End Property

    Private mDivaArchiveLogTableAdapter = Nothing
    Public ReadOnly Property DivaArchiveLogTableAdapter() As DivaArchiveDatabase.ArchiveDataSetTableAdapters.DivaArchiveLogTableAdapter
        Get
            If mDivaArchiveLogTableAdapter Is Nothing Then mDivaArchiveLogTableAdapter = New DivaArchiveDatabase.ArchiveDataSetTableAdapters.DivaArchiveLogTableAdapter
            Return mDivaArchiveLogTableAdapter
        End Get
    End Property

    Public Sub VerifyUpload()

        Dim infolist = (From row In LocalDivaInfoTableAdapter.GetDataByComputer(Computer)
                        Where row.AssignedUserFlag
                        Select row.LocalDivaPath, row.Checksum).ToList

        For Each item In infolist
            If Not DivaArchiveLogTableAdapter.ScalarQueryChecksumCount(item.Checksum) = 0 Then
                Try
                    LocalDivaInfoTableAdapter.UpdateQueryMarkUploaded(item.Checksum, item.LocalDivaPath)
                Catch ex As Exception

                End Try
            End If
        Next

    End Sub

    Private Sub LoadList()

        mDVDSaveSetList = (From row In LocalDivaInfoTableAdapter.GetDataByComputer(Computer)
                           Where row.AssignedUserFlag And row.UploadFlag
                           Select
                                New DVDSaveSets(row.LocalDivaPath, row.ExperSize, "", "", row.ExperDate, row.Cytometer)
                           Order By Function(row) row.ExperDate).ToList

    End Sub


End Class
