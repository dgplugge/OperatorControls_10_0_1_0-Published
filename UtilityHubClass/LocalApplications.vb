Public Class LocalApplications

    Private mApplicationRoot As String = "M:\MyCode"
    Public ReadOnly Property ApplicationRoot() As String
        Get
            Return mApplicationRoot
        End Get
    End Property

    Private mWildName As String
    Public Property WildName() As String
        Get
            Return mWildName
        End Get
        Set(ByVal value As String)
            mWildResults = Nothing
            mWildName = value
        End Set
    End Property

    Private Sub FilterWild()

        mWildResults = New ArrayList
        mWildDates = New ArrayList
        For idx = 0 To FullAppList.Count - 1
            If AppNameList(idx).ToString.ToLower.Contains(WildName.ToLower) Then
                mWildResults.add(FullAppList(idx))
                mWildDates.add(AppDateList(idx))
            End If
        Next

    End Sub

    Private mWildDates = Nothing
    Public ReadOnly Property WildDates() As ArrayList
        Get
            If mWildDates Is Nothing Then FilterWild()
            Return mWildDates
        End Get
    End Property

    Public ReadOnly Property WildResultsFilter(cnt As Integer) As ArrayList
        Get
            Dim list = New ArrayList
            For Each item In WildResults
                Dim newitem = item
                For idx = 0 To cnt - 1
                    newitem = System.IO.Path.GetDirectoryName(newitem)
                Next
                list.Add(newitem)
            Next
            Return list
        End Get
    End Property

    Private mWildResults = Nothing
    Public ReadOnly Property WildResults() As ArrayList
        Get
            If mWildResults Is Nothing Then FilterWild()
            Return mWildResults
        End Get
    End Property

    Private Sub RecursiveScan(path As String)

        If System.IO.Directory.Exists(path) Then
            For Each fold In System.IO.Directory.GetDirectories(path, "Application Files", IO.SearchOption.AllDirectories)
                For Each item In System.IO.Directory.GetDirectories(fold)
                    mFullAppList.add(item)
                    mAppNameList.add(System.IO.Path.GetFileNameWithoutExtension(item))
                Next
            Next
        End If

    End Sub

    Public Event RootScanEvent(pos As Integer, total As Integer)
    Public Event RootScanDoneEvent()

    Private ProcessThread As Threading.Thread

    Public Sub LaunchLocalScan()

        ProcessThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanLocals))
        ProcessThread.Name = "FileScan"
        ProcessThread.Start()

    End Sub

    Private Sub ScanLocals()

        mFullAppList = New ArrayList
        mAppNameList = New ArrayList
        mAppDateList = New ArrayList

        If System.IO.Directory.Exists(ApplicationRoot) Then

            Dim SubList As ArrayList = New ArrayList
            For Each fold In System.IO.Directory.GetDirectories(ApplicationRoot)
                For Each item In System.IO.Directory.GetDirectories(fold)
                    SubList.Add(item)
                Next
            Next

            Dim total = SubList.Count
            Dim pos = 0

            For Each sub1 In System.IO.Directory.GetDirectories(ApplicationRoot)
                For Each sub2 In System.IO.Directory.GetDirectories(sub1)
                    pos += 1
                    RaiseEvent RootScanEvent(pos, total)
                    For Each fold In System.IO.Directory.GetDirectories(sub2, "Application Files", IO.SearchOption.AllDirectories)
                        For Each item In System.IO.Directory.GetDirectories(fold)
                            mFullAppList.add(item)
                            mAppNameList.add(System.IO.Path.GetFileNameWithoutExtension(item))
                            Dim dat
                            If System.IO.Directory.GetFiles(item, "*.manifest").Count = 0 Then
                                dat = System.IO.Directory.GetLastWriteTime(item)
                            Else
                                Dim file = System.IO.Directory.GetFiles(item, "*.manifest")
                                dat = System.IO.File.GetLastWriteTime(file(0))
                            End If
                            mAppDateList.add(dat)
                        Next
                    Next
                Next
            Next

        End If
        RaiseEvent RootScanDoneEvent()

    End Sub

    Private mAppDateList = Nothing
    Public ReadOnly Property AppDateList() As ArrayList
        Get
            If mAppDateList Is Nothing Then ScanLocals()
            Return mAppDateList
        End Get
    End Property

    Private mAppNameList = Nothing
    Public ReadOnly Property AppNameList() As ArrayList
        Get
            If mAppNameList Is Nothing Then ScanLocals()
            Return mAppNameList
        End Get
    End Property

    Private mFullAppList = Nothing
    Public ReadOnly Property FullAppList() As ArrayList
        Get
            If mFullAppList Is Nothing Then ScanLocals()
            Return mFullAppList
        End Get
    End Property

End Class
