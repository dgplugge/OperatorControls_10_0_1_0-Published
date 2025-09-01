Imports System.Data.SqlClient

Public Class IsilonUserRuns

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

    Private mLastRun = Nothing
    Public ReadOnly Property LastRun() As String
        Get
            If mLastRun Is Nothing Then mUserExistsFlag = ReadRunDatabase()
            Return mLastRun
        End Get
    End Property

    Private mSortedRunList = Nothing
    Public ReadOnly Property SortedRunList() As List(Of String)
        Get
            If mSortedRunList Is Nothing Then mUserExistsFlag = ReadRunDatabase()
            Return mSortedRunList
        End Get
    End Property

    Private mSortedRunNameList = Nothing
    Public ReadOnly Property SortedRunNameList() As List(Of String)
        Get
            If mSortedRunNameList Is Nothing Then mUserExistsFlag = ReadRunDatabase()
            Return mSortedRunNameList
        End Get
    End Property

    Private mLastRunName = Nothing
    Public ReadOnly Property LastRunName() As String
        Get
            If mLastRunName Is Nothing Then ReadRunDatabase()
            Return mLastRunName
        End Get
    End Property

    Private mDBConnection As IsilonDBConnection
    Public Property DBConnection() As IsilonDBConnection
        Get
            Return mDBConnection
        End Get
        Set(ByVal value As IsilonDBConnection)
            mDBConnection = value
        End Set
    End Property

    Private mQueryUserRunsCount = Nothing
    Public ReadOnly Property QueryUserRunsCount() As String
        Get
            If mQueryUserRunsCount Is Nothing Then
                mQueryUserRunsCount = "Select  COUNT(*) FROM [FCSRunsSamples].[dbo].[FCSRunInfo] "
                mQueryUserRunsCount += "WHERE [FcsUser] = @FcsUser "
            End If
            Return mQueryUserRunsCount
        End Get
    End Property


    Private mQueryUserRuns = Nothing
    Public ReadOnly Property QueryUserRuns() As String
        Get
            If mQueryUserRuns Is Nothing Then
                mQueryUserRuns = "Select  [FcsRun], [UniqueName] FROM [FCSRunsSamples].[dbo].[FCSRunInfo] "
                mQueryUserRuns += "WHERE [FcsUser] = @FcsUser "
                mQueryUserRuns += "ORDER BY [FcsRun] DESC"
            End If
            Return mQueryUserRuns
        End Get
    End Property

    Private Function ReadRunCountFromDatabase() As Integer

        ReadRunCountFromDatabase = 0

        Dim SqlCom = New SqlCommand(QueryUserRunsCount, DBConnection.MyDatabaseConnection)
        SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = Username

        Try

            ReadRunCountFromDatabase = SqlCom.ExecuteScalar()

        Catch ex As Exception

        End Try

    End Function

    Private Function ReadRunDatabase() As Boolean

        ReadRunDatabase = False
        DBConnection = New IsilonDBConnection()
        DBConnection.MyDatabaseConnection.Open()
        If Not ReadRunCountFromDatabase() = 0 Then

            mSortedRunList = New List(Of String)
            mSortedRunNameList = New List(Of String)
            mLastRunName = ""
            mLastRun = ""

            Dim SqlCom = New SqlCommand(QueryUserRuns, DBConnection.MyDatabaseConnection)
            SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = Username

            Try
                Using dr As IDataReader = SqlCom.ExecuteReader()

                    While dr.Read
                        mSortedRunList.add(dr.GetString(0))
                        mSortedRunNameList.add(dr.GetString(1))
                    End While
                    mLastRun = mSortedRunList(0)
                    mLastRunName = mSortedRunNameList(0)
                    dr.Close()
                    ReadRunDatabase = True

                End Using
            Catch ex As Exception

            End Try

        End If

        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Function

    Public Sub New(user As String)

        mUsername = user

    End Sub



End Class
