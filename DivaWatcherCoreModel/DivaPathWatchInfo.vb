Imports System.IO
Imports Topshelf

Public Class DivaPathWatchInfo
    Implements ServiceControl

    Private mDivaPathWatcher As IO.FileSystemWatcher
    Public Property DivaPathWatcher() As IO.FileSystemWatcher
        Get
            Return mDivaPathWatcher
        End Get
        Set(ByVal value As IO.FileSystemWatcher)
            mDivaPathWatcher = value
        End Set
    End Property

    Public Sub New()


    End Sub

    Private mFullPath As String
    Public Property FullPath() As String
        Get
            Return mFullPath
        End Get
        Set(ByVal value As String)
            mFullPath = value
        End Set
    End Property

    Private mTextLogFile As String
    Public Property TextLogFile() As String
        Get
            Return mTextLogFile
        End Get
        Set(ByVal value As String)
            mTextLogFile = value
        End Set
    End Property

    Private mWatcherServiceDivaLogSpec = Nothing
    Public ReadOnly Property WatcherServiceDivaLogSpec() As String
        Get
            If mWatcherServiceDivaLogSpec Is Nothing Then mWatcherServiceDivaLogSpec = System.IO.Path.Combine(WatcherServiceLogPath, WatcherServiceDivaLogName)
            Return mWatcherServiceDivaLogSpec
        End Get
    End Property

    Private mWatcherServiceDivaLogName As String = "NewDivaWatcherLog.txt"
    Public Property WatcherServiceDivaLogName() As String
        Get
            Return mWatcherServiceDivaLogName
        End Get
        Set(ByVal value As String)
            mWatcherServiceDivaLogName = value
        End Set
    End Property

    Private mWatcherServiceLogPath As String = "C:\Users\Public\Documents"
    Public Property WatcherServiceLogPath() As String
        Get
            Return mWatcherServiceLogPath
        End Get
        Set(ByVal value As String)
            mWatcherServiceLogPath = value
        End Set
    End Property

    Private Sub RecordNewPath(path As String)

        'Note: I added a reference to System.Windows.Forms so that I could use MessageBox
        '        Windows.Forms.MessageBox.Show(Text)
        'The line below writes the text to a file so that you can see the application working,      ' as you will not see the message boxes while the application is running as a service.      
        File.AppendAllLines(WatcherServiceDivaLogSpec, New String() {path})

        Try
            DBDivaWatcherTable.InsertUserPath(path)

        Catch ex As Exception
            IO.File.AppendAllText(WatcherServiceDivaLogSpec, String.Format("{0}{1}", Environment.NewLine, ex.ToString()))
        End Try

    End Sub

    Private Sub mDivaPathWatcherCreatedHandler(sender As Object, e As FileSystemEventArgs)

        FullPath = e.FullPath
        RecordNewPath(FullPath)

    End Sub

    Private mWatchPathList As List(Of String)
    Public Property WatchPathList() As List(Of String)
        Get
            Return mWatchPathList
        End Get
        Set(ByVal value As List(Of String))
            mWatchPathList = value
        End Set
    End Property

    Private mWatcherList As List(Of FileSystemWatcher)
    Public Property WatcherList() As List(Of FileSystemWatcher)
        Get
            Return mWatcherList
        End Get
        Set(ByVal value As List(Of FileSystemWatcher))
            mWatcherList = value
        End Set
    End Property

    Private mDBExperPaths As DBDivaModel.DBExperPaths
    Public Property DBExperPaths() As DBDivaModel.DBExperPaths
        Get
            Return mDBExperPaths
        End Get
        Set(ByVal value As DBDivaModel.DBExperPaths)
            mDBExperPaths = value
        End Set
    End Property

    Private Function CreateWatcher(path As String) As FileSystemWatcher

        CreateWatcher = New IO.FileSystemWatcher
        CreateWatcher.Path = path
        CreateWatcher.IncludeSubdirectories = True
        CreateWatcher.EnableRaisingEvents = True

        CreateWatcher.NotifyFilter = IO.NotifyFilters.DirectoryName
        AddHandler CreateWatcher.Created, AddressOf mDivaPathWatcherCreatedHandler
        AddHandler CreateWatcher.Renamed, AddressOf mDivaPathWatcherRenamedHandler

    End Function


    Public Function Start(hostControl As HostControl) As Boolean Implements ServiceControl.Start

        IO.File.AppendAllText(WatcherServiceDivaLogSpec, String.Format("{0}{1}", Environment.NewLine, "Attempting to start service"))

        DBExperPaths = New DBDivaModel.DBExperPaths
        WatcherList = New List(Of FileSystemWatcher)

        IO.File.AppendAllText(WatcherServiceDivaLogSpec, String.Format("{0}{1}", Environment.NewLine, "Starting watcher loop"))
        For Each item In DBExperPaths.PathList
            Try
                WatcherList.Add(CreateWatcher(item))
            Catch ex As Exception
                IO.File.AppendAllText(WatcherServiceDivaLogSpec, String.Format("{0}{1}", Environment.NewLine, "Creation error "))
                IO.File.AppendAllText(WatcherServiceDivaLogSpec, String.Format("{0}{1}", Environment.NewLine, ex.ToString))
            End Try
        Next
        IO.File.AppendAllText(WatcherServiceDivaLogSpec, String.Format("{0}{1}", Environment.NewLine, "Loop finished"))

        Return True

    End Function

    Private mOldFulName As String
    Public Property OldFullName() As String
        Get
            Return mOldFulName
        End Get
        Set(ByVal value As String)
            mOldFulName = value
        End Set
    End Property
    Private Sub mDivaPathWatcherRenamedHandler(sender As Object, e As RenamedEventArgs)

        FullPath = e.FullPath
        OldFullName = e.OldFullPath
        RecordRenamePath(OldFullName, FullPath)

    End Sub

    Private mDBDivaWatcherTable = Nothing
    Public ReadOnly Property DBDivaWatcherTable() As DBDivaModel.DBDivaWatcherTable
        Get
            If mDBDivaWatcherTable Is Nothing Then mDBDivaWatcherTable = New DBDivaModel.DBDivaWatcherTable
            Return mDBDivaWatcherTable
        End Get
    End Property


    Private Sub RecordRenamePath(oldFullName As String, fullPath As String)

        File.AppendAllLines(WatcherServiceDivaLogSpec, New String() {String.Format("{0} renamed to {1}", oldFullName, fullPath)})
        Try
            DBDivaWatcherTable.InsertRenamePath(fullPath)
            DBDivaWatcherTable.RemoveOriginalPath(oldFullName)

        Catch ex As Exception
            IO.File.AppendAllText(WatcherServiceDivaLogSpec, String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try

    End Sub

    Public Function [Stop](hostControl As HostControl) As Boolean Implements ServiceControl.Stop

        Return True

    End Function
End Class
