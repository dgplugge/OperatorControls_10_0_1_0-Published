Public Class LocalFcsScan

    Private mRoot As String
    Public ReadOnly Property Root() As String
        Get
            Return mRoot
        End Get
    End Property

    Public Sub New(path As String)

        If System.IO.Directory.Exists(path) Then mRoot = path

    End Sub

    Public Event ScanFoundEvent(folder As String, file As String)
    Public Event ScanFolderFoundEvent(folder As String)
    Public Event ScanFileFoundEvent(file As String)
    Public Event ScanFullSpecFoundEvent(path As String)
    Public Event ScanDoneEvent()

    Private ProcessThread As Threading.Thread

    Public Sub LaunchLocalScan()

        ProcessThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanRoot))
        ProcessThread.Name = "FileScan"
        ProcessThread.Start()

    End Sub

    Private mSkipList = Nothing
    Public ReadOnly Property SkipList() As ArrayList
        Get
            If mSkipList Is Nothing Then
                mSkipList = New ArrayList
                mSkipList.add("My Project")
                mSkipList.add("bin")
                mSkipList.add("debug")
            End If
            Return mSkipList
        End Get
    End Property

    Public Sub AddPath(path As String)

        Dim parent = System.IO.Path.GetDirectoryName(path)
        Dim fold = System.IO.Path.GetFileNameWithoutExtension(parent)
        If SkipList.Contains(fold) Then Exit Sub

        RaiseEvent ScanFullSpecFoundEvent(path)
        mScannedPathList.Add(path)

    End Sub

    Private mCurrentIndex As Integer
    Public ReadOnly Property CurrentIndex() As Integer
        Get
            Return mCurrentIndex
        End Get
    End Property

    Public Event ProgressEvent(idx As Integer, tot As Integer)

    Public Sub RecursiveScan(path As String)

        If System.IO.Directory.Exists(path) Then
            Try
                If PreList.Contains(path) Then
                    mCurrentIndex = PreList.IndexOf(path)
                    RaiseEvent ProgressEvent(CurrentIndex, PreList.Count)
                End If
                If Not System.IO.Directory.GetDirectories(path).Count = 0 Then
                    For Each item In System.IO.Directory.GetDirectories(path)
                        RecursiveScan(item)
                    Next
                End If

                If Not System.IO.Directory.GetFiles(path, "*.fcs").Count = 0 Then
                    If System.IO.Directory.GetFiles(path, "*.xml").Count = 0 Then
                        RaiseEvent ScanFullSpecFoundEvent(path)
                        AddPath(path)
                    End If
                End If
            Catch ex As Exception

            End Try

        End If

    End Sub

    Private mStoredPathList = Nothing
    Public Property StoredPathList() As PersistentPathList
        Get
            If mStoredPathList Is Nothing Then mStoredPathList = New PersistentPathList(Root, "FcsRuns")
            Return mStoredPathList
        End Get
        Set(ByVal value As PersistentPathList)
            mStoredPathList = value
        End Set
    End Property

    Public Sub SaveFullPathList()

        StoredPathList.SetList(ScannedPathList)
        StoredPathList.Save()

    End Sub

    Public ReadOnly Property ScanRequired() As Boolean
        Get
            Return StoredPathList.PathList Is Nothing
        End Get
    End Property

    Private mScannedPathList = Nothing
    Public ReadOnly Property ScannedPathList() As ArrayList
        Get
            Return mScannedPathList
        End Get
    End Property

    Private mPreList As ArrayList
    Public ReadOnly Property PreList() As ArrayList
        Get
            Return mPreList
        End Get
    End Property

    Public Function PreCount(path) As Integer

        mPreList = New ArrayList
        For Each lvl1 In System.IO.Directory.GetDirectories(path)
            Try
                For Each lvl2 In System.IO.Directory.GetDirectories(lvl1)
                    mPreList.Add(lvl2)
                Next
            Catch ex As Exception

            End Try
        Next
        PreCount = mPreList.Count

    End Function

    Public Sub ScanRoot()

        mScannedPathList = New ArrayList

        If System.IO.Directory.Exists(Root) Then
            PreCount(Root)
            RecursiveScan(Root)
        End If
        RaiseEvent ScanDoneEvent()

    End Sub

    Public Sub ClearList()

        mScannedPathList = Nothing
        mStoredPathList = Nothing

    End Sub

End Class
