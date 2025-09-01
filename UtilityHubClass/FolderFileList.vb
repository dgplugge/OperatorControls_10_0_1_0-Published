Public Class FolderFileList

    Private mFullFolderFileList As ArrayList
    Public ReadOnly Property FullFolderFileList() As ArrayList
        Get
            Return mFullFolderFileList
        End Get
    End Property

    Private mUniqueFileList As ArrayList
    Public ReadOnly Property UniqueFileList() As ArrayList
        Get
            Return mUniqueFileList
        End Get
    End Property

    Private mUniqueFolderList As ArrayList
    Public ReadOnly Property UniqueFolderList() As ArrayList
        Get
            Return mUniqueFolderList
        End Get
    End Property

    Private mFilteredIndices = Nothing
    Public ReadOnly Property FilteredIndices() As ArrayList
        Get
            If mFilteredIndices Is Nothing Then
                mFilteredIndices = New ArrayList
                For idx = 0 To DatedPaths.FullPathList.Count - 1
                    mFilteredIndices.add(idx)
                Next
            End If
            Return mFilteredIndices
        End Get
    End Property

    Private mDatedPaths As DatedPath
    Public ReadOnly Property DatedPaths() As DatedPath
        Get
            If mDatedPaths Is Nothing Then
                mDatedPaths = New DatedPath(FullPathList)
            End If
            Return mDatedPaths
        End Get
    End Property

    Private mFilteredDateList As ArrayList
    Public ReadOnly Property FilteredDateList() As ArrayList
        Get
            mFilteredDateList = New ArrayList
            For Each idx In FilteredIndices
                mFilteredDateList.Add(DatedPaths.FullDateList(idx))
            Next
            Return mFilteredDateList
        End Get
    End Property


    Private mFilteredPathList As ArrayList
    Public ReadOnly Property FilteredPathList() As ArrayList
        Get
            mFilteredPathList = New ArrayList
            For Each idx In FilteredIndices
                mFilteredPathList.Add(DatedPaths.FullPathList(idx))
            Next
            Return mFilteredPathList
        End Get
    End Property

    Private mFilteredFolderList As ArrayList
    Public ReadOnly Property FilteredFolderList() As ArrayList
        Get
            mFilteredFolderList = New ArrayList
            For Each idx In FilteredIndices
                mFilteredFolderList.Add(FullFolderList(idx))
            Next
            Return mFilteredFolderList
        End Get
    End Property

    Private mFilteredFileList As ArrayList
    Public ReadOnly Property FilteredFileList() As ArrayList
        Get
            mFilteredFileList = New ArrayList
            For Each idx In FilteredIndices
                mFilteredFileList.Add(FullFileList(idx))
            Next
            Return mFilteredFileList
        End Get
    End Property

    Public Sub FilterByFilename(name As String)

        Dim tmp = FilteredIndices
        mFilteredIndices = New ArrayList
        For Each idx In tmp
            If FullFileList(idx).ToString.ToUpper = name.ToUpper Then mFilteredIndices.Add(idx)
        Next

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

    Private mFullFileList = Nothing
    Public ReadOnly Property FullFileList() As ArrayList
        Get
            If mFullFileList Is Nothing Then
                mFullFileList = New ArrayList
                For Each item In DatedPaths.FullRecordList
                    mFullFileList.add(item.Filename)
                Next
            End If
            Return mFullFileList
        End Get
    End Property

    Private mFullFolderList = Nothing
    Public ReadOnly Property FullFolderList() As ArrayList
        Get
            If mFullFolderList Is Nothing Then
                mFullFolderList = New ArrayList
                For Each item In DatedPaths.FullRecordList
                    mFullFolderList.add(item.Folder)
                Next
            End If
            Return mFullFolderList
        End Get
    End Property

    Private mSinceDate As Date
    Public Property SinceDate() As Date
        Get
            Return mSinceDate
        End Get
        Set(ByVal value As Date)
            mSinceDate = value
        End Set
    End Property

    Public Sub FilterByDates(dat As Date)

        SinceDate = dat
        FilterByDates()

    End Sub

    Public Sub LaunchFilterByDates(dat As Date)

        SinceDate = dat

        ProcessThread = New Threading.Thread(New Threading.ThreadStart(AddressOf FilterByDates))
        ProcessThread.Name = "FileScan"
        ProcessThread.Start()

    End Sub

    Public Sub FilterByDates()

        Dim tmp = FilteredIndices
        mFilteredIndices = New ArrayList
        For Each idx In tmp
            If DatedPaths.FullDateList(idx) > SinceDate Then
                mFilteredIndices.add(idx)
                '                RaiseEvent ScanFoundEvent(FullFolderList(idx), FullFileList(idx))
            End If
        Next

    End Sub

    Private mFullPathList As ArrayList
    Public ReadOnly Property FullPathList() As ArrayList
        Get
            Return mFullPathList
        End Get
    End Property

    Private Sub ProcessPaths()

        For Each item In FullPathList

            ProcessPath(item)

        Next

    End Sub

    Public Sub AddPath(path As String)

        Dim parent = System.IO.Path.GetDirectoryName(path)
        Dim fold = System.IO.Path.GetFileNameWithoutExtension(parent)
        If SkipList.Contains(fold) Then Exit Sub
        Dim name = System.IO.Path.GetFileName(path)
        If name.Contains("Designer.vb") Then Exit Sub

        RaiseEvent ScanFullSpecFoundEvent(path)
        mFullPathList.Add(path)

    End Sub

    Public Sub ProcessPath(path As String)

        Dim parent = System.IO.Path.GetDirectoryName(path)
        Dim fold = System.IO.Path.GetFileNameWithoutExtension(parent)
        Dim name = System.IO.Path.GetFileName(path)
        Dim ext = System.IO.Path.GetExtension(path)
        Dim newval = String.Format("{0}\{1}", fold, name)
        If Not mFullFolderFileList.Contains(newval) Then
            RaiseEvent ScanFoundEvent(fold, name)
            mFullFolderFileList.Add(newval)
            If Not mUniqueFolderList.Contains(fold) Then
                mUniqueFolderList.Add(fold)
                RaiseEvent ScanFolderFoundEvent(fold)
            End If
            If Not mUniqueFileList.Contains(name) Then
                mUniqueFileList.Add(name)
                RaiseEvent ScanFileFoundEvent(name)
            End If
        End If

    End Sub

    Public Sub RecursiveScan(path As String)

        If System.IO.Directory.Exists(path) Then
            If Not System.IO.Directory.GetDirectories(path).Count = 0 Then
                For Each item In System.IO.Directory.GetDirectories(path)
                    RecursiveScan(item)
                Next
            End If

            For Each item In System.IO.Directory.GetFiles(path, "*.vb")
                RaiseEvent ScanFullSpecFoundEvent(item)
                AddPath(item)
            Next

        End If

    End Sub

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

    Private CurrentFolder As String
    Public Sub ScanFolderDate(fold As String)

        CurrentFolder = fold

    End Sub

    Private mVbPathList = Nothing
    Public Property VbPathList() As PersistentPathList
        Get
            If mVbPathList Is Nothing Then mVbPathList = New PersistentPathList(Root)
            Return mVbPathList
        End Get
        Set(ByVal value As PersistentPathList)
            mVbPathList = value
        End Set
    End Property

    Private Sub SaveFullPathList()

        VbPathList.SetList(FullPathList)
        VbPathList.Save()

    End Sub

    Public Sub ScanRoot()

        mUniqueFileList = New ArrayList
        mUniqueFolderList = New ArrayList
        mFullFolderFileList = New ArrayList
        mFullPathList = New ArrayList

        If VbPathList.PathList Is Nothing Then
            RecursiveScan(Root)
        Else
            mFullPathList = VbPathList.PathList
        End If

        ProcessPaths()

        mUniqueFileList.Sort()
        mUniqueFolderList.Sort()

        SaveFullPathList()

        RaiseEvent ScanDoneEvent()

    End Sub

End Class
