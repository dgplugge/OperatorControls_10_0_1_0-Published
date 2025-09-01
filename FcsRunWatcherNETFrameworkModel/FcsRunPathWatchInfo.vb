Imports System.IO
Imports Topshelf

Public Class FcsRunPathWatchInfo
    Implements ServiceControl

    Private mFcsRunPathWatcher As IO.FileSystemWatcher
    Public Property FcsRunPathWatcher() As IO.FileSystemWatcher
        Get
            Return mFcsRunPathWatcher
        End Get
        Set(ByVal value As IO.FileSystemWatcher)
            mFcsRunPathWatcher = value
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

    Private Sub RecordNewPath(path As String)

        'Note: I added a reference to System.Windows.Forms so that I could use MessageBox
        '        Windows.Forms.MessageBox.Show(Text)
        'The line below writes the text to a file so that you can see the application working,      ' as you will not see the message boxes while the application is running as a service.      
        File.AppendAllLines(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.
          CommonDocuments), "TimedNotifierNewWatcherLog.txt"), New String() {path})

        Try
            DBFcsRunsWatcherTable.InsertUserPath(path)

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\NewWatcherLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))
        End Try

    End Sub

    Private Sub mFcsRunPathWatcherCreatedHandler(sender As Object, e As FileSystemEventArgs)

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

    Private mDBFcsRunPaths As DBAccessModel.DBFcsRunPaths
    Public Property DBFcsRunPaths() As DBAccessModel.DBFcsRunPaths
        Get
            Return mDBFcsRunPaths
        End Get
        Set(ByVal value As DBAccessModel.DBFcsRunPaths)
            mDBFcsRunPaths = value
        End Set
    End Property

    Private Function CreateWatcher(path As String) As FileSystemWatcher

        CreateWatcher = New IO.FileSystemWatcher
        CreateWatcher.Path = path
        CreateWatcher.IncludeSubdirectories = True
        CreateWatcher.EnableRaisingEvents = True

        CreateWatcher.NotifyFilter = IO.NotifyFilters.DirectoryName
        AddHandler CreateWatcher.Created, AddressOf mFcsRunPathWatcherCreatedHandler
        AddHandler CreateWatcher.Renamed, AddressOf mFcsRunPathWatcherRenamedHandler

    End Function


    Public Function Start(hostControl As HostControl) As Boolean Implements ServiceControl.Start

        DBFcsRunPaths = New DBAccessModel.DBFcsRunPaths
        WatcherList = New List(Of FileSystemWatcher)
        For Each item In DBFcsRunPaths.PathList
            WatcherList.Add(CreateWatcher(item))
        Next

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
    Private Sub mFcsRunPathWatcherRenamedHandler(sender As Object, e As RenamedEventArgs)

        FullPath = e.FullPath
        OldFullName = e.OldFullPath
        RecordRenamePath(OldFullName, FullPath)

    End Sub

    Private mDBFcsRunsWatcherTable = Nothing
    Public ReadOnly Property DBFcsRunsWatcherTable() As DBAccessModel.DBFcsRunsWatcherTable
        Get
            If mDBFcsRunsWatcherTable Is Nothing Then mDBFcsRunsWatcherTable = New DBAccessModel.DBFcsRunsWatcherTable
            Return mDBFcsRunsWatcherTable
        End Get
    End Property


    Private Sub RecordRenamePath(oldFullName As String, fullPath As String)

        File.AppendAllLines(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.
          CommonDocuments), "TimedNotifierNewWatcherLog.txt"), New String() {String.Format("{0} renamed to {1}", oldFullName, fullPath)})
        Try
            DBFcsRunsWatcherTable.InsertRenamePath(fullPath)
            DBFcsRunsWatcherTable.RemoveOriginalPath(oldFullName)

        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\NewWatcherLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try

    End Sub

    Public Function [Stop](hostControl As HostControl) As Boolean Implements ServiceControl.Stop

        Return True

    End Function
End Class
