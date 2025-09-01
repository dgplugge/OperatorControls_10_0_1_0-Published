Imports System.IO

Public Class LocalDeletePresenter

    Private mLocalDeleteView As LocalDivaView.LocalDeleteView
    Public Property LocalDeleteView() As LocalDivaView.LocalDeleteView
        Get
            Return mLocalDeleteView
        End Get
        Set(ByVal value As LocalDivaView.LocalDeleteView)
            mLocalDeleteView = value
        End Set
    End Property

    Public Sub OpenPresenter()

        LocalDeleteView = New LocalDivaView.LocalDeleteView
        AddHandler LocalDeleteView.LoadEvent, AddressOf LocalDivaViewLoadEventHandler
        AddHandler LocalDeleteView.LookupEvent, AddressOf LocalDivaViewLookupEventHandler
        AddHandler LocalDeleteView.DeleteEvent, AddressOf LocalDivaViewSingleDeleteEventHandler
        AddHandler LocalDeleteView.MatchEvent, AddressOf LocalDivaViewMatchEventHandler
        AddHandler LocalDeleteView.PurgeEvent, AddressOf LocalDivaViewPurgeEventHandler

        LocalDeleteView.OpenForm()

    End Sub

    Private Sub LocalDivaViewPurgeEventHandler()

        LocalDeleteView.LocalDivaPathList = (From row In LocalDivaInfoTableAdapter.GetDataByComputer(Computer) Select row.LocalDivaPath).ToList

        For Each item In LocalDeleteView.LocalDivaPathList
            LocalDeleteView.StatusList = String.Format("Check {0} ", item)
            LocalDeleteView.Form.ReflectStatusList()
            If Not System.IO.Directory.Exists(item) Then
                Try
                    LocalDivaInfoTableAdapter.DeleteQueryByPath(item)
                    LocalDeleteView.StatusList = String.Format("{0} Removed ", item)
                    LocalDeleteView.Form.ReflectStatusList()
                Catch ex As Exception

                End Try
            End If
        Next

        LocalDeleteView.LocalDivaPathList = (From row In LocalDivaInfoTableAdapter.GetDataByComputer(Computer) Select row.LocalDivaPath).ToList
        LocalDeleteView.MatchFlag = Not LocalDeleteView.LocalDivaPathList.Count = 0
        LocalDeleteView.Form.ReflectLocalDivaPathList()
        LocalDeleteView.Form.ReflectCommands()

    End Sub

    Private mLocalBackupMatch As LocalDivaModel.LocalBackupMatch
    Public Property LocalBackupMatch() As LocalDivaModel.LocalBackupMatch
        Get
            Return mLocalBackupMatch
        End Get
        Set(ByVal value As LocalDivaModel.LocalBackupMatch)
            mLocalBackupMatch = value
        End Set
    End Property

    Private Sub LocalDivaViewMatchEventHandler()

        LocalBackupMatch = New LocalDivaModel.LocalBackupMatch
        LocalBackupMatch.FindMatches()
        'LocalDeleteView.LocalDivaChecksumPairsList = LocalBackupMatch.LocalDivaChecksumPairsList
        'LocalDeleteView.Form.ReflectLocalDivaChecksumPairsList()

        LocalDeleteView.LocalMatchList = LocalBackupMatch.LocalMatchList
        LocalDeleteView.Form.ReflectLocalMatchList()

        LocalDeleteView.BackupMatchList = LocalBackupMatch.BackupMatchList
        LocalDeleteView.Form.ReflectBackupMatchList()

        LocalDeleteView.DeleteFlag = Not LocalBackupMatch.BackupMatchList.Count = 0
        LocalDeleteView.Form.ReflectCommands()

    End Sub

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private mLocalDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalDivaInfoTableAdapter() As LocalDivaDatabase.LocalDivaDataSetTableAdapters.LocalDivaInfoTableAdapter
        Get
            If mLocalDivaInfoTableAdapter Is Nothing Then mLocalDivaInfoTableAdapter = New LocalDivaDatabase.LocalDivaDataSetTableAdapters.LocalDivaInfoTableAdapter
            Return mLocalDivaInfoTableAdapter
        End Get
    End Property

    Private mBackupExperInfoTableAdapter = Nothing
    Public ReadOnly Property BackupExperInfoTableAdapter() As LocalDivaDatabase.LocalDivaDataSetTableAdapters.BackupExperInfoTableAdapter
        Get
            If mBackupExperInfoTableAdapter Is Nothing Then mBackupExperInfoTableAdapter = New LocalDivaDatabase.LocalDivaDataSetTableAdapters.BackupExperInfoTableAdapter
            Return mBackupExperInfoTableAdapter
        End Get
    End Property

    Private mLocalDeleteMatches As LocalDivaModel.LocalDeleteMatches
    Public Property LocalDeleteMatches() As LocalDivaModel.LocalDeleteMatches
        Get
            Return mLocalDeleteMatches
        End Get
        Set(ByVal value As LocalDivaModel.LocalDeleteMatches)
            mLocalDeleteMatches = value
        End Set
    End Property

    Private mLocalPurgeDatabase As LocalDivaModel.LocalPurgeDatabase
    Public Property LocalPurgeDatabase() As LocalDivaModel.LocalPurgeDatabase
        Get
            Return mLocalPurgeDatabase
        End Get
        Set(ByVal value As LocalDivaModel.LocalPurgeDatabase)
            mLocalPurgeDatabase = value
        End Set
    End Property

    Private Sub DeleteSinglePath(path As String)

        ' delete experiement which have been backed up
        ' remove the local experiment from the local database
        Dim SingleMatchList = New List(Of String)
        SingleMatchList.Add(path)

        LocalDeleteMatches = New LocalDivaModel.LocalDeleteMatches(SingleMatchList)
        AddHandler LocalDeleteMatches.DeleteErrorEvent, AddressOf LocalDeleteMatchesDeleteErrorEventHandler
        AddHandler LocalDeleteMatches.DeleteSuccessEvent, AddressOf LocalDeleteMatchesDeleteSuccessEventHandler
        AddHandler LocalDeleteMatches.DeleteDoneEvent, AddressOf LocalDeleteMatchesDeleteDoneEventHandler
        LocalDeleteMatches.DeleteMatchList()

        LocalPurgeDatabase = New LocalDivaModel.LocalPurgeDatabase(SingleMatchList)
        AddHandler LocalPurgeDatabase.PurgeErrorEvent, AddressOf LocalPurgeDatabasePurgeErrorEventHandler
        AddHandler LocalPurgeDatabase.PurgeSuccessEvent, AddressOf LocalPurgeDatabasePurgeSuccessEventHandler
        AddHandler LocalPurgeDatabase.PurgeDoneEvent, AddressOf LocalPurgeDatabasePurgeDoneEventHandler
        LocalPurgeDatabase.PurgeList()

    End Sub

    Private Sub DeleteAllPaths()

        ' delete experiement which have been backed up
        ' remove the local experiment from the local database
        If Not LocalDeleteView.LocalMatchList.Count = 0 Then

            LocalDeleteView.StatusList = String.Format("{0} paths to be deleted", LocalDeleteView.LocalMatchList.Count)
            LocalDeleteView.Form.ReflectStatusList()

            If MsgBox(String.Format("Delete {0} local experiments", LocalDeleteView.LocalMatchList.Count), MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then

                LocalDeleteMatches = New LocalDivaModel.LocalDeleteMatches(LocalDeleteView.LocalMatchList)
                AddHandler LocalDeleteMatches.DeleteErrorEvent, AddressOf LocalDeleteMatchesDeleteErrorEventHandler
                AddHandler LocalDeleteMatches.DeleteSuccessEvent, AddressOf LocalDeleteMatchesDeleteSuccessEventHandler
                AddHandler LocalDeleteMatches.DeleteDoneEvent, AddressOf LocalDeleteMatchesDeleteDoneEventHandler
                LocalDeleteMatches.DeleteMatchList()

                LocalDeleteView.StatusList = String.Format("{0} errors", LocalDeleteMatches.ErrorList.Count)
                LocalDeleteView.Form.ReflectStatusList()

                For Each item In LocalDeleteMatches.ErrorList
                    LocalDeleteView.StatusList = item
                    LocalDeleteView.Form.ReflectStatusList()
                Next

                LocalDeleteView.StatusList = String.Format("{0} paths to be purged from database", LocalDeleteView.LocalMatchList.Count)
                LocalDeleteView.Form.ReflectStatusList()

                LocalPurgeDatabase = New LocalDivaModel.LocalPurgeDatabase(LocalDeleteView.LocalMatchList)
                AddHandler LocalPurgeDatabase.PurgeErrorEvent, AddressOf LocalPurgeDatabasePurgeErrorEventHandler
                AddHandler LocalPurgeDatabase.PurgeSuccessEvent, AddressOf LocalPurgeDatabasePurgeSuccessEventHandler
                AddHandler LocalPurgeDatabase.PurgeDoneEvent, AddressOf LocalPurgeDatabasePurgeDoneEventHandler
                LocalPurgeDatabase.PurgeList()

                LocalDeleteView.StatusList = String.Format("Delete {0} complete ", LocalDeleteView.LocalMatchList.Count)
                LocalDeleteView.Form.ReflectStatusList()
            Else
                LocalDeleteView.StatusList = String.Format("Delete {0} aborted ", LocalDeleteView.LocalMatchList.Count)
                LocalDeleteView.Form.ReflectStatusList()
            End If

        Else
            LocalDeleteView.StatusList = String.Format("Nothing to delete")
            LocalDeleteView.Form.ReflectStatusList()
        End If



    End Sub


    Private Sub LocalDivaViewSingleDeleteEventHandler()

        If LocalDeleteView.DeleteAllFlag Then
            DeleteAllPaths()
        Else
            DeleteSinglePath(LocalDeleteView.SingleDeletePath)
        End If

    End Sub


    Private Sub LocalDivaViewDeleteEventHandler()

        ' delete experiement which have been backed up
        ' remove the local experiment from the local database
        LocalDeleteMatches = New LocalDivaModel.LocalDeleteMatches(LocalBackupMatch.BackupMatchList)
        AddHandler LocalDeleteMatches.DeleteErrorEvent, AddressOf LocalDeleteMatchesDeleteErrorEventHandler
        AddHandler LocalDeleteMatches.DeleteSuccessEvent, AddressOf LocalDeleteMatchesDeleteSuccessEventHandler
        AddHandler LocalDeleteMatches.DeleteDoneEvent, AddressOf LocalDeleteMatchesDeleteDoneEventHandler
        LocalDeleteMatches.DeleteMatchList()

        LocalPurgeDatabase = New LocalDivaModel.LocalPurgeDatabase(LocalBackupMatch.BackupMatchList)
        AddHandler LocalPurgeDatabase.PurgeErrorEvent, AddressOf LocalPurgeDatabasePurgeErrorEventHandler
        AddHandler LocalPurgeDatabase.PurgeSuccessEvent, AddressOf LocalPurgeDatabasePurgeSuccessEventHandler
        AddHandler LocalPurgeDatabase.PurgeDoneEvent, AddressOf LocalPurgeDatabasePurgeDoneEventHandler
        LocalPurgeDatabase.PurgeList()

    End Sub

    Private Sub LocalPurgeDatabasePurgeDoneEventHandler(flg As Boolean)

        If flg Then
            LocalDeleteView.StatusList = String.Format("Successful database purge")
        Else
            LocalDeleteView.StatusList = String.Format("Unsuccessful database purge")
        End If
        LocalDeleteView.Form.ReflectStatusList()

    End Sub

    Private Sub LocalPurgeDatabasePurgeSuccessEventHandler(path As String)

        LocalDeleteView.StatusList = String.Format("{0} purged from database", path)
        LocalDeleteView.Form.ReflectStatusList()

    End Sub

    Private Sub LocalPurgeDatabasePurgeErrorEventHandler(path As String)

        LocalDeleteView.StatusList = String.Format("{0} error", path)
        LocalDeleteView.Form.ReflectStatusList()

    End Sub

    Private Sub LocalDeleteMatchesDeleteDoneEventHandler(flg As Boolean)

        If flg Then
            LocalDeleteView.StatusList = String.Format("Successful delete")
        Else
            LocalDeleteView.StatusList = String.Format("Unsuccessful delete")
        End If
        LocalDeleteView.Form.ReflectStatusList()

    End Sub

    Private Sub LocalDeleteMatchesDeleteSuccessEventHandler(path As String)

        LocalDeleteView.StatusList = String.Format("{0} deleted", path)
        LocalDeleteView.Form.ReflectStatusList()

    End Sub

    Private Sub LocalDeleteMatchesDeleteErrorEventHandler(path As String)

        LocalDeleteView.StatusList = String.Format("{0} error", path)
        LocalDeleteView.Form.ReflectStatusList()

    End Sub

    Private Sub LocalDivaViewLookupEventHandler()

        LocalDeleteView.LocalDivaPathList = (From row In LocalDivaInfoTableAdapter.GetDataByComputer(Computer) Select row.LocalDivaPath).ToList
        LocalDeleteView.MatchFlag = Not LocalDeleteView.LocalDivaPathList.Count = 0
        LocalDeleteView.Form.ReflectLocalDivaPathList()
        LocalDeleteView.Form.ReflectCommands()

    End Sub

    Private Sub LocalDivaViewLoadEventHandler()

        LocalDeleteView.Form.ReflectCommands()

    End Sub

End Class
