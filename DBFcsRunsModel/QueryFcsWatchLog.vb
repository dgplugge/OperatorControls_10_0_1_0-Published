Imports System.Data.SqlClient
Public Class QueryFcsWatchLog
    Public Sub New(user As String)

        mUsername = user

    End Sub

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Private mDBFcsWatchLog As DBAccessModel.DBFcsWatchLog
    Public Property DBFcsWatchLog() As DBAccessModel.DBFcsWatchLog
        Get
            Return mDBFcsWatchLog
        End Get
        Set(ByVal value As DBAccessModel.DBFcsWatchLog)
            mDBFcsWatchLog = value
        End Set
    End Property

    Private mFullFcsUserRunsList As List(Of DBTableClasses.FullFcsRunsTable)
    Public Property FullFcsUserRunsList() As List(Of DBTableClasses.FullFcsRunsTable)
        Get
            Return mFullFcsUserRunsList
        End Get
        Set(ByVal value As List(Of DBTableClasses.FullFcsRunsTable))
            mFullFcsUserRunsList = value
        End Set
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
    Private Function ReadRunDatabase() As Boolean

        ReadRunDatabase = False

        FullFcsUserRunsList = New List(Of DBTableClasses.FullFcsRunsTable)
        DBFcsWatchLog = New DBAccessModel.DBFcsWatchLog(Username)

        If Not DBFcsWatchLog.ReadPathCountFromDatabase() = 0 Then

            Try
                FullFcsUserRunsList = DBFcsWatchLog.FullFcsUserRunsList
                ReadRunDatabase = Not FullFcsUserRunsList.Count = 0
                mLastRun = FullFcsUserRunsList(0).Rxxxxx
                mLastRunName = System.IO.Path.GetFileNameWithoutExtension(FullFcsUserRunsList(0).FcsRunPath)
            Catch ex As Exception

            End Try

        End If

    End Function

    Private mUserExistsFlag = Nothing
    Public ReadOnly Property UserExistsFlag() As Boolean
        Get
            If mUserExistsFlag Is Nothing Then mUserExistsFlag = ReadRunDatabase()
            Return mUserExistsFlag
        End Get
    End Property

    Private mLastRun = Nothing
    Public ReadOnly Property LastRun() As String
        Get
            If mLastRun Is Nothing Then mUserExistsFlag = ReadRunDatabase()
            Return mLastRun
        End Get
    End Property

    Private mLastRunName = Nothing
    Public ReadOnly Property LastRunName() As String
        Get
            If mLastRunName Is Nothing Then mUserExistsFlag = ReadRunDatabase()
            Return mLastRunName
        End Get
    End Property



End Class
