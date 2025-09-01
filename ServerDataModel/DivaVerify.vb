Public Class DivaVerify

    Private mSourcePath As String
    Public ReadOnly Property SourcePath() As String
        Get
            Return mSourcePath
        End Get
    End Property
    Public Sub New(root As String)

        mSourcePath = root

    End Sub

    Private mDistinationPath = Nothing
    Public Property DistinationPath() As String
        Get
            Return mDistinationPath
        End Get
        Set(ByVal value As String)
            mDistinationPath = value
        End Set
    End Property

    Private mReadyFlag As Boolean
    Public ReadOnly Property ReadyFlag() As Boolean
        Get
            Return mDistinationPath IsNot Nothing
        End Get
    End Property

    Private Shared mScanThread As Threading.Thread
    Public ReadOnly Property ScanThread As Threading.Thread
        Get
            Return mScanThread
        End Get
    End Property

    Public Event ScanDoneEvent(cnt As Integer)
    Public Event ScanFullSpecFoundEvent(path As String)

    Private mDistinationFiles As List(Of String)
    Public ReadOnly Property DistinationFiles() As List(Of String)
        Get
            Return mDistinationFiles
        End Get
    End Property

    Private mMissingFiles As List(Of String)
    Public ReadOnly Property MissingFiles() As List(Of String)
        Get
            Return mMissingFiles
        End Get
    End Property
    Private Sub VerifyProcess()

        mDistinationFiles = New List(Of String)
        mMissingFiles = New List(Of String)
        For Each item In System.IO.Directory.GetFiles(SourcePath)
            Dim name = System.IO.Path.GetFileName(item)
            Dim target = System.IO.Path.Combine(DistinationPath, name)
            If System.IO.File.Exists(target) Then
                mDistinationFiles.Add(target)
            Else
                mMissingFiles.Add(target)
            End If
        Next

    End Sub

    Public Sub LaunchVerifyThread()

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf VerifyProcess))
        mScanThread.Name = "Software Logging"

        ' dgp rev 10/19/09 Reinsert the event handler
        '        AddHandler objPVW.ExitedEvent, AddressOf ProcessDone

        mScanThread.Start()

    End Sub

End Class
