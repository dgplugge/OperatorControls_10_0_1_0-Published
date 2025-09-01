Imports System.Data.SqlClient
Imports IsilonModel

Public Class IsilonDBConnection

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

    Private mTableName As String
    Public Property TableName() As String
        Get
            Return mTableName
        End Get
        Set(ByVal value As String)
            mTableName = value
        End Set
    End Property

    Private mQueryRunLocation = Nothing
    Public ReadOnly Property QueryRunLocation() As String
        Get
            If mQueryRunLocation Is Nothing Then
                '                mQueryRunLocation = "SELECT [FCSRunLocationId],[UniqueName],[Path],[FCSRunInfoId] FROM [FCSRunsSamples].[dbo].[FCSRunLocation]"
                mQueryRunLocation = "SELECT * FROM [FCSRunsSamples].[dbo].[FCSRunLocation]"
            End If
            Return mQueryRunLocation
        End Get
    End Property

    Private mQueryCurrentIsilonPath = Nothing
    Public ReadOnly Property QueryCurrentIsilonPath() As String
        Get
            If mQueryCurrentIsilonPath Is Nothing Then
                mQueryCurrentIsilonPath = "SELECT COUNT(*) FROM [FCSRunsSamples].[dbo].[FCSRunLocation] WHERE Path = @Path AND ComputerName = @ComputerName"
            End If
            Return mQueryCurrentIsilonPath
        End Get
    End Property



    Private mQueryCurrentPath = Nothing
    Public ReadOnly Property QueryCurrentPath() As String
        Get
            If mQueryCurrentPath Is Nothing Then
                mQueryCurrentPath = "SELECT COUNT(*) FROM [FCSRunsSamples].[dbo].[FCSRunLocation] WHERE Path = @Path"
            End If
            Return mQueryCurrentPath
        End Get
    End Property

    Private mQueryMatchingChecksums = Nothing
    Public ReadOnly Property QueryMatchingChecksums() As String
        Get
            If mQueryMatchingChecksums Is Nothing Then

                mQueryMatchingChecksums = "SELECT * FROM [FCSRunsSamples].[dbo].[FCSRunLocation] "
                mQueryMatchingChecksums += "WHERE [Checksum] = ANY "
                mQueryMatchingChecksums += "(SELECT [Checksum] FROM [FCSRunsSamples].[dbo].[FCSRunLocation] "
                mQueryMatchingChecksums += " EXCEPT "
                mQueryMatchingChecksums += "SELECT [Checksum] FROM [FCSRunsSamples].[dbo].[FcsRunInfo]) "
            End If
            Return mQueryMatchingChecksums
        End Get
    End Property

    Public Function CheckIsilonPath(currentPath As String) As Boolean

        CheckIsilonPath = False
        Try
            MyDatabaseConnection.Open()
            Dim SqlCom = New SqlCommand(QueryCurrentIsilonPath, MyDatabaseConnection)

            SqlCom.Parameters.Add("@Path", SqlDbType.NVarChar).Value = currentPath
            SqlCom.Parameters.Add("@ComputerName", SqlDbType.NVarChar).Value = "ncifs-eib-p.nci.nih.gov"

            CheckIsilonPath = Not SqlCom.ExecuteScalar() = 0

        Catch ex As Exception

        End Try
        MyDatabaseConnection.Close()
        MyDatabaseConnection.Dispose()

    End Function

    Private mCurrentDivaExper As IsilonModel.DivaExper
    Public Property CurrentDivaExper() As IsilonModel.DivaExper
        Get
            Return mCurrentDivaExper
        End Get
        Set(ByVal value As IsilonModel.DivaExper)
            mCurrentDivaExper = value
        End Set
    End Property

    Public Function UpdateRunInfo(CurExper As IsilonModel.DivaExper) As Boolean

        CurrentDivaExper = CurExper
        UpdateRunInfo = False
        Try
            mMyDatabaseConnection = New SqlConnection(ConnectionString)
            If MyDatabaseConnection.State = ConnectionState.Closed Then MyDatabaseConnection.Open()

            Dim SqlCom = New SqlCommand(InsertDivaInfo, MyDatabaseConnection)
            'Dim dr As SqlDataReader

            'FCSRunInfoId, UniqueName, MachineName, FcsUser, FCSRunDateTime
            SqlCom.Parameters.Add("@UniqueName", SqlDbType.NVarChar).Value = CurExper.NewUniquePath
            SqlCom.Parameters.Add("@MachineName", SqlDbType.NVarChar).Value = CurExper.SerialNumber
            SqlCom.Parameters.Add("@FcsUser", SqlDbType.NVarChar).Value = CurExper.AssignedNCIUser
            SqlCom.Parameters.Add("@FcsRun", SqlDbType.NVarChar).Value = CurExper.Rxxxxx
            SqlCom.Parameters.Add("@Checksum", SqlDbType.Char).Value = CurExper.ExperChecksumString
            SqlCom.Parameters.Add("@Diskspace", SqlDbType.Float).Value = CurExper.ExperDiskSpace
            SqlCom.Parameters.Add("@FCSRunDateTime", SqlDbType.DateTime).Value = CurExper.NormalExperDate

            SqlCom.ExecuteNonQuery()
            UpdateRunInfo = True

        Catch ex As Exception

        End Try
        MyDatabaseConnection.Close()
        MyDatabaseConnection.Dispose()


    End Function

    Private mMissingKeyList As List(Of String)
    Public Property MissingKeyList() As List(Of String)
        Get
            Return mMissingKeyList
        End Get
        Set(ByVal value As List(Of String))
            mMissingKeyList = value
        End Set
    End Property

    Public Function VerifyRunInfo() As Integer

        VerifyRunInfo = 0
        Try
            mMyDatabaseConnection = New SqlConnection(ConnectionString)
            If MyDatabaseConnection.State = ConnectionState.Closed Then MyDatabaseConnection.Open()

            Dim SqlCom = New SqlCommand(QueryMatchingChecksums, MyDatabaseConnection)

            Dim dr = SqlCom.ExecuteReader(CommandBehavior.CloseConnection)

            MyDataTable = New DataTable("Test")
            MyDataTable.Load(dr)

            mMissingKeyList = New List(Of String)
            '            Dim PathValue As Common.DbDataRecord
            For Each row In MyDataTable.Rows
                mMissingKeyList.Add(row("Path"))
            Next

            dr.Close()

            VerifyRunInfo = MissingKeyList.Count
        Catch ex As Exception

        End Try
        MyDatabaseConnection.Close()
        MyDatabaseConnection.Dispose()


    End Function

    Private mInsertDivaInfo = Nothing
    Public ReadOnly Property InsertDivaInfo() As String
        Get
            If mInsertDivaInfo Is Nothing Then
                mInsertDivaInfo = "INSERT INTO [FCSRunsSamples].[dbo].[FCSRunInfo](UniqueName, MachineName, FcsUser, FcsRun, FCSRunDateTime, Checksum, Diskspace)"
                mInsertDivaInfo += " VALUES(@UniqueName, @MachineName, @FcsUser, @FcsRun, @FCSRunDateTime, @Checksum, @Diskspace)"
            End If
            Return mInsertDivaInfo
        End Get
    End Property



    Private mInsertPath = Nothing
    Public ReadOnly Property InsertPath() As String
        Get
            If mInsertPath Is Nothing Then
                mInsertPath = "INSERT INTO [FCSRunsSamples].[dbo].[FCSRunLocation](Path, ComputerName, Checksum, Local)"
                mInsertPath += " VALUES(@Path, @ComputerName, @Checksum, @Local)"
            End If
            Return mInsertPath
        End Get
    End Property

    Private mQueryRunInfo = Nothing
    Public ReadOnly Property QueryRunInfo() As String
        Get
            If mQueryRunInfo Is Nothing Then
                mQueryRunInfo = "SELECT * FROM [dbo].[FCSRunInfo]"
            End If
            Return mQueryRunInfo
        End Get
    End Property

    Public Function InsertLocationInfo(info As IsilonLocationRecord)

        InsertLocationInfo = False
        Try
            mMyDatabaseConnection = New SqlConnection(ConnectionString)
            If MyDatabaseConnection.State = ConnectionState.Closed Then MyDatabaseConnection.Open()

            Dim SqlCom = New SqlCommand(InsertPath, MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@Path", SqlDbType.NVarChar).Value = info.Path
            SqlCom.Parameters.Add("@Checksum", SqlDbType.Char).Value = info.Checksum
            If (info.Path.StartsWith("\\")) Then
                Dim parts = info.Path.Split("\")
                SqlCom.Parameters.Add("@ComputerName", SqlDbType.NVarChar).Value = parts(2)
                SqlCom.Parameters.Add("@Local", SqlDbType.Bit).Value = False
            Else
                SqlCom.Parameters.Add("@ComputerName", SqlDbType.NVarChar).Value = System.Environment.GetEnvironmentVariable("ComputerName")
                SqlCom.Parameters.Add("@Local", SqlDbType.Bit).Value = True
            End If

            SqlCom.ExecuteNonQuery()
            InsertLocationInfo = True

        Catch ex As Exception

        End Try
        MyDatabaseConnection.Close()
        MyDatabaseConnection.Dispose()


    End Function

    Public Function InsertNewPath(currentPath As String, checksum As String) As Boolean

        ' UniqueName, Path, ComputerName
        InsertNewPath = False
        Try
            mMyDatabaseConnection = New SqlConnection(ConnectionString)
            If MyDatabaseConnection.State = ConnectionState.Closed Then MyDatabaseConnection.Open()

            Dim SqlCom = New SqlCommand(InsertPath, MyDatabaseConnection)
            'Dim dr As SqlDataReader

            SqlCom.Parameters.Add("@Path", SqlDbType.NVarChar).Value = currentPath
            SqlCom.Parameters.Add("@Checksum", SqlDbType.NVarChar).Value = checksum
            SqlCom.Parameters.Add("@ComputerName", SqlDbType.NVarChar).Value = System.Environment.GetEnvironmentVariable("ComputerName")

            SqlCom.ExecuteNonQuery()
            InsertNewPath = True

        Catch ex As Exception

        End Try
        MyDatabaseConnection.Close()
        MyDatabaseConnection.Dispose()


    End Function

    Public Sub RetrieveFcsRunsInfo()

        Try
            MyDatabaseConnection.Open()

            Dim SqlCom = New SqlCommand(QueryRunInfo, MyDatabaseConnection)
            'Dim dr As SqlDataReader
            Using dr = SqlCom.ExecuteReader(CommandBehavior.CloseConnection)

                MyDataTable = New DataTable("Test")
                MyDataTable.Load(dr)
                dr.Close()

            End Using

        Catch ex As Exception

        End Try
        MyDatabaseConnection.Close()
        MyDatabaseConnection.Dispose()

    End Sub

    Public Function CheckPath(currentPath As String) As Boolean

        CheckPath = False
        Try
            MyDatabaseConnection.Open()
            '            Dim SearchString = String.Format(QueryCurrentPath, currentPath)
            Dim SqlCom = New SqlCommand(QueryCurrentPath, MyDatabaseConnection)

            SqlCom.Parameters.Add("@Path", SqlDbType.NVarChar).Value = currentPath
            'SqlCom.Parameters.Add("@Path", SqlDbType.NVarChar).Value = "\\nci-02115264.nci.nih.gov\FCS Runs\FCSRun\asheem\H656385004_06-JUL-2018_13!46_asheem_R00004"
            'Dim dr As SqlDataReader
            CheckPath = Not SqlCom.ExecuteScalar() = 0

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\Log.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try
        MyDatabaseConnection.Close()
        MyDatabaseConnection.Dispose()


    End Function

    Private mConnectionString As String = "Server=NCI-02115264;Database=FCSRunsSamples;User ID=""FlowDBAdmin"";Password=""Cell1quest!"""
    '    Private mConnectionString As String = "Server=NCI-02115264;Database=FCSRunsSamples;Trusted_Connection=Yes"
    Public ReadOnly Property ConnectionString() As String
        Get
            Return mConnectionString
        End Get
    End Property

    Private mMyDatabaseConnection = Nothing
    Public ReadOnly Property MyDatabaseConnection() As SqlConnection
        Get
            If mMyDatabaseConnection Is Nothing Then
                mMyDatabaseConnection = New SqlConnection(ConnectionString)
                IO.File.AppendAllText("C:\Users\Public\Documents\Log.txt", String.Format("{0}{1}", Environment.NewLine, ConnectionString))

            End If
            Return mMyDatabaseConnection
        End Get
    End Property

    Private mQueryCurrentTable = Nothing
    Public ReadOnly Property QueryCurrentTable() As String
        Get
            Return String.Format("SELECT * FROM [FCSRunsSamples].[dbo].[{0}]", TableName)
        End Get
    End Property

    Public Sub RetrieveCurrentTable()

        Try
            MyDatabaseConnection.Open()

            Dim SqlCom = New SqlCommand(QueryCurrentTable, MyDatabaseConnection)
            'Dim dr As SqlDataReader
            Using dr = SqlCom.ExecuteReader(CommandBehavior.CloseConnection)

                MyDataTable = New DataTable(TableName)
                MyDataTable.Load(dr)
                dr.Close()

            End Using

        Catch ex As Exception

        End Try
        MyDatabaseConnection.Close()
        MyDatabaseConnection.Dispose()

    End Sub

    Public Sub RetrieveFcsRunsLocation()

        Try
            MyDatabaseConnection.Open()

            Dim SqlCom = New SqlCommand(QueryRunLocation, MyDatabaseConnection)
            'Dim dr As SqlDataReader
            Using dr = SqlCom.ExecuteReader(CommandBehavior.CloseConnection)

                MyDataTable = New DataTable("Test")
                MyDataTable.Load(dr)
                dr.Close()

            End Using

        Catch ex As Exception

        End Try
        MyDatabaseConnection.Close()
        MyDatabaseConnection.Dispose()

    End Sub


End Class
