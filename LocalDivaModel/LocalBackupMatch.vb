Public Class LocalBackupMatch

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private mBackupExperInfoTableAdapter = Nothing
    Public ReadOnly Property BackupExperInfoTableAdapter() As LocalDivaDatabase.LocalDivaDataSetTableAdapters.BackupExperInfoTableAdapter
        Get
            If mBackupExperInfoTableAdapter Is Nothing Then mBackupExperInfoTableAdapter = New LocalDivaDatabase.LocalDivaDataSetTableAdapters.BackupExperInfoTableAdapter
            Return mBackupExperInfoTableAdapter
        End Get
    End Property

    Private mLocalDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalDivaInfoTableAdapter() As LocalDivaDatabase.LocalDivaDataSetTableAdapters.LocalDivaInfoTableAdapter
        Get
            If mLocalDivaInfoTableAdapter Is Nothing Then mLocalDivaInfoTableAdapter = New LocalDivaDatabase.LocalDivaDataSetTableAdapters.LocalDivaInfoTableAdapter
            Return mLocalDivaInfoTableAdapter
        End Get
    End Property

    Private mLocalChecksumList As List(Of String)
    Public Property LocalChecksumList() As List(Of String)
        Get
            Return mLocalChecksumList
        End Get
        Set(ByVal value As List(Of String))
            mLocalChecksumList = value
        End Set
    End Property

    Private mLocalDivaPathList As List(Of String)
    Public Property LocalDivaPathList() As List(Of String)
        Get
            Return mLocalDivaPathList
        End Get
        Set(ByVal value As List(Of String))
            mLocalDivaPathList = value
        End Set
    End Property

    Private mLocalDivaChecksumPairsList As List(Of String)
    Public Property LocalDivaChecksumPairsList() As List(Of String)
        Get
            Return mLocalDivaChecksumPairsList
        End Get
        Set(ByVal value As List(Of String))
            mLocalDivaChecksumPairsList = value
        End Set
    End Property

    Private mLocalMatchList As List(Of String)
    Public Property LocalMatchList() As List(Of String)
        Get
            Return mLocalMatchList
        End Get
        Set(ByVal value As List(Of String))
            mLocalMatchList = value
        End Set
    End Property


    Private mBackupMatchList As List(Of String)
    Public Property BackupMatchList() As List(Of String)
        Get
            Return mBackupMatchList
        End Get
        Set(ByVal value As List(Of String))
            mBackupMatchList = value
        End Set
    End Property
    Public Sub FindMatches()

        LocalChecksumList = (From row In LocalDivaInfoTableAdapter.GetDataByComputer(Computer) Select row.Checksum).ToList
        LocalDivaPathList = (From row In LocalDivaInfoTableAdapter.GetDataByComputer(Computer) Select row.LocalDivaPath).ToList

        LocalDivaChecksumPairsList = New List(Of String)
        For idx = 0 To LocalDivaPathList.Count - 1
            '            LocalDivaChecksumPairsList.Add(String.Format("{0} {1}", LocalChecksumList(idx), LocalDivaPathList(idx)))
            LocalDivaChecksumPairsList.Add(String.Format("{0}", LocalDivaPathList(idx)))
        Next

        BackupMatchList = New List(Of String)
        LocalMatchList = New List(Of String)
        For Each item In LocalChecksumList
            If Not BackupExperInfoTableAdapter.GetDataByCheckSum(item).Count = 0 Then
                Dim info = (From row In BackupExperInfoTableAdapter.GetDataByCheckSum(item) Select row.LocalDivaPath).First
                BackupMatchList.Add(info)
                Dim info2 = (From row In LocalDivaInfoTableAdapter.GetDataByChecksum(item) Select row.LocalDivaPath).First
                LocalMatchList.Add(info2)
            End If
        Next

    End Sub

End Class
