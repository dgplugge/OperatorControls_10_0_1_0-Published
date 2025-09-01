Imports System.Data.SqlClient
Public Class OrmFullFcsRunsTable
    Public Sub New(user As String)

        mUsername = user

    End Sub

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    '    Private mDBConnection As DBConnectionModel.DBConnection
    '    Public Property DBConnection() As DBConnectionModel.DBConnection
    '        Get
    '            Return mDBConnection
    '        End Get
    '        Set(ByVal value As DBConnectionModel.DBConnection)
    '            mDBConnection = value
    '        End Set
    '    End Property

    Private mDBFullFcsRunsTable As DBAccessModel.DBFullFcsRunsTable
    Public Property DBFullFcsRunsTable() As DBAccessModel.DBFullFcsRunsTable
        Get
            Return mDBFullFcsRunsTable
        End Get
        Set(ByVal value As DBAccessModel.DBFullFcsRunsTable)
            mDBFullFcsRunsTable = value
        End Set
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

    Private mFullLastRunPath As String
    Public ReadOnly Property FullLastRunPath() As String
        Get
            Return mFullLastRunPath
        End Get
    End Property
    Private Function ReadRunDatabase() As Boolean

        ReadRunDatabase = False

        mFullFcsUserRunsList = New List(Of DBTableClasses.FullFcsRunsTable)
        DBFullFcsRunsTable = New DBAccessModel.DBFullFcsRunsTable(Username)

        If Not DBFullFcsRunsTable.ReadPathCountFromDatabase() = 0 Then

            Try
                mFullFcsUserRunsList = DBFullFcsRunsTable.FullFcsUserRunsList
                ReadRunDatabase = Not mFullFcsUserRunsList.Count = 0
                mLastRxxxxx = FullFcsUserRunsList(0).Rxxxxx
                mLastRunNum = FullFcsUserRunsList(0).FcsRunNumber
                mLastRunName = System.IO.Path.GetFileNameWithoutExtension(FullFcsUserRunsList(0).FcsRunPath)
                mFullLastRunPath = FullFcsUserRunsList(0).FcsRunPath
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

    Private mLastRunNum = Nothing
    Public ReadOnly Property LastRunNum() As String
        Get
            If mLastRunNum Is Nothing Then mUserExistsFlag = ReadRunDatabase()
            Return mLastRunNum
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



End Class
