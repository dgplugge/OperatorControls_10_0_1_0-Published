Public Class UNCDivaScan

    Private mSearchRoot As String
    Public ReadOnly Property SearchRoot() As String
        Get
            Return mSearchRoot
        End Get
    End Property

    Public Sub New(root As String)

        mSearchRoot = root

    End Sub

    Public Event ScanDoneEvent(cnt As Integer)
    Public Event CurrentScanEvent(path As String)
    Public Event FcsXmlFoundEvent(path As String)

    Public Sub TriggerCurrentScanEvent(path As String)

        RaiseEvent CurrentScanEvent(path)

    End Sub

    Private mDivaPathOnlyList As List(Of UNCDivaInfo)
    Public Property DivaPathOnlyList() As List(Of UNCDivaInfo)
        Get
            Return mDivaPathOnlyList
        End Get
        Set(ByVal value As List(Of UNCDivaInfo))
            mDivaPathOnlyList = value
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

        If AbortScanFlag Then Exit Sub
        RaiseEvent CurrentScanEvent(path)
        Try
            If System.IO.Directory.GetDirectories(path).Count = 0 Then
                If Not System.IO.Directory.GetFiles(path, "*.xml").Count = 0 Then
                    If Not System.IO.Directory.GetFiles(path, "*.fcs").Count = 0 Then
                        mDivaPathOnlyList.Add(New UNCDivaInfo(path))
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

    Private DivaScanThread As Threading.Thread
    ' dgp rev 8/31/2010 
    Public Sub LaunchDivaScanPathOnly()

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanDivaPathOnlyThread))
        DivaScanThread.Name = "Diva Scanner"
        DivaScanThread.Start()

    End Sub

    Private Sub ScanDivaPathOnlyThread()

        mDivaPathOnlyList = New List(Of UNCDivaInfo)

        '        RecursiveScanTree(SearchRoot)

        Dim diva = "Diva Experiments"
        Dim skipflag = True
        'For Each user In System.IO.Directory.GetDirectories(SearchRoot)
        '    'If skipflag Then
        '    '    If user.ToLower.Contains("bandolajm") Then skipflag = False
        '    'Else
        '    '    For Each diva In System.IO.Directory.GetDirectories(user, "Diva Experiments")
        RecursiveScanTree(SearchRoot)
        '    '    Next
        '    '    '                If Not user.ToLower.Contains("fcs") Then RecursiveScanTree(user)
        '    'End If

        'Next

        RaiseEvent ScanDoneEvent(mDivaPathOnlyList.Count)

    End Sub


End Class
