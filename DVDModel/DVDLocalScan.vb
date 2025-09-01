Public Class DVDLocalScan

    Private DivaScanThread As Threading.Thread
    ' dgp rev 8/31/2010 
    Public Sub LaunchScanDivaThread()

        If ScanAllFlag Then
            DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanDivaAllThread))
        Else
            DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanDivaRootThread))
        End If
        DivaScanThread.Name = "Diva Scanner"
        DivaScanThread.Start()

    End Sub

    Private mFullScanPathList As List(Of String)
    Public Property FullScanPathList() As List(Of String)
        Get
            Return mFullScanPathList
        End Get
        Set(ByVal value As List(Of String))
            mFullScanPathList = value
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


    Public Event DivaPathFoundEvent(path As String)
    Public Event DivaPathScanEvent(path As String)
    Public Event DivaScanDoneEvent(flag As Boolean)

    Private Sub RecursiveScanTree(path As String)

        Try
            RaiseEvent DivaPathScanEvent(path)
            If AbortScanFlag Then Exit Sub
            If Not System.IO.Directory.Exists(path) Then Exit Sub
            If System.IO.Directory.GetDirectories(path).Count = 0 Then
                If Not System.IO.Directory.GetFiles(path, "*.xml").Count = 0 Then
                    If Not System.IO.Directory.GetFiles(path, "*.fcs").Count = 0 Then
                        mFullScanPathList.Add(path)
                        RaiseEvent DivaPathFoundEvent(path)
                    End If
                Else
                    If System.IO.Directory.GetFiles(path).Count = 0 Then
                        System.IO.Directory.Delete(path)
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

    Private mSourceRoot As String = DVDLocalConfig.LocalDivaRoot
    Public Property SourceRoot() As String
        Get
            Return mSourceRoot
        End Get
        Set(ByVal value As String)
            mSourceRoot = value
        End Set
    End Property

    Private mScanAllFlag As Boolean = False
    Public Property ScanAllFlag() As Boolean
        Get
            Return mScanAllFlag
        End Get
        Set(ByVal value As Boolean)
            mScanAllFlag = value
        End Set
    End Property

    Private mAllFixedDrives As List(Of String)
    Public Property AllFixedDrives() As List(Of String)
        Get
            Return mAllFixedDrives
        End Get
        Set(ByVal value As List(Of String))
            mAllFixedDrives = value
        End Set
    End Property

    Public Sub ScanDivaAllThread()

        AbortScanFlag = False
        mFullScanPathList = New List(Of String)
        For Each item In AllFixedDrives
            RecursiveScanTree(item)
        Next

        RaiseEvent DivaScanDoneEvent(Not mFullScanPathList.Count = 0)

    End Sub

    Private mSourceRootList = Nothing
    Public Property SourceRootList() As List(Of String)
        Get
            If mSourceRootList Is Nothing Then
                mSourceRootList = New List(Of String)
                mSourceRootList.add(SourceRoot)
            End If
            Return mSourceRootList
        End Get
        Set(ByVal value As List(Of String))
            mSourceRootList = value
        End Set
    End Property

    Public Sub ScanDivaRootThread()

        AbortScanFlag = False
        mFullScanPathList = New List(Of String)

        For Each root In SourceRootList
            RecursiveScanTree(root)
        Next

        RaiseEvent DivaScanDoneEvent(Not mFullScanPathList.Count = 0)

    End Sub

End Class
