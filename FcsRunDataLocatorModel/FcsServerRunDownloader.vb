Public Class FcsServerRunDownloader

    Private mServerDownloadRun As FcsUserRunInfo
    Public Property ServerDownloadRun() As FcsUserRunInfo
        Get
            Return mServerDownloadRun
        End Get
        Set(ByVal value As FcsUserRunInfo)
            mServerDownloadRun = value
        End Set
    End Property

    Public Sub New(run As FcsUserRunInfo)

        mServerDownloadRun = run

    End Sub

    Public Event DownloadEvent(txt As String)
    Public Event DownloadDoneEvent(cnt As Integer)

    Private mScanThread As Threading.Thread
    Public ReadOnly Property ScanThread() As Threading.Thread
        Get
            Return mScanThread
        End Get
    End Property

    Private mServerSpecList As ArrayList
    Public ReadOnly Property ServerSpecList() As ArrayList
        Get
            Return mServerSpecList
        End Get
    End Property

    Private mLocalSpecList As ArrayList
    Public ReadOnly Property LocalSpecList() As ArrayList
        Get
            Return mLocalSpecList
        End Get
    End Property

    Private mFailureList As ArrayList
    Public ReadOnly Property FailureList() As ArrayList
        Get
            Return mFailureList
        End Get
    End Property

    Private mFileCount = Nothing
    Public ReadOnly Property FileCount() As Integer
        Get
            If mFileCount Is Nothing Then
                mFileCount = 0
                If System.IO.Directory.Exists(ServerDownloadRun.FullRunPath) Then
                    mFileCount = System.IO.Directory.GetFiles(ServerDownloadRun.FullRunPath).Count
                End If
            End If
            Return mFileCount
        End Get
    End Property

    Private mImportFlag As Boolean = False
    Public Property ImportFlag() As Boolean
        Get
            Return mImportFlag
        End Get
        Set(ByVal value As Boolean)
            mImportFlag = value
        End Set
    End Property

    Private mClearAndReplaceFlag As Boolean = True
    Public Property ClearAndReplaceFlag() As Boolean
        Get
            Return mClearAndReplaceFlag
        End Get
        Set(ByVal value As Boolean)
            mClearAndReplaceFlag = value
        End Set
    End Property

    Private mDownloadSourceFileList = Nothing
    Public ReadOnly Property DownloadSourceFileList() As ArrayList
        Get
            If mDownloadSourceFileList Is Nothing Then DownloadPrep()
            Return mDownloadSourceFileList
        End Get
    End Property

    Private mDownloadTargetFileList = Nothing
    Public ReadOnly Property DownloadTargetFileList() As ArrayList
        Get
            If mDownloadTargetFileList Is Nothing Then DownloadPrep()
            Return mDownloadTargetFileList
        End Get
    End Property

    Private mLocalTargetRun As String
    Public ReadOnly Property LocalTargetRun() As String
        Get
            If mLocalTargetRun Is Nothing Then
                mLocalTargetRun = ServerDownloadRun.FullRunName
                If ImportFlag Then mLocalTargetRun = ServerDownloadRun.FcsRunInfo.UniqueRunName
            End If
            Return mLocalTargetRun
        End Get
    End Property


    Private mLocalTargetPath As String
    Public ReadOnly Property LocalTargetPath() As String
        Get
            If mLocalTargetPath Is Nothing Then
                mLocalTargetPath = System.IO.Path.Combine("C:\FlowRoot\Data", LocalTargetRun)
            End If
            Return mLocalTargetPath
        End Get
    End Property

    Private Function PrepTargetPath() As Boolean

        If System.IO.Directory.Exists(LocalTargetPath) And ClearAndReplaceFlag Then
            For Each item In System.IO.Directory.GetFiles(LocalTargetPath)
                System.IO.File.Delete(item)
            Next
        End If
        Return HelperClasses.Utility.Create_Tree(LocalTargetPath)

    End Function

    Private Sub DownloadPrep()

        mDownloadSourceFileList = New ArrayList
        mDownloadTargetFileList = New ArrayList
        If System.IO.Directory.Exists(ServerDownloadRun.FullRunPath) Then
            If Not System.IO.Directory.GetFiles(ServerDownloadRun.FullRunPath).Count = 0 Then
                If PrepTargetPath() Then
                    For Each item In System.IO.Directory.GetFiles(ServerDownloadRun.FullRunPath)
                        Dim targetfile = System.IO.Path.GetFileName(item)
                        Dim targetspec = System.IO.Path.Combine(LocalTargetPath, targetfile)
                        Dim fcsfile = New FcsFileInfo.FcsFileInfo(item)
                        If fcsfile.ValidFCSFlag Then
                            mDownloadSourceFileList.add(item)
                            mDownloadTargetFileList.add(targetspec)
                        End If
                    Next
                End If
            End If
        End If

    End Sub

    Private Sub DownloadThread()

        mServerSpecList = New ArrayList
        mLocalSpecList = New ArrayList
        mFailureList = New ArrayList

        For idx = 0 To DownloadSourceFileList.Count - 1
            Dim item = DownloadSourceFileList(idx)
            Dim targetspec = DownloadTargetFileList(idx)
            Dim targetfile = System.IO.Path.GetFileName(targetspec)
            Try
                System.IO.File.Copy(item, targetspec, True)
                mServerSpecList.Add(item)
                mLocalSpecList.Add(targetspec)
                RaiseEvent DownloadEvent(targetfile)
            Catch ex As Exception
                mFailureList.Add(item)
            End Try
        Next

        RaiseEvent DownloadDoneEvent(mServerSpecList.Count)

    End Sub

    Public Sub LaunchDownload()

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf DownloadThread))
        mScanThread.Name = "Start Scan"

        mScanThread.Start()

    End Sub
End Class
