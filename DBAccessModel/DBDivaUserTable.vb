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
        If ReadPathCountFromDatabase() = 0 Then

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

    Public Sub ProcessList()


    End Sub

    Public Sub New(lst As List(Of String))

        mPathList = lst
        mPathsExist = True

    End Sub


End Class
