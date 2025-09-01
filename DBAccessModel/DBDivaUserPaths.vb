Imports System.Data.SqlClient
Imports IsilonDatabaseModel

Public Class DBDivaUserPaths

    Private mCurrentYear As String
    Public ReadOnly Property CurrentYear() As String
        Get
            Return mCurrentYear
        End Get
    End Property

    Public Sub New(year As String)

        mCurrentYear = year

    End Sub

    Private mPathsExist = Nothing
    Public ReadOnly Property PathsExist() As Boolean
        Get
            If mPathsExist Is Nothing Then mPathsExist = ReadRunDatabase()
            Return mPathsExist
        End Get
    End Property

    Private mPathList = Nothing
    Public ReadOnly Property PathList() As List(Of DBTableClasses.DivaUserPaths)
        Get
            If mPathList Is Nothing Then mPathsExist = ReadRunDatabase()
            Return mPathList
        End Get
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


    Private Function ReadPathCountFromDatabase() As Integer

        ReadPathCountFromDatabase = 0

        Dim SqlCom = New SqlCommand(QueryPathCount, DBConnection.MyDatabaseConnection)

        Try

            ReadPathCountFromDatabase = SqlCom.ExecuteScalar()

        Catch ex As Exception

        End Try

    End Function

    Private mQueryAllPaths = Nothing
    Public ReadOnly Property QueryAllPaths() As String
        Get
            If mQueryAllPaths Is Nothing Then
                mQueryAllPaths = "Select * FROM [FCSRunsSamples].[dbo].[DivaUserPaths] "
                mQueryAllPaths += String.Format("   WHERE [ExperPath] LIKE '%\{0}\%'", CurrentYear)
            End If
            Return mQueryAllPaths
        End Get
    End Property

    Private Function ReadRunDatabase() As Boolean

        ReadRunDatabase = False
        mPathList = New List(Of DBTableClasses.DivaUserPaths)

        DBConnection = New IsilonDBConnection()
        DBConnection.MyDatabaseConnection.Open()
        If Not ReadPathCountFromDatabase() = 0 Then

            Dim SqlCom = New SqlCommand(QueryAllPaths, DBConnection.MyDatabaseConnection)

            Try
                Using dr As IDataReader = SqlCom.ExecuteReader()

                    While dr.Read
                        Try
                            Dim info = dr.GetValue(0)
                            Dim info1 = dr.GetValue(1)
                            Dim info2 = dr.GetValue(2)
                            Dim info3 = dr.GetValue(3)
                            Dim info4 = dr.GetValue(4)
                            mPathList.add(New DBTableClasses.DivaUserPaths(info2, info1, info3, info4))
                        Catch ex As Exception

                        End Try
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

    Private mDBConnection As IsilonDBConnection
    Public Property DBConnection() As IsilonDBConnection
        Get
            Return mDBConnection
        End Get
        Set(ByVal value As IsilonDBConnection)
            mDBConnection = value
        End Set
    End Property



End Class
