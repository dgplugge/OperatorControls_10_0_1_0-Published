Public Class FcsSingleRun

    Private mFullRunName As String
    Public ReadOnly Property FullRunName() As String
        Get
            Return mFullRunName
        End Get
    End Property

    Public Sub New(name As String)

        mFullRunName = name

    End Sub

    Public Event ScanStatusEvent(file As String)
    Public Event ScanFoundEvent(file As String)
    Public Event ScanDoneEvent()
    Public Event ScanStartEvent()

    Private mScanThread As Threading.Thread
    Public ReadOnly Property ScanThread() As Threading.Thread
        Get
            Return mScanThread
        End Get
    End Property
    ' 
    Public Sub LaunchFcsRunScanThread()

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf FcsRunScan))
        mScanThread.Name = "StartBackup"
        mScanThread.Start()

    End Sub

    Private Sub FcsRunScan()

        mSingleRunList = New ArrayList
        RaiseEvent ScanStartEvent()
        For Each root In FcsRunConfigModel.FcsRunConfig.ServerFcsRunList
            For Each user In System.IO.Directory.GetDirectories(root)
                Dim test = System.IO.Path.Combine(user, FullRunName)
                RaiseEvent ScanStatusEvent(test)
                If System.IO.Directory.Exists(test) Then
                    mSingleRunList.Add(test)
                    RaiseEvent ScanFoundEvent(test)
                End If
            Next
        Next
        RaiseEvent ScanDoneEvent()

    End Sub

    Private mSingleRunList As ArrayList = New ArrayList
    Public ReadOnly Property SingleRunList() As ArrayList
        Get
            Return mSingleRunList
        End Get
    End Property

End Class
