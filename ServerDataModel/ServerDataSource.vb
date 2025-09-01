Public Class ServerDataSource

    Private mSourceRoot As String
    Public ReadOnly Property SourceRoot() As String
        Get
            Return mSourceRoot
        End Get
    End Property
    Public Sub New(root As String)

        mSourceRoot = root

    End Sub

    Private Shared mScanThread As Threading.Thread
    Public ReadOnly Property ScanThread As Threading.Thread
        Get
            Return mScanThread
        End Get
    End Property

    Public Sub LaunchDivaScan()

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf FullRootScanThread))
        mScanThread.Name = "Software Logging"

        ' dgp rev 10/19/09 Reinsert the event handler
        '        AddHandler objPVW.ExitedEvent, AddressOf ProcessDone

        mScanThread.Start()

    End Sub

    Private mDivaPathList As List(Of String)
    Public Property DivaPathList() As List(Of String)
        Get
            Return mDivaPathList
        End Get
        Set(ByVal value As List(Of String))
            mDivaPathList = value
        End Set
    End Property

    Public Event ScanDoneEvent(cnt As Integer)
    Public Event ScanFullSpecFoundEvent(path As String)
    Private Sub DivaRecursiveScan(path As String)

        If System.IO.Directory.Exists(path) Then
            If Not System.IO.Directory.GetDirectories(path).Count = 0 Then
                For Each item In System.IO.Directory.GetDirectories(path)
                    DivaRecursiveScan(item)
                Next
            End If

            If Not System.IO.Directory.GetFiles(path, "*.xml").Count = 0 And Not System.IO.Directory.GetFiles(path, "*.fcs").Count = 0 Then
                RaiseEvent ScanFullSpecFoundEvent(path)
                mDivaPathList.Add(path)

            End If
        End If

    End Sub

    Private Sub FullRootScanThread()

        mDivaPathList = New List(Of String)
        DivaRecursiveScan(SourceRoot)
        RaiseEvent ScanDoneEvent(DivaPathList.Count)

    End Sub

End Class
