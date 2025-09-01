Public Class ServerFcsRunStorage

    Private mSearchRoot As String
    Public ReadOnly Property SearchRoot() As String
        Get
            Return mSearchRoot
        End Get
    End Property

    Public Sub New()

    End Sub

    Public Sub New(root As String)

        mSearchRoot = root

    End Sub

    Public Event ScanDoneEvent(cnt As Integer)
    Public Event CurrentScanEvent(path As String)
    Public Event FcsXmlFoundEvent(path As String)

    Public Sub TriggerCurrentScanEvent(path As String)

        RaiseEvent CurrentScanEvent(path)

    End Sub

    Private mNewlyScannedFcsRunPathList As List(Of String) = New List(Of String)
    Public Property NewlyScannedFcsRunPathList() As List(Of String)
        Get
            Return mNewlyScannedFcsRunPathList
        End Get
        Set(ByVal value As List(Of String))
            mNewlyScannedFcsRunPathList = value
        End Set
    End Property

    Private mAbortScanFlag As Boolean = False
    Public Property AbortScanFlag() As Boolean
        Get
            Return mAbortScanFlag
        End Get
        Set(ByVal value As Boolean)
            mAbortScanFlag = value
        End Set
    End Property

    Private Sub RecursiveScanTree(path As String)

        If path = "D:\All Projects" Then Exit Sub
        If AbortScanFlag Then Exit Sub
            RaiseEvent CurrentScanEvent(path)
        Try
            If System.IO.Directory.GetDirectories(path).Count = 0 Then
                If Not System.IO.Directory.GetFiles(path, "*.fcs").Count = 0 Then
                    If System.IO.Directory.GetFiles(path, "*.xml").Count = 0 Then
                        mNewlyScannedFcsRunPathList.Add(path)
                        RaiseEvent FcsXmlFoundEvent(path)
                    End If
                End If
            Else
                For Each item In System.IO.Directory.GetDirectories(path)
                    RecursiveScanTree(item)
                Next
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private FcsScanThread As Threading.Thread
    ' dgp rev 8/31/2010 
    Public Sub LaunchFcsScanPathOnly()

        FcsScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanFcsPathOnlyThread))
        FcsScanThread.Name = "Fcs Scanner"
        FcsScanThread.Start()

    End Sub

    Private Sub ScanFcsPathOnlyThread()

        AbortScanFlag = False
        mNewlyScannedFcsRunPathList = New List(Of String)
        RecursiveScanTree(SearchRoot)
        RaiseEvent ScanDoneEvent(mNewlyScannedFcsRunPathList.Count)

    End Sub

End Class
