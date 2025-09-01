Public Class OrmFcsWatcherLogQuery

    Public Sub New(user As String)

        mUsername = user

    End Sub

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Private mUserExistsFlag = Nothing
    Public ReadOnly Property UserExistsFlag() As Boolean
        Get
            If mUserExistsFlag Is Nothing Then mUserExistsFlag = ReadRunDatabase()
            Return mUserExistsFlag
        End Get
    End Property

    Private mLastRxxxxx = Nothing
    Public ReadOnly Property LastRxxxxx() As String
        Get
            If mLastRxxxxx Is Nothing Then mUserExistsFlag = ReadRunDatabase()
            Return mLastRxxxxx
        End Get
    End Property

    Private mLastRunName = Nothing
    Public ReadOnly Property LastRunName() As String
        Get
            If mLastRunName Is Nothing Then mUserExistsFlag = ReadRunDatabase()
            Return mLastRunName
        End Get
    End Property

    Private mLastRunNum = Nothing
    Public ReadOnly Property LastRunNum() As String
        Get
            If mLastRunNum Is Nothing Then mUserExistsFlag = ReadRunDatabase()
            Return mLastRunNum
        End Get
    End Property

    Private mFullFcsUserRunsList = Nothing
    Public ReadOnly Property FullFcsUserRunsList() As List(Of DBTableClasses.FullFcsRunsTable)
        Get
            If mFullFcsUserRunsList Is Nothing Then mUserExistsFlag = ReadRunDatabase()
            Return mFullFcsUserRunsList
        End Get
    End Property

    Private mFullFcsUserRuns As DBTableClasses.FullFcsRunsTable
    Public Property FullFcsUserRuns() As DBTableClasses.FullFcsRunsTable
        Get
            Return mFullFcsUserRuns
        End Get
        Set(ByVal value As DBTableClasses.FullFcsRunsTable)
            mFullFcsUserRuns = value
        End Set
    End Property

    Private mDBFcsWatcherLog As DBAccessModel.DBFcsWatcherLog
    Public Property DBFcsWatcherLog() As DBAccessModel.DBFcsWatcherLog
        Get
            Return mDBFcsWatcherLog
        End Get
        Set(ByVal value As DBAccessModel.DBFcsWatcherLog)
            mDBFcsWatcherLog = value
        End Set
    End Property
    Private Function ReadRunDatabase() As Boolean

        ReadRunDatabase = False

        mFullFcsUserRunsList = New List(Of DBTableClasses.FullFcsRunsTable)
        DBFcsWatcherLog = New DBAccessModel.DBFcsWatcherLog(Username)

        If Not DBFcsWatcherLog.ReadPathCountFromDatabase() = 0 Then

            Try
                mFullFcsUserRunsList = DBFcsWatcherLog.FullFcsUserRunsList
                ReadRunDatabase = Not mFullFcsUserRunsList.Count = 0
                mLastRxxxxx = FullFcsUserRunsList(0).Rxxxxx
                mLastRunNum = FullFcsUserRunsList(0).FcsRunNumber
                mLastRunName = System.IO.Path.GetFileNameWithoutExtension(mFullFcsUserRunsList(0).FcsRunPath)
            Catch ex As Exception

            End Try

        End If

    End Function


End Class
