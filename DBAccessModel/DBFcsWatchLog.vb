Imports System.Data.SqlClient
Public Class DBFcsWatchLog

    Private mPathsExist = Nothing
    Public ReadOnly Property PathsExist() As Boolean
        Get
            If mPathsExist Is Nothing Then mPathsExist = ReadRunDatabase()
            Return mPathsExist
        End Get
    End Property

    Private mDBConnection As DBConnectionModel.DBConnection
    Public Property DBConnection() As DBConnectionModel.DBConnection
        Get
            Return mDBConnection
        End Get
        Set(ByVal value As DBConnectionModel.DBConnection)
            mDBConnection = value
        End Set
    End Property

    Private mQueryCountFcsWatchLog = Nothing
    Public ReadOnly Property QueryCountFcsWatchLog() As String
        Get
            If mQueryCountFcsWatchLog Is Nothing Then
                mQueryCountFcsWatchLog = "Select COUNT(*) FROM [FCSRunsSamples].[dbo].[FcsWatchLog] "
                mQueryCountFcsWatchLog += " WHERE  [FcsUser] = @FcsUser "

            End If
            Return mQueryCountFcsWatchLog
        End Get
    End Property


    Private mQueryAllFcsWatchLog = Nothing
    Public ReadOnly Property QueryAllFcsWatchLog() As String
        Get
            If mQueryAllFcsWatchLog Is Nothing Then
                mQueryAllFcsWatchLog = "Select [FcsRunPath] FROM [FCSRunsSamples].[dbo].[FcsWatchLog] "
                mQueryAllFcsWatchLog += " WHERE  [FcsUser] = @FcsUser "
                mQueryAllFcsWatchLog += " ORDER BY  [RunName] DESC "
            End If
            Return mQueryAllFcsWatchLog
        End Get
    End Property

    Private mReadPathCountFromDatabase = Nothing
    Public ReadOnly Property ReadPathCountFromDatabase() As Integer
        Get
            If mReadPathCountFromDatabase Is Nothing Then ReadRunDatabase()
            Return mReadPathCountFromDatabase
        End Get
    End Property
    Public Function DBReadPathCountFromDatabase() As Integer

        mReadPathCountFromDatabase = 0

        Dim SqlCom = New SqlCommand(QueryCountFcsWatchLog, DBConnection.MyDatabaseConnection)
        SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = Username

        Try

            mReadPathCountFromDatabase = SqlCom.ExecuteScalar()

        Catch ex As Exception

        End Try

    End Function

    Private mDBFcsWatchLog = Nothing
    Public ReadOnly Property DBFcsWatchLog() As DBAccessModel.DBFcsWatchLog
        Get
            If mFullFcsUserRunsList Is Nothing Then ReadRunDatabase()
            Return mDBFcsWatchLog
        End Get
    End Property

    Private mFullFcsUserRunsList = Nothing
    Public ReadOnly Property FullFcsUserRunsList() As List(Of DBTableClasses.FullFcsRunsTable)
        Get
            If mFullFcsUserRunsList Is Nothing Then ReadRunDatabase()
            Return mFullFcsUserRunsList
        End Get
    End Property

    Private mFullFcsUserRuns As DBTableClasses.FullFcsRunsTable
    Public Property FullFcsUserRuns() As DBTableClasses.FullFcsRunsTable
        Get
            Return mFullFcsUserRuns
        End Get
        Set(value As DBTableClasses.FullFcsRunsTable)
            mFullFcsUserRuns = value
        End Set
    End Property

    Private Function ReadRunDatabase() As Boolean

        ReadRunDatabase = False
        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

        mFullFcsUserRunsList = New List(Of DBTableClasses.FcsWatchLog)
        mDBFcsWatchLog = New DBAccessModel.DBFcsWatchLog(Username)

        If DBReadPathCountFromDatabase() = 0 Then

            Dim SqlCom = New SqlCommand(QueryAllFcsWatchLog, DBConnection.MyDatabaseConnection)
            SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = Username

            Try
                Using dr As IDataReader = SqlCom.ExecuteReader()

                    While dr.Read
                        FullFcsUserRuns = New DBTableClasses.FullFcsRunsTable(dr.GetString(0))
                        FullFcsUserRunsList.Add(FullFcsUserRuns)
                    End While
                    dr.Close()
                    ReadRunDatabase = True

                End Using
            Catch ex As Exception

            End Try

        End If
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Function

    Private mDivaUserList As List(Of DBTableClasses.FcsWatchLog)
    Public Property DivaUserList() As List(Of DBTableClasses.FcsWatchLog)
        Get
            Return mDivaUserList
        End Get
        Set(ByVal value As List(Of DBTableClasses.FcsWatchLog))
            mDivaUserList = value
        End Set
    End Property


    Private mSQLInsertPath = Nothing
    Public ReadOnly Property SQLInsertPath() As String
        Get
            If mSQLInsertPath Is Nothing Then
                mSQLInsertPath = "INSERT INTO [FCSRunsSamples].[dbo].[FcsWatchLog](FcsUser, RunName, CreationDate, FcsRunPath)"
                mSQLInsertPath += " VALUES(@FcsUser, @RunName, @CreationDate, @FcsRunPath)"
            End If
            Return mSQLInsertPath
        End Get
    End Property

    Public Function InsertUserPath(info As DBTableClasses.FcsWatchLog)

        InsertUserPath = False

        Try
            Dim SqlCom = New SqlCommand(SQLInsertPath, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = info.FcsUser
            SqlCom.Parameters.Add("@RunName", SqlDbType.NVarChar).Value = info.RunName
            SqlCom.Parameters.Add("@CreationDate", SqlDbType.DateTime).Value = info.CreationDate
            SqlCom.Parameters.Add("@FcsRunPath", SqlDbType.NVarChar).Value = info.FcsRunPath

            SqlCom.ExecuteNonQuery()
            InsertUserPath = True

        Catch ex As Exception

        End Try


    End Function

    Public Function InsertOneIntoDatabase(item As DBTableClasses.FcsWatchLog) As Boolean

        InsertOneIntoDatabase = False
        If ReadPathCountFromDatabase() = 0 Then
            If InsertUserPath(item) Then
                RaiseEvent InsertPathEvent(String.Format("Insert: {0}", item.FcsRunPath))
            Else
                RaiseEvent InsertPathEvent(String.Format("Failed: {0}", item.FcsRunPath))
            End If
        Else
            RaiseEvent InsertPathEvent(String.Format("Exists: {0}", item.FcsRunPath))
        End If

    End Function

    Public Event InsertPathEvent(info As String)
    Public Event InsertDoneEvent(flg As Boolean)
    Public Sub ProcessList()

        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

        For Each item In DivaUserList
            If ReadPathCountFromDatabase() = 0 Then
                If InsertUserPath(item) Then
                    RaiseEvent InsertPathEvent(item.FcsRunPath)
                Else
                    RaiseEvent InsertPathEvent(String.Format("Failed: {0}", item.FcsRunPath))
                End If
            End If
        Next

        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

        RaiseEvent InsertDoneEvent(True)

    End Sub

    Public Sub FinalDBDisconnect()

        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Sub

    Public Sub InitialDBConnect()

        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

    End Sub

    Public Sub New()

        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

    End Sub

    Public Sub New(user As String)

        mUsername = user

    End Sub

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Public Sub New(lst As List(Of DBTableClasses.FcsWatchLog))

        mDivaUserList = lst

    End Sub

    Protected Overrides Sub Finalize()

        Try
            '            DBConnection.MyDatabaseConnection.Close()
            '            DBConnection.MyDatabaseConnection.Dispose()

        Catch ex As Exception

        End Try

        MyBase.Finalize()
    End Sub

End Class
