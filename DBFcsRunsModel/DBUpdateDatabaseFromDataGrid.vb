Imports System.Data.SqlClient

Public Class DBUpdateDatabaseFromDataGrid

    Private mMyDataTable As DataTable
    Public Property MyDataTable() As DataTable
        Get
            Return mMyDataTable
        End Get
        Set(ByVal value As DataTable)
            mMyDataTable = value
        End Set
    End Property

    Private mSqlDataAdapter As SqlDataAdapter
    Public Property SqlDataAdapter() As SqlDataAdapter
        Get
            Return mSqlDataAdapter
        End Get
        Set(ByVal value As SqlDataAdapter)
            mSqlDataAdapter = value
        End Set
    End Property

    '    Public Function UpdateDatabase() As Boolean
    '
    '        Dim changes As DataTable
    '        UpdateDatabase = False
    '        Try
    '            cmdBuilder = New SqlCommandBuilder(SqlDataAdapter)
    '            changes = MyDataTable.GetChanges()
    '            If changes IsNot Nothing Then
    '                SqlDataAdapter.Update(changes)
    '            End If
    '            UpdateDatabase = True
    '        Catch ex As Exception
    '            UpdateDatabase = False
    '        End Try
    '
    '    End Function


End Class
