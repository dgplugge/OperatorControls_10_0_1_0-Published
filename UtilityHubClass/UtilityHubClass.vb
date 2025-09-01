Public Class UtilityHubClass

    Private mSubSearchRoot As String = "M:\MyCode"
    Public Property SubSearchRoot() As String
        Get
            Return mSubSearchRoot
        End Get
        Set(ByVal value As String)
            mSubSearchRoot = value
        End Set
    End Property

    Private mFileSearchRoot As String = "M:\MyCode"
    Public Property FileSearchRoot() As String
        Get
            Return mFileSearchRoot
        End Get
        Set(ByVal value As String)
            mFileSearchRoot = value
        End Set
    End Property

    Private mProcessThread As Threading.Thread
    Public Property ProcessThread() As Threading.Thread
        Get
            Return mProcessThread
        End Get
        Set(ByVal value As Threading.Thread)
            mProcessThread = value
        End Set
    End Property

    Private mSearchText As String
    Public Property SearchText() As String
        Get
            Return mSearchText
        End Get
        Set(ByVal value As String)
            mSearchText = value
        End Set
    End Property

    Private mSearchResults As ArrayList
    Public Property SearchResults() As ArrayList
        Get
            Return mSearchResults
        End Get
        Set(ByVal value As ArrayList)
            mSearchResults = value
        End Set
    End Property


    Private Sub SubScanThread()

        SearchResults = New ArrayList
        RecursiveScan(SubSearchRoot)
        RaiseEvent SubScanThreadDone()

    End Sub

    Private Sub FileScanThread()

        WildFileResults = New ArrayList
        FileModeDateHash = New Hashtable
        RecursiveFileScan(FileSearchRoot)
        RaiseEvent FileScanThreadDone()

    End Sub

    Public Event SubScanStatusEvent()
    Public Event SubScanFoundEvent(path As String)
    Public Event FileScanStatusEvent()
    Public Event FileScanFoundEvent(path As String)

    Private mWildFileText As String
    Public Property WildFileText() As String
        Get
            Return mWildFileText
        End Get
        Set(ByVal value As String)
            mWildFileText = value
        End Set
    End Property

    Private mWildFileResults As ArrayList
    Public Property WildFileResults() As ArrayList
        Get
            Return mWildFileResults
        End Get
        Set(ByVal value As ArrayList)
            mWildFileResults = value
        End Set
    End Property

    Private Sub RecursiveFileScan(path As String)

        Try
            If System.IO.Directory.Exists(path) Then
                If Not System.IO.Directory.GetDirectories(path).Count = 0 Then
                    For Each item In System.IO.Directory.GetDirectories(path)
                        RaiseEvent FileScanStatusEvent()
                        RecursiveFileScan(item)
                    Next
                End If

                If Not System.IO.Directory.GetFiles(path, WildFileText).Length = 0 Then
                    For Each item In System.IO.Directory.GetFiles(path, WildFileText)
                        Dim moddate = System.IO.File.GetLastWriteTime(item)
                        If Not FileModeDateHash.ContainsKey(moddate) Then
                            FileModeDateHash.Add(moddate, item)
                            RaiseEvent FileScanFoundEvent(item)
                            WildFileResults.Add(item)
                        End If
                    Next
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private mFileModDateHash As Hashtable
    Public Property FileModeDateHash() As Hashtable
        Get
            Return mFileModDateHash
        End Get
        Set(ByVal value As Hashtable)
            mFileModDateHash = value
        End Set
    End Property

    Private Sub RecursiveScan(path As String)

        If System.IO.Directory.Exists(path) Then
            If Not System.IO.Directory.GetDirectories(path).Count = 0 Then
                For Each item In System.IO.Directory.GetDirectories(path)
                    RaiseEvent SubScanStatusEvent()
                    RecursiveScan(item)
                Next
            End If
            If System.IO.Path.GetFileNameWithoutExtension(path).ToLower.Contains(SearchText.ToLower) Then
                RaiseEvent SubScanFoundEvent(path)
                SearchResults.Add(path)
            End If
        End If

    End Sub

    Public Event SubScanThreadDone()
    Public Event FileScanThreadDone()

    Public Sub LaunchFileScanThread()

        ProcessThread = New Threading.Thread(New Threading.ThreadStart(AddressOf FileScanThread))
        ProcessThread.Name = "FileScan"

        AddHandler FileScanThreadDone, AddressOf FileScanThreadDoneHandler

        ProcessThread.Start()

    End Sub

    Public Sub LaunchSubScanThread()

        ProcessThread = New Threading.Thread(New Threading.ThreadStart(AddressOf SubScanThread))
        ProcessThread.Name = "SubScan"

        AddHandler SubScanThreadDone, AddressOf SubScanThreadDoneHandler

        ProcessThread.Start()

    End Sub

    Private Sub SubScanThreadDoneHandler()



    End Sub

    Private Sub FileScanThreadDoneHandler()


    End Sub

End Class
