Imports System.Data.SqlClient

Public Class DBAllTables

    Public Sub New()

    End Sub

    Private mMyDataTable As DataTable
    Public Property MyDataTable() As DataTable
        Get
            Return mMyDataTable
        End Get
        Set(ByVal value As DataTable)
            mMyDataTable = value
        End Set
    End Property

    Private mModifiedTable As DataTable
    Public Property ModifiedTable() As DataTable
        Get
            Return mModifiedTable
        End Get
        Set(ByVal value As DataTable)
            mModifiedTable = value
        End Set
    End Property

    Private mTableName As String
    Public Property TableName() As String
        Get
            Return mTableName
        End Get
        Set(ByVal value As String)
            mTableName = value
        End Set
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

    ' xyzzy entire data table or first 10 or last 10
    Private mQueryCurrentTableFull = Nothing
    Public ReadOnly Property QueryCurrentTableFull() As String
        Get
            Return String.Format("SELECT * FROM [FCSRunsSamples].[dbo].[{0}]", TableName)
        End Get
    End Property

    Private mQueryCurrentTableLast10 = Nothing
    Public ReadOnly Property QueryCurrentTableLast10() As String
        Get
            Return String.Format("SELECT TOP (10) * FROM [FCSRunsSamples].[dbo].[{0}]", TableName)
        End Get
    End Property


    Private mSqlCom As SqlCommand
    Public Property SqlCom() As SqlCommand
        Get
            Return mSqlCom
        End Get
        Set(ByVal value As SqlCommand)
            mSqlCom = value
        End Set
    End Property

    '    Private mFcsRunRootInfoDataSet As TestDataSetDesigner.FcsRunRootInfo.FcsRunRootInfoDataTable
    '    Public Property DataSet() As TestDataSetDesigner.FcsRunRootInfo.FcsRunRootInfoDataTable
    '        Get
    '            Return mFcsRunRootInfoDataSet
    '        End Get
    '        Set(ByVal value As TestDataSetDesigner.FcsRunRootInfo.FcsRunRootInfoDataTable)
    '            mFcsRunRootInfoDataSet = value
    '        End Set
    '    End Property

    Public Sub FillFcsRunRootInfo()

        '        DataSet = New TestDataSetDesigner.FcsRunRootInfo.FcsRunRootInfoDataTable
        '        TableAdapter = New TestDataSetDesigner.FcsRunRootInfoTableAdapters.FcsRunRootInfoTableAdapter
        '        TableAdapter.Fill(MyDataTable)
        '        MyDataTable = DataSet

    End Sub

    Private mCurrentQueryState As TypeLibrary.DatabaseManagementTypes.DatabaseQueryState = TypeLibrary.DatabaseManagementTypes.DatabaseQueryState.Last10
    Public Property CurrentQueryState() As TypeLibrary.DatabaseManagementTypes.DatabaseQueryState
        Get
            Return mCurrentQueryState
        End Get
        Set(ByVal value As TypeLibrary.DatabaseManagementTypes.DatabaseQueryState)
            mCurrentQueryState = value
        End Set
    End Property

    Private mCurrentRowCount As Integer = 0
    Public ReadOnly Property CurrentRowCount() As Integer
        Get
            Return mCurrentRowCount
        End Get
    End Property

    Private mQueryUserRunsCount = Nothing
    Public ReadOnly Property QueryPathCount() As String
        Get
            mQueryUserRunsCount = String.Format("SELECT Count(*) FROM [FCSRunsSamples].[dbo].[{0}]", TableName)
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


    Public Sub RetrieveCurrentTable()

        Try
            DBConnection = New DBConnectionModel.DBConnection
            DBConnection.MyDatabaseConnection.Open()

            mCurrentRowCount = ReadPathCountFromDatabase()

            Select Case CurrentQueryState
                Case TypeLibrary.DatabaseManagementTypes.DatabaseQueryState.EntireDatabase
                    SqlCom = New SqlCommand(QueryCurrentTableFull, DBConnection.MyDatabaseConnection)
                Case TypeLibrary.DatabaseManagementTypes.DatabaseQueryState.First10
                    SqlCom = New SqlCommand(QueryCurrentTableLast10, DBConnection.MyDatabaseConnection)
                Case TypeLibrary.DatabaseManagementTypes.DatabaseQueryState.Last10
                    SqlCom = New SqlCommand(QueryCurrentTableLast10, DBConnection.MyDatabaseConnection)

            End Select
            'Dim dr As SqlDataReader
            SqlDataAdapter = New SqlDataAdapter(SqlCom)

            MyDataTable = New DataTable(TableName)

            SqlDataAdapter.Fill(MyDataTable)

        Catch ex As Exception

        End Try
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Sub

    Public Sub RetrieveCurrentTableX()

        Try
            DBConnection.MyDatabaseConnection.Open()

            Dim SqlCom = New SqlCommand(QueryCurrentTableFull, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader
            Using dr = SqlCom.ExecuteReader(CommandBehavior.CloseConnection)

                MyDataTable = New DataTable(TableName)
                MyDataTable.Load(dr)
                dr.Close()

            End Using

        Catch ex As Exception

        End Try
        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Sub

    Private mSqlDataAdapter As SqlDataAdapter
    Public Property SqlDataAdapter() As SqlDataAdapter
        Get
            Return mSqlDataAdapter
        End Get
        Set(ByVal value As SqlDataAdapter)
            mSqlDataAdapter = value
        End Set
    End Property

    '    Private mTableAdapter As TestDataSetDesigner.FcsRunRootInfoTableAdapters.FcsRunRootInfoTableAdapter
    '    Public Property TableAdapter() As TestDataSetDesigner.FcsRunRootInfoTableAdapters.FcsRunRootInfoTableAdapter
    '        Get
    '            Return mTableAdapter
    '        End Get
    '        Set(ByVal value As TestDataSetDesigner.FcsRunRootInfoTableAdapters.FcsRunRootInfoTableAdapter)
    '            mTableAdapter = value
    '        End Set
    '    End Property

    Public Function UpdateDatabase() As Boolean

        '       If TableName = "FcsRunRootInfo" Then
        '           Try
        '
        '               DataSet = New TestDataSetDesigner.FcsRunRootInfo.FcsRunRootInfoDataTable
        '               TableAdapter = New TestDataSetDesigner.FcsRunRootInfoTableAdapters.FcsRunRootInfoTableAdapter
        '
        '               TableAdapter.Fill(MyDataTable)
        '
        '
        '               '                MyDataTable = TableAdapter.GetData
        '
        '               '                TableAdapter = New TestDataSetDesigner.FcsRunRootInfoTableAdapters.FcsRunRootInfoTableAdapter
        '               '            cmdBuilder = New SqlCommandBuilder(SqlDataAdapter)
        '               '                ModifiedTable = MyDataTable.GetChanges()
        '               '               If ModifiedTable IsNot Nothing Then
        '               TableAdapter.Update(MyDataTable)
        '               '              End If
        '               UpdateDatabase = True
        '           Catch ex As Exception
        '               UpdateDatabase = False
        '           End Try
        '       End If
        '       UpdateDatabase = False

    End Function



End Class
