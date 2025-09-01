Imports System.Data.SqlClient
Public Class DBFullDivaTable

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
    Public ReadOnly Property QueryCountFullDivaTable() As String
        Get
            If mQueryCountFullDivaTable Is Nothing Then
                mQueryCountFullDivaTable = "Select COUNT(*) FROM [FCSRunsSamples].[dbo].[FullDivaTable] "
                mQueryCountFullDivaTable += " WHERE  [FcsUser] = @FcsUser "

            End If
            Return mQueryCountFullDivaTable
        End Get
    End Property

    Private mQueryDeleteFullDivaTable = Nothing
    Public ReadOnly Property QueryDeleteFullDivaTable() As String
        Get
            If mQueryDeleteFullDivaTable Is Nothing Then
                mQueryDeleteFullDivaTable = "DELETE FROM [FCSRunsSamples].[dbo].[FullDivaTable] "
                mQueryDeleteFullDivaTable += " WHERE  [DivaPath] = @DivaPath "
            End If
            Return mQueryDeleteFullDivaTable
        End Get
    End Property

    Private mQueryAllFullDivaTable = Nothing
    Public ReadOnly Property QueryUserFullDivaTable() As String
        Get
            If mQueryAllFullDivaTable Is Nothing Then
                mQueryAllFullDivaTable = "Select [DivaPath] FROM [FCSRunsSamples].[dbo].[FullDivaTable] "
                mQueryAllFullDivaTable += " WHERE  [FcsUser] = @FcsUser "
                mQueryAllFullDivaTable += " ORDER BY  [RunName] DESC "
            End If
            Return mQueryAllFullDivaTable
        End Get
    End Property

    Private mQueryUserRunsCount = Nothing
    Public ReadOnly Property QueryPathCount() As String
        Get
            If mQueryUserRunsCount Is Nothing Then
                mQueryUserRunsCount = "Select COUNT(*) FROM [FCSRunsSamples].[dbo].[FullDivaTable] "
                mQueryUserRunsCount += " WHERE  [DivaPath] = @DivaPath "

            End If
            Return mQueryUserRunsCount
        End Get
    End Property

    Public Function CheckPathExists(path As String) As Integer

        CheckPathExists = 0

        Dim SqlCom = New SqlCommand(QueryPathCount, DBConnection.MyDatabaseConnection)
        SqlCom.Parameters.Add("@DivaPath", SqlDbType.NVarChar).Value = path

        Try

            CheckPathExists = SqlCom.ExecuteScalar()

        Catch ex As Exception

        End Try

    End Function


    Private mReadPathCountFromDatabase = Nothing
    Public ReadOnly Property ReadPathCountFromDatabase() As Integer
        Get
            If mReadPathCountFromDatabase Is Nothing Then ReadRunDatabase()
            Return mReadPathCountFromDatabase
        End Get
    End Property

    Private mDivaLogSpec As String = "C:\Users\Public\Documents\FullDivaLog.txt"
    Public Property DivaLogSpec() As String
        Get
            Return mDivaLogSpec
        End Get
        Set(ByVal value As String)
            mDivaLogSpec = value
        End Set
    End Property

    Public Function DBReadPathCountFromDatabase() As Integer

        mReadPathCountFromDatabase = 0

        Dim SqlCom = New SqlCommand(QueryCountFullDivaTable, DBConnection.MyDatabaseConnection)
        SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = Username

        Try

            mReadPathCountFromDatabase = SqlCom.ExecuteScalar()

        Catch ex As Exception
            IO.File.AppendAllText(DivaLogSpec, String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try
        DBReadPathCountFromDatabase = mReadPathCountFromDatabase

    End Function

    Public Function RemoveOriginalPath(path As String) As Boolean

        RemoveOriginalPath = False
        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

        Try
            Dim SqlCom = New SqlCommand(QueryDeleteFullDivaTable, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@DivaPath", SqlDbType.NVarChar).Value = path

            SqlCom.ExecuteNonQuery()
            RemoveOriginalPath = True

        Catch ex As Exception
            IO.File.AppendAllText(DivaLogSpec, String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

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
            Dim SqlCom = New SqlCommand(SQLInsertPathFullDivaTable, DBConnection.MyDatabaseConnection)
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
            IO.File.AppendAllText(DivaLogSpec, String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()


    End Function


    Private mDBFullDivaTable = Nothing
    Public ReadOnly Property DBFullDivaTable() As DBDivaModel.DBFullDivaTable
        Get
            If mFullDivaTableList Is Nothing Then ReadRunDatabase()
            Return mDBFullDivaTable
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

    Private mDBFullDivaTableList As List(Of DBTableClasses.FullDivaTable)
    Public Property DBFulldivaTableList() As List(Of DBTableClasses.FullDivaTable)
        Get
            Return mDBFullDivaTableList
        End Get
        Set(ByVal value As List(Of DBTableClasses.FullDivaTable))
            mDBFullDivaTableList = value
        End Set
    End Property

    Public Event DivaFoundEvent(path As String)
    Public Event DivaScanDoneEvent(cnt As Integer)

    Public Sub DBFullDivaTableRecord()

        DBFullDivaTable.InitialDBConnect()

        For Each CurrentDivaTableItem In DBFulldivaTableList
            Try
                If Not System.IO.Directory.GetFiles(CurrentDivaTableItem.DivaPath).Count = 0 Then
                    RaiseEvent DivaFoundEvent(CurrentDivaTableItem.DivaPath)
                    InsertUserPath(CurrentDivaTableItem)
                End If

            Catch ex As Exception

            End Try
        Next

        DBFullDivaTable.FinalDBDisconnect()
        RaiseEvent DivaScanDoneEvent(DBFulldivaTableList.Count)

    End Sub

    Private Function ReadRunDatabase() As Boolean

        ReadRunDatabase = False
        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

        mFullDivaTableList = New List(Of DBTableClasses.FullDivaTable)
        mDBFullDivaTable = New DBDivaModel.DBFullDivaTable(Username)

        If Not DBReadPathCountFromDatabase() = 0 Then

            Dim SqlCom = New SqlCommand(QueryUserFullDivaTable, DBConnection.MyDatabaseConnection)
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
                IO.File.AppendAllText(DivaLogSpec, String.Format("{0}{1}", Environment.NewLine, ex.ToString()))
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
    Public ReadOnly Property SQLInsertPathFullDivaTable() As String
        Get
            If mSQLInsertPath Is Nothing Then
                mSQLInsertPath = "INSERT INTO [FCSRunsSamples].[dbo].[FullDivaTable]"
                mSQLInsertPath += "(FcsUser, Rxxxxx, Cytometer, DivaYear, RunNumber, DivaYYYYMMDD, RunDate, DivaPath)"
                mSQLInsertPath += " VALUES(@FcsUser, @Rxxxxx, @Cytometer, @DivaYear, @RunNumber, @DivaYYYYMMDD, @RunDate, @DivaPath)"
            End If
            Return mSQLInsertPath
        End Get
    End Property

    Public Function InsertUserPath(FullDivaTable As DBTableClasses.FullDivaTable)

        InsertUserPath = False
        '        FullDivaTable = New DBTableClasses.FullDivaTable(path)
        If Not FullDivaTable.ValidFormat1 Then Exit Function

        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

        Try
            Dim SqlCom = New SqlCommand(SQLInsertPathFullDivaTable, DBConnection.MyDatabaseConnection)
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
            IO.File.AppendAllText(DivaLogSpec, String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Function

    Public Function InsertOneIntoDatabase(item As DBTableClasses.FullDivaTable) As Boolean

        InsertOneIntoDatabase = False
        If ReadPathCountFromDatabase() = 0 Then
            If InsertUserPath(item) Then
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
                If InsertUserPath(item) Then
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
            IO.File.AppendAllText(DivaLogSpec, String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try

        MyBase.Finalize()
    End Sub

End Class
