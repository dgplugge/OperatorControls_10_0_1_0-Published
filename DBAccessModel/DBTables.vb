Imports System.Data.SqlClient
Imports IsilonDatabaseModel

Public Class DBTables

    Private mPathsExist = Nothing
    Public ReadOnly Property PathsExist() As Boolean
        Get
            If mPathsExist Is Nothing Then mPathsExist = ReadRunDatabase()
            Return mPathsExist
        End Get
    End Property

    Private mDBTableList = Nothing
    Public ReadOnly Property DBTableList() As List(Of String)
        Get
            If mDBTableList Is Nothing Then mPathsExist = ReadRunDatabase()
            Return mDBTableList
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
                mQueryUserRunsCount = "Select COUNT(*) FROM information_schema.tables "
            End If
            Return mQueryUserRunsCount
        End Get
    End Property

    Private mCurrentRowCount As Integer = 0
    Public ReadOnly Property CurrentRowCount() As Integer
        Get
            Return mCurrentRowCount
        End Get
    End Property

    Private mQueryCurrentCount = Nothing
    Public ReadOnly Property QueryCurrentCount() As String
        Get
            mQueryCurrentCount = String.Format("SELECT Count(*) FROM [FCSRunsSamples].[dbo].[{0}]", CurrentTable)
            Return mQueryCurrentCount
        End Get
    End Property

    Private mCurrentTable As String
    Public Property CurrentTable() As String
        Get
            Return mCurrentTable
        End Get
        Set(ByVal value As String)
            mCurrentTable = value
        End Set
    End Property


    Private mQueryAllPaths = Nothing
    Public ReadOnly Property QueryAllPaths() As String
        Get
            If mQueryAllPaths Is Nothing Then
                mQueryAllPaths = "Select  [TABLE_NAME] FROM information_schema.tables "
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



    Private Function ReadCurrentCountFromDatabase() As Integer

        ReadCurrentCountFromDatabase = 0

        Dim SqlCom = New SqlCommand(QueryCurrentCount, DBConnection.MyDatabaseConnection)

        Try

            ReadCurrentCountFromDatabase = SqlCom.ExecuteScalar()

        Catch ex As Exception

        End Try

    End Function

    Private Function ReadTableCountFromDatabase() As Integer

        ReadTableCountFromDatabase = 0

        Dim SqlCom = New SqlCommand(QueryPathCount, DBConnection.MyDatabaseConnection)

        Try

            ReadTableCountFromDatabase = SqlCom.ExecuteScalar()

        Catch ex As Exception

        End Try

    End Function

    Private Sub GatherTableInfo()

        mTableInfoList = New List(Of TableInfo)
        Dim tmp = DBTableList
        Try
            DBConnection = New IsilonDBConnection()
            DBConnection.MyDatabaseConnection.Open()

            For Each item In tmp
                CurrentTable = item
                mTableInfoList.Add(New TableInfo(CurrentTable, ReadCurrentCountFromDatabase()))
            Next

        Catch ex As Exception

        End Try
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Sub


    Public Class TableInfo

        Private mTableName As String
        Public ReadOnly Property TableName() As String
            Get
                Return mTableName
            End Get
        End Property

        Private mTableSize As Integer
        Public ReadOnly Property TableSize() As Integer
            Get
                Return mTableSize
            End Get
        End Property

        Public Sub New(name As String, sz As Integer)

            mTableName = name
            mTableSize = sz

        End Sub

    End Class

    Private mTableInfoList = Nothing
    Public ReadOnly Property TableInfoList() As List(Of TableInfo)
        Get
            If mTableInfoList Is Nothing Then GatherTableInfo()
            Return mTableInfoList
        End Get
    End Property

    Private Function ReadRunDatabase() As Boolean

        ReadRunDatabase = False
        DBConnection = New IsilonDBConnection()
        DBConnection.MyDatabaseConnection.Open()
        If Not ReadPathCountFromDatabase() = 0 Then

            mDBTableList = New List(Of String)

            Dim SqlCom = New SqlCommand(QueryAllPaths, DBConnection.MyDatabaseConnection)

            Try
                Using dr As IDataReader = SqlCom.ExecuteReader()

                    While dr.Read
                        CurrentTable = dr.GetString(0)
                        mDBTableList.add(CurrentTable)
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

    Public Sub New()

    End Sub


End Class
