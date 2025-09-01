Imports System.Data.SqlClient
Imports DBTableClasses

Public Class DBScanTrackerWatcherLog

    Public Sub New()

    End Sub

    Private mFcsWatchLog As DBTableClasses.FcsWatchLog
    Public Property FcsWatchLog() As DBTableClasses.FcsWatchLog
        Get
            Return mFcsWatchLog
        End Get
        Set(ByVal value As DBTableClasses.FcsWatchLog)
            mFcsWatchLog = value
        End Set
    End Property

    Private mQueryFcsWatcherLog = Nothing
    Public ReadOnly Property QueryFcsWatcherLog() As String
        Get
            If mQueryFcsWatcherLog Is Nothing Then
                mQueryFcsWatcherLog = "Select [FcsFullPath] FROM [FCSRunsSamples].[dbo].[FcsWatcherLog] "
                mQueryFcsWatcherLog += " ORDER BY  [FcsWatcherLogId] DESC "
            End If
            Return mQueryFcsWatcherLog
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

    Private mFcsWatchLogList = Nothing
    Public ReadOnly Property FcsWatchLogList() As List(Of DBTableClasses.FcsWatchLog)
        Get
            If mFcsWatchLogList Is Nothing Then ReadRunDatabase()
            Return mFcsWatchLogList
        End Get
    End Property

    Private mPathList = Nothing
    Public ReadOnly Property PathList() As List(Of String)
        Get
            If mPathList Is Nothing Then ReadRunDatabase()
            Return mPathList
        End Get
    End Property


    Private mCurrentFcsWatcherItem As FcsWatchLog
    Public Property CurrentFcsWatcherItem() As FcsWatchLog
        Get
            Return mCurrentFcsWatcherItem
        End Get
        Set(ByVal value As FcsWatchLog)
            mCurrentFcsWatcherItem = value
        End Set
    End Property

    Private mFcsWatcherLoggerSpec As String = "C:\Users\Public\Documents\FcsWatcherLogger.txt"
    Public Property FcsWatcherLoggerSpec() As String
        Get
            Return mFcsWatcherLoggerSpec
        End Get
        Set(ByVal value As String)
            mFcsWatcherLoggerSpec = value
        End Set
    End Property

    Private Function ReadRunDatabase() As Boolean

        ReadRunDatabase = False
        DBConnection = New DBConnectionModel.DBConnection()
        DBConnection.MyDatabaseConnection.Open()

        mFcsWatchLogList = New List(Of DBTableClasses.FcsWatchLog)
        mPathList = New List(Of String)

        Dim SqlCom = New SqlCommand(QueryFcsWatcherLog, DBConnection.MyDatabaseConnection)

        Try
            Using dr As IDataReader = SqlCom.ExecuteReader()

                While dr.Read
                    Dim NewFolder = dr.GetString(0)
                    '                    If System.IO.Directory.Exists(NewFolder) Then
                    CurrentFcsWatcherItem = New DBTableClasses.FcsWatchLog(NewFolder)
                        mPathList.add(NewFolder)
                        mFcsWatchLogList.Add(CurrentFcsWatcherItem)
                    '                    End If
                End While
                dr.Close()
                ReadRunDatabase = True

            End Using
        Catch ex As Exception
            IO.File.AppendAllText(FcsWatcherLoggerSpec, String.Format("{0}{1}", Environment.NewLine, ex.ToString()))
        End Try

        DBConnection.MyDatabaseConnection.Close()
        DBConnection.MyDatabaseConnection.Dispose()

    End Function


End Class
