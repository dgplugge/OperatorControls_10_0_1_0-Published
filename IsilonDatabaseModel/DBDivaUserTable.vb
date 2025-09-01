Imports System.Data.SqlClient
Imports IsilonDatabaseModel

Public Class DBDivaUserTable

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
                mQueryUserRunsCount = "Select COUNT(*) FROM [FCSRunsSamples].[dbo].[DivaUserPaths] "
                mQueryUserRunsCount += " WHERE  [ExperPath] = @ExperPath "

            End If
            Return mQueryUserRunsCount
        End Get
    End Property


    Private mQueryAllPaths = Nothing
    Public ReadOnly Property QueryAllPaths() As String
        Get
            If mQueryAllPaths Is Nothing Then
                mQueryAllPaths = "Select  [ExperPath] FROM [FCSRunsSamples].[dbo].[DivaUserPaths] "
            End If
            Return mQueryAllPaths
        End Get
    End Property

    Private Function ReadPathCountFromDatabase(path As String) As Integer

        ReadPathCountFromDatabase = 0

        Dim SqlCom = New SqlCommand(QueryPathCount, DBConnection.MyDatabaseConnection)
        SqlCom.Parameters.Add("@ExperPath", SqlDbType.NVarChar).Value = path

        Try

            ReadPathCountFromDatabase = SqlCom.ExecuteScalar()

        Catch ex As Exception

        End Try

    End Function

    Private Function ReadPathCountFromDatabaseX() As Integer

    End Function
    Private Function ReadRunDatabase() As Boolean

        ReadRunDatabase = False
        DBConnection = New IsilonDBConnection()
        DBConnection.MyDatabaseConnection.Open()
        If ReadPathCountFromDatabaseX() = 0 Then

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

        End If
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Function

    Private mDivaUserList As List(Of IsilonModel.DivaUserInfo)
    Public Property DivaUserList() As List(Of IsilonModel.DivaUserInfo)
        Get
            Return mDivaUserList
        End Get
        Set(ByVal value As List(Of IsilonModel.DivaUserInfo))
            mDivaUserList = value
        End Set
    End Property


    Private mSQLInsertPath = Nothing
    Public ReadOnly Property SQLInsertPath() As String
        Get
            If mSQLInsertPath Is Nothing Then
                mSQLInsertPath = "INSERT INTO [FCSRunsSamples].[dbo].[DivaUserPaths](FcsUser, ExperPath, UserAssignedFlag, ValidDivaFlag)"
                mSQLInsertPath += " VALUES(@FcsUser, @ExperPath, @UserAssignedFlag, @ValidDivaFlag)"
            End If
            Return mSQLInsertPath
        End Get
    End Property

    Public Function InsertUserPath(info As IsilonModel.DivaUserInfo)

        InsertUserPath = False

        Try
            Dim SqlCom = New SqlCommand(SQLInsertPath, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = info.NciUserName
            SqlCom.Parameters.Add("@ExperPath", SqlDbType.NVarChar).Value = info.DivaPath
            SqlCom.Parameters.Add("@UserAssignedFlag", SqlDbType.NVarChar).Value = info.UserAssignedFlag
            SqlCom.Parameters.Add("@ValidDivaFlag", SqlDbType.NVarChar).Value = info.ValidDivaFlag

            SqlCom.ExecuteNonQuery()
            InsertUserPath = True

        Catch ex As Exception

        End Try


    End Function

    Public Function InsertOneIntoDatabase(item As IsilonModel.DivaUserInfo) As Boolean

        InsertOneIntoDatabase = False
        If ReadPathCountFromDatabase(item.DivaPath) = 0 Then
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

        DBConnection = New IsilonDBConnection()
        DBConnection.MyDatabaseConnection.Open()

        For Each item In DivaUserList
            If ReadPathCountFromDatabase(item.DivaPath) = 0 Then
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




    Public Sub New()

        DBConnection = New IsilonDBConnection()
        DBConnection.MyDatabaseConnection.Open()

    End Sub

    Public Sub New(lst As List(Of IsilonModel.DivaUserInfo))

        mDivaUserList = lst

    End Sub

    Protected Overrides Sub Finalize()

        Try
            DBConnection.MyDatabaseConnection.Close()
            DBConnection.MyDatabaseConnection.Dispose()

        Catch ex As Exception

        End Try

        MyBase.Finalize()
    End Sub
End Class
