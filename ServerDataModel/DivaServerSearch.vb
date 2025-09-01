Public Class DivaServerSearch

    Private mSubPath As String
    Public ReadOnly Property SubPath() As String
        Get
            Return mSubPath
        End Get
    End Property

    Public Sub New(path As String)

        mSubPath = path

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

    Private mDivaEmptyPathList As List(Of String)
    Public Property DivaEmptyPathList() As List(Of String)
        Get
            Return mDivaEmptyPathList
        End Get
        Set(ByVal value As List(Of String))
            mDivaEmptyPathList = value
        End Set
    End Property

    Public Event ScanDoneEvent(cnt As Integer)
    Public Event ScanFullSpecFoundEvent(path As String)
    Public Event ScanFullSpecFoundEmptyEvent(path As String)
    Private Sub DivaSubScan(path As String)

        For Each root In DivaExperConfigModel.DivaExperConfig.ServerDivaExperList
            Dim test = System.IO.Path.Combine(root, path)
            If System.IO.Directory.Exists(test) Then
                If System.IO.Directory.GetFiles(test).Count = 0 Then
                    RaiseEvent ScanFullSpecFoundEmptyEvent(test)
                    mDivaEmptyPathList.Add(test)
                Else
                    RaiseEvent ScanFullSpecFoundEvent(test)
                    mDivaPathList.Add(test)
                End If
            End If
        Next

    End Sub

    Private Sub FullRootScanThread()

        mDivaPathList = New List(Of String)
        mDivaEmptyPathList = New List(Of String)
        DivaSubScan(SubPath)
        RaiseEvent ScanDoneEvent(DivaPathList.Count)

    End Sub



End Class
