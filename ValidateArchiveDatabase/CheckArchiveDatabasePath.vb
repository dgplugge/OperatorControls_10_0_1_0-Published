

Public Class CheckArchiveDatabasePath

    Private mArchivePath As String
    Public ReadOnly Property ArchivePath() As String
        Get
            Return mArchivePath
        End Get
    End Property

    Public Sub New(path As String)

        mArchivePath = path

    End Sub

    Private mArchivePathListFound As List(Of String) = New List(Of String)
    Public ReadOnly Property ArchivePathListFound() As List(Of String)
        Get
            Return mArchivePathListFound
        End Get
    End Property

    Public Function PathExists() As Boolean

        mArchivePathListFound = (From row In DivaArchiveLogTableAdapter.GetDataByCheckPath(ArchivePath) Select row.ServerPath).ToList

        PathExists = Not mArchivePathListFound.Count = 0

    End Function

    Private Shared mDivaArchiveLogTableAdapter = Nothing
    Public Shared ReadOnly Property DivaArchiveLogTableAdapter() As ValidateArchiveDataSetTableAdapters.DivaArchiveLogTableAdapter
        Get
            If mDivaArchiveLogTableAdapter Is Nothing Then mDivaArchiveLogTableAdapter = New ValidateArchiveDataSetTableAdapters.DivaArchiveLogTableAdapter
            Return mDivaArchiveLogTableAdapter
        End Get
    End Property

End Class
