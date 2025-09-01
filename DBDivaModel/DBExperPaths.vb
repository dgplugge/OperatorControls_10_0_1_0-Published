Imports System.Data.SqlClient

Public Class DBExperPaths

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

    Private mQueryUserRunsCount = Nothing
    Public ReadOnly Property QueryPathCount() As String
        Get
            If mQueryUserRunsCount Is Nothing Then
                mQueryUserRunsCount = "Select COUNT(*) FROM [FCSRunsSamples].[dbo].[ExperRootPaths] "
            End If
            Return mQueryUserRunsCount
        End Get
    End Property


    Private mQueryAllPaths = Nothing
    Public ReadOnly Property QueryAllPaths() As String
        Get
            If mQueryAllPaths Is Nothing Then
                mQueryAllPaths = "Select  [ExperRootPath] FROM [FCSRunsSamples].[dbo].[ExperRootPaths] "
            End If
            Return mQueryAllPaths
        End Get
    End Property

    Private mErrorMessage As String
    Public Property ErrorMessage() As String
        Get
            Return mErrorMessage
        End Get
        Set(ByVal value As String)
            mErrorMessage = value
        End Set
    End Property

    Private Function ReadPathCountFromDatabase() As Integer

        ReadPathCountFromDatabase = 0

        Dim SqlCom = New SqlCommand(QueryPathCount, DBConnection.MyDatabaseConnection)

        Try

            ReadPathCountFromDatabase = SqlCom.ExecuteScalar()

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\DivaLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try

    End Function

    Private mDBConnection As DBConnectionModel.DBConnection
    Public Property DBConnection() As DBConnectionModel.DBConnection
        Get
            Return mDBConnection
        End Get
        Set(ByVal value As DBConnectionModel.DBConnection)
            mDBConnection = value
        End Set
    End Property

    Private Function ReadRunDatabase() As Boolean

        ReadRunDatabase = False
        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

        If ReadPathCountFromDatabase() = 0 Then PopulateFcsRunPaths()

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
            IO.File.AppendAllText("C:\Users\Public\Documents\DivaLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try

        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Function

    Private mSQLInsertPath = Nothing
    Public ReadOnly Property SQLInsertPath() As String
        Get
            If mSQLInsertPath Is Nothing Then
                mSQLInsertPath = "INSERT INTO [FCSRunsSamples].[dbo].[ExperRootPaths](ExperRootPath)"
                mSQLInsertPath += " VALUES(@ExperRootPath)"
            End If
            Return mSQLInsertPath
        End Get
    End Property

    Public Function InsertPath(path As String)

        InsertPath = False

        Try
            Dim SqlCom = New SqlCommand(SQLInsertPath, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@ExperRootPath", SqlDbType.NVarChar).Value = path

            SqlCom.ExecuteNonQuery()
            InsertPath = True

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\DivaLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try


    End Function

    Private Sub PopulateFcsRunPaths()

        For Each item In ServerConfigModel.ServerPaths.ServerExperimentsList
            InsertPath(item)
        Next

    End Sub

    Public Sub New()

    End Sub


End Class
