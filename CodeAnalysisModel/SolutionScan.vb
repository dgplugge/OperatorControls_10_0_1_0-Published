Imports CodeAnalysisDatabase

Public Class SolutionScan

    Private mSolutionsRoot As String
    Public Property SolutionsRoot() As String
        Get
            Return mSolutionsRoot
        End Get
        Set(ByVal value As String)
            mSolutionsRoot = value
        End Set
    End Property

    Private mScanThread As Threading.Thread
    Public ReadOnly Property ScanThread() As Threading.Thread
        Get
            Return mScanThread
        End Get
    End Property

    Public Event ScanSolutionDone()
    Public Event ScanSolutionEvent(path As String)

    Private mAbortScan As Boolean = False
    Public Property AbortScan() As Boolean
        Get
            Return mAbortScan
        End Get
        Set(ByVal value As Boolean)
            mAbortScan = value
        End Set
    End Property

    Public Sub LaunchSolutionScan()

        AbortScan = False

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanSolutionThread))
        mScanThread.Name = "StartBackup"

        mScanThread.Start()


    End Sub

    Private mSolutionInfoList As List(Of SolutionInfo)
    Public Property SolutionInfoList() As List(Of SolutionInfo)
        Get
            Return mSolutionInfoList
        End Get
        Set(ByVal value As List(Of SolutionInfo))
            mSolutionInfoList = value
        End Set
    End Property

    Private Sub RecursiveScanTree(path As String)

        If AbortScan Then Exit Sub
        RaiseEvent ScanSolutionEvent(path)

        ' if solution folder then add and stop going on this branch
        If Not System.IO.Directory.GetFiles(path, "*.sln").Count = 0 Then
            mSolutionInfoList.Add(New SolutionInfo(path))
        Else
            ' continue recursion
            If Not System.IO.Directory.GetDirectories(path).Count = 0 Then
                For Each item In System.IO.Directory.GetDirectories(path)
                    RecursiveScanTree(item)
                Next
            End If
        End If

    End Sub


    Private Sub ScanSolutionThread()

        mSolutionInfoList = New List(Of SolutionInfo)

        RecursiveScanTree(SolutionsRoot)

        mSolutionInfoList = (From row In mSolutionInfoList Order By row.SolutionLastWrite Descending).ToList

        RaiseEvent ScanSolutionDone()

    End Sub

    Public Sub New(root As String)

        mSolutionsRoot = root

    End Sub

End Class
