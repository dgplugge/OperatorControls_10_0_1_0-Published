Imports DBTableClasses

Public Class OrmCompositeFcsRunList

    Public Sub New(user As String)

        mUsername = user

    End Sub

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Private mOrmFullFcsRunsTable = Nothing
    Public ReadOnly Property OrmFullFcsRunsTable() As OrmFullFcsRunsTable
        Get
            If mOrmFullFcsRunsTable Is Nothing Then mOrmFullFcsRunsTable = New OrmFullFcsRunsTable(Username)
            Return mOrmFullFcsRunsTable
        End Get
    End Property

    Private mOrmFcsRunsWatcherTableQuery As OrmFcsRunsWatcherTableQuery
    Public ReadOnly Property OrmFcsRunsWatcherTableQuery() As OrmFcsRunsWatcherTableQuery
        Get
            If mOrmFcsRunsWatcherTableQuery Is Nothing Then mOrmFcsRunsWatcherTableQuery = New OrmFcsRunsWatcherTableQuery(Username)
            Return mOrmFcsRunsWatcherTableQuery
        End Get
    End Property

    Private mOrmFcsWatcherLogQuery As OrmFcsWatcherLogQuery
    Public ReadOnly Property OrmFcsWatcherLogQuery() As OrmFcsWatcherLogQuery
        Get
            If mOrmFcsWatcherLogQuery Is Nothing Then mOrmFcsWatcherLogQuery = New OrmFcsWatcherLogQuery(Username)
            Return mOrmFcsWatcherLogQuery
        End Get
    End Property

    Public Class FcsRunNumComparer

        Implements IComparer(Of DBTableClasses.FullFcsRunsTable)

        Public Function Compare(x As FullFcsRunsTable, y As FullFcsRunsTable) As Integer Implements IComparer(Of FullFcsRunsTable).Compare
            Return New CaseInsensitiveComparer().Compare(
                         y.FcsRunNumber, x.FcsRunNumber)
        End Function

    End Class

    Private Sub PopulateFcsUserRunsList()

        mFullFcsUserRunsList = OrmFullFcsRunsTable.FullFcsUserRunsList

        For Each item In OrmFcsRunsWatcherTableQuery.FullFcsUserRunsList
            If FullFcsUserRunsList.Find(Function(p As DBTableClasses.FullFcsRunsTable) p.FcsRunPath = item.FcsRunPath) Is Nothing Then mFullFcsUserRunsList.add(item)
        Next
        For Each item In OrmFcsWatcherLogQuery.FullFcsUserRunsList
            If FullFcsUserRunsList.Find(Function(p As DBTableClasses.FullFcsRunsTable) p.FcsRunPath = item.FcsRunPath) Is Nothing Then mFullFcsUserRunsList.add(item)
        Next

        mFullFcsUserRunsList.Sort(New FcsRunNumComparer)

        mRxxxxxList = New List(Of String)
        For Each item In FullFcsUserRunsList
            mRxxxxxList.add(item.Rxxxxx)
        Next

    End Sub

    Private mRxxxxxList = Nothing
    Public ReadOnly Property RxxxxxList() As List(Of String)
        Get
            If mRxxxxxList Is Nothing Then PopulateFcsUserRunsList()
            Return mRxxxxxList
        End Get
    End Property


    Private mFullFcsUserRunsList = Nothing
    Public ReadOnly Property FullFcsUserRunsList() As List(Of DBTableClasses.FullFcsRunsTable)
        Get
            If mFullFcsUserRunsList Is Nothing Then PopulateFcsUserRunsList
            Return mFullFcsUserRunsList
        End Get
    End Property

End Class
