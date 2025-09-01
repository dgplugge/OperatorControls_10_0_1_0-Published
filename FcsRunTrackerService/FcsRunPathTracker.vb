Imports System.IO
Imports Topshelf

Public Class FcsRunPathTracker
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

    Private Sub RecordNewPath(path As String)



    End Sub

    Private Sub mFcsRunPathWatcherCreatedHandler(sender As Object, e As FileSystemEventArgs)

        FullPath = e.FullPath
        RecordNewPath(FullPath)

    End Sub

    Public Function Start(hostControl As HostControl) As Boolean Implements ServiceControl.Start

        mFcsRunPathWatcher = New IO.FileSystemWatcher
        mFcsRunPathWatcher.Path = "\\nci-02041777.nci.nih.gov\FcsRuns\FCSRun"
        mFcsRunPathWatcher.IncludeSubdirectories = True
        mFcsRunPathWatcher.EnableRaisingEvents = True

        mFcsRunPathWatcher.NotifyFilter = IO.NotifyFilters.DirectoryName
        AddHandler mFcsRunPathWatcher.Created, AddressOf mFcsRunPathWatcherCreatedHandler

        Return True

    End Function

    Public Function [Stop](hostControl As HostControl) As Boolean Implements ServiceControl.Stop

        Return True

    End Function
End Class
