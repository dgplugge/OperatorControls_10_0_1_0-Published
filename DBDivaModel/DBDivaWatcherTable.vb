Imports System.Data.SqlClient
Public Class DBDivaWatcherTable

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

    Private mQueryCountFullDivaTable = Nothing
    Public ReadOnly Property QueryCountDivaWatcherTable() As String
        Get
            If mQueryCountFullDivaTable Is Nothing Then
                mQueryCountFullDivaTable = "Select COUNT(*) FROM [FCSRunsSamples].[dbo].[DivaWatcherTable] "
                mQueryCountFullDivaTable += " WHERE  [FcsUser] = @FcsUser "

            End If
            Return mQueryCountFullDivaTable
        End Get
    End Property

    Private mQueryDeleteDivaWatcherTable = Nothing
    Public ReadOnly Property QueryDeleteDivaWatcherTable() As String
        Get
            If mQueryDeleteDivaWatcherTable Is Nothing Then
                mQueryDeleteDivaWatcherTable = "DELETE FROM [FCSRunsSamples].[dbo].[DivaWatcherTable] "
                mQueryDeleteDivaWatcherTable += " WHERE  [DivaPath] = @DivaPath "
            End If
            Return mQueryDeleteDivaWatcherTable
        End Get
    End Property

    Private mQueryAllFullDivaTable = Nothing
    Public ReadOnly Property QueryUserDivaWatcherTable() As String
        Get
            If mQueryAllFullDivaTable Is Nothing Then
                mQueryAllFullDivaTable = "Select [DivaPath] FROM [FCSRunsSamples].[dbo].[DivaWatcherTable] "
                mQueryAllFullDivaTable += " WHERE  [FcsUser] = @FcsUser "
                mQueryAllFullDivaTable += " ORDER BY  [RunName] DESC "
            End If
            Return mQueryAllFullDivaTable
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

        Dim SqlCom = New SqlCommand(QueryCountDivaWatcherTable, DBConnection.MyDatabaseConnection)
        SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = Username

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
            Dim SqlCom = New SqlCommand(QueryDeleteDivaWatcherTable, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@DivaPath", SqlDbType.NVarChar).Value = path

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
        FullDivaTable = New DBTableClasses.FullDivaTable(path)

        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

        Try
            Dim SqlCom = New SqlCommand(SQLInsertPathDivaWatcherTable, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = FullDivaTable.FcsUser
            SqlCom.Parameters.Add("@Rxxxxx", SqlDbType.NVarChar).Value = FullDivaTable.Rxxxxx
            SqlCom.Parameters.Add("@Cytometer", SqlDbType.NVarChar).Value = FullDivaTable.Cytometer
            SqlCom.Parameters.Add("@DivaYear", SqlDbType.NVarChar).Value = FullDivaTable.DivaYear
            SqlCom.Parameters.Add("@RunNumber", SqlDbType.NVarChar).Value = FullDivaTable.RunNumber
            SqlCom.Parameters.Add("@DivaYYYYMMDD", SqlDbType.NVarChar).Value = FullDivaTable.DivaYYYYMMDD
            SqlCom.Parameters.Add("@RunDate", SqlDbType.DateTime).Value = FullDivaTable.RunDate
            SqlCom.Parameters.Add("@DivaPath", SqlDbType.NVarChar).Value = FullDivaTable.DivaPath

            SqlCom.ExecuteNonQuery()
            InsertRenamePath = True

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\DivaWatcherLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()


    End Function


    Private mDBDivaWatcherTable = Nothing
    Public ReadOnly Property DBDivaWatcherTable() As DBDivaModel.DBDivaWatcherTable
        Get
            If mFullDivaTableList Is Nothing Then ReadRunDatabase()
            Return mDBDivaWatcherTable
        End Get
    End Property

    Private mFullDivaTableList = Nothing
    Public ReadOnly Property FullDivaTableList() As List(Of DBTableClasses.FullDivaTable)
        Get
            If mFullDivaTableList Is Nothing Then ReadRunDatabase()
            Return mFullDivaTableList
        End Get
    End Property

    Private mFullDivaTable As DBTableClasses.FullDivaTable
    Public Property FullDivaTable() As DBTableClasses.FullDivaTable
        Get
            Return mFullDivaTable
        End Get
        Set(value As DBTableClasses.FullDivaTable)
            mFullDivaTable = value
        End Set
    End Property

    Private Function ReadRunDatabase() As Boolean

        ReadRunDatabase = False
        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

        mFullDivaTableList = New List(Of DBTableClasses.FullDivaTable)
        mDBDivaWatcherTable = New DBDivaModel.DBDivaWatcherTable(Username)

        If Not DBReadPathCountFromDatabase() = 0 Then

            Dim SqlCom = New SqlCommand(QueryUserDivaWatcherTable, DBConnection.MyDatabaseConnection)
            SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = Username

            Try
                Using dr As IDataReader = SqlCom.ExecuteReader()

                    While dr.Read
                        Dim NewFolder = dr.GetString(0)
                        If System.IO.Directory.Exists(NewFolder) Then
                            FullDivaTable = New DBTableClasses.FullDivaTable(NewFolder)
                            FullDivaTableList.Add(FullDivaTable)
                        End If
                    End While
                    dr.Close()
                    ReadRunDatabase = True

                End Using
            Catch ex As Exception
                IO.File.AppendAllText("C:\Users\Public\Documents\DivaWatcherLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))
            End Try

        End If
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Function

    Private mDivaUserList As List(Of DBTableClasses.FullDivaTable)
    Public Property DivaUserList() As List(Of DBTableClasses.FullDivaTable)
        Get
            Return mDivaUserList
        End Get
        Set(ByVal value As List(Of DBTableClasses.FullDivaTable))
            mDivaUserList = value
        End Set
    End Property


    Private mSQLInsertPath = Nothing
    Public ReadOnly Property SQLInsertPathDivaWatcherTable() As String
        Get
            If mSQLInsertPath Is Nothing Then
                mSQLInsertPath = "INSERT INTO [FCSRunsSamples].[dbo].[DivaWatcherTable]"
                mSQLInsertPath += "(FcsUser, Rxxxxx, Cytometer, DivaYear, RunNumber, DivaYYYYMMDD, RunDate, DivaPath)"
                mSQLInsertPath += " VALUES(@FcsUser, @Rxxxxx, @Cytometer, @DivaYear, @RunNumber, @DivaYYYYMMDD, @RunDate, @DivaPath)"
            End If
            Return mSQLInsertPath
        End Get
    End Property

    Public Function InsertUserPath(path As String)

        InsertUserPath = False
        FullDivaTable = New DBTableClasses.FullDivaTable(path)
        If Not FullDivaTable.ValidFormat1 Then Exit Function

        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

        Try
            Dim SqlCom = New SqlCommand(SQLInsertPathDivaWatcherTable, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = FullDivaTable.FcsUser
            SqlCom.Parameters.Add("@Rxxxxx", SqlDbType.NVarChar).Value = FullDivaTable.Rxxxxx
            SqlCom.Parameters.Add("@Cytometer", SqlDbType.NVarChar).Value = FullDivaTable.Cytometer
            SqlCom.Parameters.Add("@DivaYear", SqlDbType.NVarChar).Value = FullDivaTable.DivaYear
            SqlCom.Parameters.Add("@RunNumber", SqlDbType.Int).Value = FullDivaTable.RunNumber
            SqlCom.Parameters.Add("@DivaYYYYMMDD", SqlDbType.NVarChar).Value = FullDivaTable.DivaYYYYMMDD
            SqlCom.Parameters.Add("@RunDate", SqlDbType.DateTime).Value = FullDivaTable.RunDate
            SqlCom.Parameters.Add("@DivaPath", SqlDbType.NVarChar).Value = FullDivaTable.DivaPath

            SqlCom.ExecuteNonQuery()
            InsertUserPath = True

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\DivaWatcherLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Function

    Public Function InsertOneIntoDatabase(item As DBTableClasses.FullDivaTable) As Boolean

        InsertOneIntoDatabase = False
        If ReadPathCountFromDatabase() = 0 Then
            If InsertUserPath(item.DivaPath) Then
                RaiseEvent InsertPathEvent(String.Format("Insert: {0}", item.DivaPath))
            Else
                RaiseEvent InsertPathEvent(String.Format("Failed: {0}", item.DivaPath))
            End If
        Else
            RaiseEvent InsertPathEvent(String.Format("Exists: {0}", item.DivaPath))
        End If

    End Function

    Public Event InsertPathEvent(info As String)
    Public Event InsertDoneEvent(flg As Boolean)
    Public Sub ProcessList()

        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

        For Each item In DivaUserList
            If ReadPathCountFromDatabase() = 0 Then
                If InsertUserPath(item.DivaPath) Then
                    RaiseEvent InsertPathEvent(item.DivaPath)
                Else
                    RaiseEvent InsertPathEvent(String.Format("Failed: {0}", item.DivaPath))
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

    Public Sub New(lst As List(Of DBTableClasses.FullDivaTable))

        mDivaUserList = lst

    End Sub

    Protected Overrides Sub Finalize()

        Try

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\DivaWatcherLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try

        MyBase.Finalize()
    End Sub

End Class
