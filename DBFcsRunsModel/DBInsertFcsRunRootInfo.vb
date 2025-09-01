Imports System.Data.SqlClient
Public Class DBInsertFcsRunRootInfo

    Private mSQLInsertPath = Nothing
    Public ReadOnly Property SQLInsertPath() As String
        Get
            If mSQLInsertPath Is Nothing Then
                mSQLInsertPath = "INSERT INTO [FCSRunsSamples].[dbo].[FcsRunRootInfo](FcsRunRootPath, SearchFlag, UploadFlag, FormatString)"
                mSQLInsertPath += " VALUES(@FcsRunRootPath, @SearchFlag, @UploadFlag, @FormatString)"
            End If
            Return mSQLInsertPath
        End Get
    End Property

    Private mDBConnection = Nothing
    Public ReadOnly Property DBConnection() As DBConnectionModel.DBConnection
        Get
            If mDBConnection Is Nothing Then mDBConnection = New DBConnectionModel.DBConnection
            Return mDBConnection
        End Get
    End Property

    Public Function InsertUserPath(info As DBTableClasses.FcsRunRootInfo) As Boolean

        InsertUserPath = False

        DBConnection.MyDatabaseConnection.Open()

        Try
            Dim SqlCom = New SqlCommand(SQLInsertPath, DBConnection.MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@FcsRunRootPath", SqlDbType.NVarChar).Value = info.FcsRunRootPath
            SqlCom.Parameters.Add("@SearchFlag", SqlDbType.Bit).Value = info.SearchFlag
            SqlCom.Parameters.Add("@UploadFlag", SqlDbType.Bit).Value = info.UploadFlag
            SqlCom.Parameters.Add("@FormatString", SqlDbType.NVarChar).Value = info.FormatString

            SqlCom.ExecuteNonQuery()
            InsertUserPath = True

        Catch ex As Exception
            InsertUserPath = False
        End Try

        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Function


End Class
