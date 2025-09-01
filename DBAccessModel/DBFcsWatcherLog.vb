Imports System.Data.SqlClient
Public Class DBFcsWatcherLog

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

    Private mQueryCountFullFcsRunsTable = Nothing
    Public ReadOnly Property QueryCountFullFcsRunsTable() As String
        Get
            If mQueryCountFullFcsRunsTable Is Nothing Then
                mQueryCountFullFcsRunsTable = "Select COUNT(*) FROM [FCSRunsSamples].[dbo].[FcsWatcherLog] "
                mQueryCountFullFcsRunsTable += String.Format("  WHERE  [FcsFullPath] LIKE '%{0}%' ", Username)

            End If
            Return mQueryCountFullFcsRunsTable
        End Get
    End Property

    Private mQueryDeleteFcsWatcherLog = Nothing
    Public ReadOnly Property QueryDeleteFcsWatcherLog() As String
        Get
            If mQueryDeleteFcsWatcherLog Is Nothing Then
                mQueryDeleteFcsWatcherLog = "DELETE FROM [FCSRunsSamples].[dbo].[FcsWatcherLog] "
                mQueryDeleteFcsWatcherLog += String.Format("  WHERE  [FcsFullPath] LIKE '%{0}%' ", Username)
            End If
            Return mQueryDeleteFcsWatcherLog
        End Get
    End Property

    Private mQueryAllFullFcsRunsTable = Nothing
    Public ReadOnly Property QueryAllFullFcsRunsTable() As String
        Get
            If mQueryAllFullFcsRunsTable Is Nothing Then
                mQueryAllFullFcsRunsTable = "Select [FcsFullPath] FROM [FCSRunsSamples].[dbo].[FcsWatcherLog] "
                mQueryAllFullFcsRunsTable += String.Format("  WHERE  [FcsFullPath] LIKE '%{0}%' ", Username)
                mQueryAllFullFcsRunsTable += " ORDER BY  [CreationTime] DESC "
            End If
            Return mQueryAllFullFcsRunsTable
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

        Dim SqlCom = New SqlCommand(QueryCountFullFcsRunsTable, DBConnection.MyDatabaseConnection)
        '        SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = Username

        Try

            mReadPathCountFromDatabase = SqlCom.ExecuteScalar()

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\NewWatcherLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try
        DBReadPathCountFromDatabase = mReadPathCountFromDatabase

    End Function

    Public Function RemoveOriginalPath(path As String) As Boolean

        RemoveOriginalPath = False
        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

        Try
            Dim SqlCom = New SqlCommand(QueryDeleteFcsWatcherLog, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader

            '           SqlCom.Parameters.Add("@FcsRunPath", SqlDbType.NVarChar).Value = path

            SqlCom.ExecuteNonQuery()
            RemoveOriginalPath = True

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\NewWatcherLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()


    End Function


    Public Function InsertRenamePath(path As String) As Boolean

        InsertRenamePath = False
        FullFcsUserRuns = New DBTableClasses.FullFcsRunsTable(path)

        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

        Try
            Dim SqlCom = New SqlCommand(SQLInsertPath, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = FullFcsUserRuns.FcsUser
            SqlCom.Parameters.Add("@RunName", SqlDbType.NVarChar).Value = FullFcsUserRuns.Rxxxxx
            SqlCom.Parameters.Add("@CreationDate", SqlDbType.DateTime).Value = FullFcsUserRuns.CreationDate
            SqlCom.Parameters.Add("@FcsRunPath", SqlDbType.NVarChar).Value = FullFcsUserRuns.FcsRunPath

            SqlCom.ExecuteNonQuery()
            InsertRenamePath = True

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\NewWatcherLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()


    End Function


    Private mDBFcsWatcherLog = Nothing
    Public ReadOnly Property DBFcsWatcherLog() As DBAccessModel.DBFcsWatcherLog
        Get
            If mFullFcsUserRunsList Is Nothing Then ReadRunDatabase()
            Return mDBFcsWatcherLog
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

        mFullFcsUserRunsList = New List(Of DBTableClasses.FullFcsRunsTable)
        mDBFcsWatcherLog = New DBAccessModel.DBFcsWatcherLog(Username)

        If Not DBReadPathCountFromDatabase() = 0 Then

            Dim SqlCom = New SqlCommand(QueryAllFullFcsRunsTable, DBConnection.MyDatabaseConnection)
            '            SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = Username

            Try
                Using dr As IDataReader = SqlCom.ExecuteReader()

                    While dr.Read
                        Dim TestFolder = dr.GetString(0)
                        If System.IO.Directory.Exists(TestFolder) Then
                            FullFcsUserRuns = New DBTableClasses.FullFcsRunsTable(TestFolder)
                            FullFcsUserRunsList.Add(FullFcsUserRuns)
                        End If
                    End While
                    dr.Close()
                    ReadRunDatabase = True

                End Using
            Catch ex As Exception
                IO.File.AppendAllText("C:\Users\Public\Documents\NewWatcherLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))
            End Try

        End If
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Function

    Private mDivaUserList As List(Of DBTableClasses.FullFcsRunsTable)
    Public Property DivaUserList() As List(Of DBTableClasses.FullFcsRunsTable)
        Get
            Return mDivaUserList
        End Get
        Set(ByVal value As List(Of DBTableClasses.FullFcsRunsTable))
            mDivaUserList = value
        End Set
    End Property


    Private mSQLInsertPath = Nothing
    Public ReadOnly Property SQLInsertPath() As String
        Get
            If mSQLInsertPath Is Nothing Then
                mSQLInsertPath = "INSERT INTO [FCSRunsSamples].[dbo].[FcsWatcherLog](FcsUser, RunName, CreationDate, FcsRunPath)"
                mSQLInsertPath += " VALUES(@FcsUser, @RunName, @CreationDate, @FcsRunPath)"
            End If
            Return mSQLInsertPath
        End Get
    End Property

    Public Function InsertUserPath(path As String)

        InsertUserPath = False
        FullFcsUserRuns = New DBTableClasses.FullFcsRunsTable(path)
        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

        Try
            Dim SqlCom = New SqlCommand(SQLInsertPath, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = FullFcsUserRuns.FcsUser
            SqlCom.Parameters.Add("@RunName", SqlDbType.NVarChar).Value = FullFcsUserRuns.Rxxxxx
            SqlCom.Parameters.Add("@CreationDate", SqlDbType.DateTime).Value = FullFcsUserRuns.CreationDate
            SqlCom.Parameters.Add("@FcsRunPath", SqlDbType.NVarChar).Value = FullFcsUserRuns.FcsRunPath

            SqlCom.ExecuteNonQuery()
            InsertUserPath = True

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\NewWatcherLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()



    End Function

    Public Function InsertOneIntoDatabase(item As DBTableClasses.FullFcsRunsTable) As Boolean

        InsertOneIntoDatabase = False
        If ReadPathCountFromDatabase() = 0 Then
            If InsertUserPath(item.FcsRunPath) Then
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
                If InsertUserPath(item.FcsRunPath) Then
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

    Public Sub New(lst As List(Of DBTableClasses.FullFcsRunsTable))

        mDivaUserList = lst

    End Sub

    Protected Overrides Sub Finalize()

        Try
            '            DBConnection.MyDatabaseConnection.Close()
            '            DBConnection.MyDatabaseConnection.Dispose()

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\NewWatcherLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try

        MyBase.Finalize()
    End Sub

End Class
