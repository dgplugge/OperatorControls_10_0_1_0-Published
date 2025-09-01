Imports System.Data.SqlClient
Imports IsilonDatabaseModel

Public Class DBRunTracker

    Private mPathsExist = Nothing
    Public ReadOnly Property PathsExist() As Boolean
        Get
            If mPathsExist Is Nothing Then mPathsExist = ReadRunDatabase()
            Return mPathsExist
        End Get
    End Property

    Private mPathList = Nothing
    Public ReadOnly Property PathList() As List(Of String)
        Get
            If mPathList Is Nothing Then mPathsExist = ReadRunDatabase()
            Return mPathList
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
    Public ReadOnly Property QueryPathCount() As String
        Get
            If mQueryUserRunsCount Is Nothing Then
                mQueryUserRunsCount = "Select COUNT(*) FROM [FCSRunsSamples].[dbo].[FcsWatcherLog] "
            End If
            Return mQueryUserRunsCount
        End Get
    End Property


    Private mQueryAllPaths = Nothing
    Public ReadOnly Property QueryAllPaths() As String
        Get
            If mQueryAllPaths Is Nothing Then
                mQueryAllPaths = "Select  [FcsFullPath] FROM [FCSRunsSamples].[dbo].[FcsWatcherLog] "
            End If
            Return mQueryAllPaths
        End Get
    End Property

    Private Function ReadPathCountFromDatabase() As Integer

        ReadPathCountFromDatabase = 0

        Dim SqlCom = New SqlCommand(QueryPathCount, DBConnection.MyDatabaseConnection)

        Try

            ReadPathCountFromDatabase = SqlCom.ExecuteScalar()

        Catch ex As Exception

        End Try

    End Function

    Private Function ReadRunDatabase() As Boolean

        ReadRunDatabase = False
        DBConnection = New IsilonDBConnection()
        DBConnection.MyDatabaseConnection.Open()
        '        If ReadPathCountFromDatabase() = 0 Then PopulateExperPaths()

        mPathList = New List(Of String)

        Dim SqlCom = New SqlCommand(QueryAllPaths, DBConnection.MyDatabaseConnection)

        Try
            Using dr As IDataReader = SqlCom.ExecuteReader()

                While dr.Read
                    mPathList.add(dr.GetString(0))
                End While
                dr.Close()
                ReadRunDatabase = True

            End Using
        Catch ex As Exception

        End Try

        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Function

    Private mSQLInsertPath = Nothing
    Public ReadOnly Property SQLInsertPath() As String
        Get
            If mSQLInsertPath Is Nothing Then
                mSQLInsertPath = "INSERT INTO [FCSRunsSamples].[dbo].[FcsWatcherLog](FcsFullPath, CreationTime, FcsOldPath)"
                mSQLInsertPath += " VALUES(@FcsFullPath, @CreationTime, @FcsOldPath)"
            End If
            Return mSQLInsertPath
        End Get
    End Property
    Public Function InsertRenamePath(path As String, old As String)

        InsertRenamePath = False
        DBConnection = New IsilonDBConnection()
        DBConnection.MyDatabaseConnection.Open()

        Try
            Dim SqlCom = New SqlCommand(SQLInsertPath, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@FcsFullPath", SqlDbType.NVarChar).Value = path
            SqlCom.Parameters.Add("@CreationTime", SqlDbType.DateTime).Value = DateTime.Now
            SqlCom.Parameters.Add("@FcsOldPath", SqlDbType.NVarChar).Value = old

            SqlCom.ExecuteNonQuery()
            InsertRenamePath = True

        Catch ex As Exception

        End Try
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()


    End Function

    Public Function InsertPath(path As String) As Boolean

        InsertPath = False
        DBConnection = New IsilonDBConnection()
        DBConnection.MyDatabaseConnection.Open()

        Try
            Dim SqlCom = New SqlCommand(SQLInsertPath, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@FcsFullPath", SqlDbType.NVarChar).Value = path
            SqlCom.Parameters.Add("@CreationTime", SqlDbType.DateTime).Value = DateTime.Now
            SqlCom.Parameters.Add("@FcsOldPath", SqlDbType.NVarChar).Value = DBNull.Value

            SqlCom.ExecuteNonQuery()
            InsertPath = True

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\Log.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()


    End Function

    Public Sub New()

    End Sub


End Class
