Public Class FcsServerUserRunScan

    Private mScanRootList As ArrayList
    Public ReadOnly Property ScanRootList() As ArrayList
        Get
            Return mScanRootList
        End Get
    End Property

    Public Sub New(roots As ArrayList)

        mScanRootList = roots

    End Sub

    Public Event RunScanEvent(txt As String)
    Public Event RunScanDoneEvent(cnt As Integer)

    Private mScanThread As Threading.Thread
    Public ReadOnly Property ScanThread() As Threading.Thread
        Get
            Return mScanThread
        End Get
    End Property

    Private mFullScanRunSpecList As List(Of String)
    Public Property FullScanRunSpecList() As List(Of String)
        Get
            Return mFullScanRunSpecList
        End Get
        Set(ByVal value As List(Of String))
            mFullScanRunSpecList = value
        End Set
    End Property

    Private mScannedFlag As Boolean = False
    Public ReadOnly Property ScannedFlag() As Boolean
        Get
            Return mScannedFlag
        End Get
    End Property

    Private Sub UserRunScan()

        FullScanRunSpecList() = New List(Of String)
        '        mFcsUserRunListDateSort = New List(Of FcsUserRunInfo)
        For Each path In ScanRootList
            Try
                If (System.IO.Directory.Exists(path)) Then
                    For Each run In System.IO.Directory.GetDirectories(path)
                        ' dgp rev 2020/1/13 skip empty runs
                        If Not System.IO.Directory.GetFiles(run).Count = 0 Then
                            Try
                                FullScanRunSpecList.Add(run)
                                RaiseEvent RunScanEvent(run)
                            Catch ex As Exception
                            End Try
                        End If
                    Next
                End If
            Catch ex As Exception
            End Try
        Next
        mScannedFlag = True

        ' dgp rev 2020/1/13
        RaiseEvent RunScanDoneEvent(FullScanRunSpecList.Count)

    End Sub

    Public Sub UserRunScanLaunch()

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf UserRunScan))
        mScanThread.Name = "Start Scan"

        mScanThread.Start()

    End Sub

End Class
