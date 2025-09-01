Imports System.Data.SqlClient
Imports IsilonDatabaseModel

Public Class DBFcsRunReserved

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
                mQueryUserRunsCount = "Select COUNT(*) FROM [FCSRunsSamples].[dbo].[FullFcsRunReserved] "
            End If
            Return mQueryUserRunsCount
        End Get
    End Property


    Private mQueryAllPaths = Nothing
    Public ReadOnly Property QueryAllPaths() As String
        Get
            If mQueryAllPaths Is Nothing Then
                mQueryAllPaths = "Select  [FullReservePath] FROM [FCSRunsSamples].[dbo].[FullFcsRunReserved] "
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

    Public Sub FinalDBDisconnect()

        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Sub

    Public Sub InitialDBConnect()

        DBConnection = New IsilonDBConnection()
        DBConnection.MyDatabaseConnection.Open()

    End Sub
    Private Function ReadRunDatabase() As Boolean

        ReadRunDatabase = False
        '        If ReadPathCountFromDatabase() = 0 Then PopulateExperPaths()
        InitialDBConnect()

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
        FinalDBDisconnect()

    End Function

    Private mSQLInsertPath = Nothing
    Public ReadOnly Property SQLInsertPath() As String
        Get
            If mSQLInsertPath Is Nothing Then
                mSQLInsertPath = "INSERT INTO [FCSRunsSamples].[dbo].[FullFcsRunReserved](FcsUser, ReserveMachine, ReserveDate, ReserveRun, FullReservePath)"
                mSQLInsertPath += " VALUES(@FcsUser, @ReserveMachine, @ReserveDate, @ReserveRun, @FullReservePath)"
            End If
            Return mSQLInsertPath
        End Get
    End Property

    Public Function InsertReserve(info As DBTableClasses.FullFcsRunReserved) As Boolean

        InsertReserve = False

        Try
            Dim SqlCom = New SqlCommand(SQLInsertPath, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = info.FcsUser
            SqlCom.Parameters.Add("@ReserveMachine", SqlDbType.NVarChar).Value = info.ReserveMachine
            SqlCom.Parameters.Add("@ReserveDate", SqlDbType.DateTime).Value = info.ReserveDate
            SqlCom.Parameters.Add("@ReserveRun", SqlDbType.NVarChar).Value = info.ReserveRun
            SqlCom.Parameters.Add("@FullReservePath", SqlDbType.NVarChar).Value = info.FullReservePath

            SqlCom.ExecuteNonQuery()
            InsertReserve = True

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\Log.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try

    End Function

    Public Sub New()

    End Sub


End Class
