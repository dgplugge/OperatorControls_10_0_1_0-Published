Imports System.Threading

Public Class DivaArchiveThread

    Private mArchivePathList As List(Of String)
    Public ReadOnly Property ArchivePathList() As List(Of String)
        Get
            Return mArchivePathList
        End Get
    End Property

    ' xyzzy 
    Public Sub New(lst As List(Of String))

        mArchivePathList = lst

    End Sub

    Public Event ArchiveStartEvent(cnt As Integer)
    Public Event ArchiveLoopStartEvent(cnt As Integer)
    Public Event ArchiveDoneEvent(stts As Boolean)
    Public Event ArchiveCopyEvent(cnt As Integer)

    Private mArchiveThread As Thread
    Public Property ArchiveThread() As Thread
        Get
            Return mArchiveThread
        End Get
        Set(ByVal value As Thread)
            mArchiveThread = value
        End Set
    End Property
    Public Sub LaunchArchiveThread()

        mArchiveThread = New Thread(New ThreadStart(AddressOf ArchiveHandler))
        mArchiveThread.Name = "ScanShares"
        mArchiveThread.Start()

    End Sub

    Private mDivaServerTransfer As DivaLocalToServerTransfer
    Public Property DivaServerTransfer() As DivaLocalToServerTransfer
        Get
            Return mDivaServerTransfer
        End Get
        Set(ByVal value As DivaLocalToServerTransfer)
            mDivaServerTransfer = value
        End Set
    End Property

    Private Sub ArchiveHandler()

        'mAllArchivesSuccessList = New ArrayList
        'mServerArchivedPathList = New ArrayList
        'mLocalArchivedPathList = New ArrayList
        'Dim attempts = 0
        'Dim success = 0

        'For Each localpath In ArchivePathList

        '    attempts += 1
        '    DivaServerTransfer = New DivaLocalToServerTransfer(New DivaLibrary.DivaExper(localpath))
        '    DivaServerTransfer.TransExper.CurrentServerUploadRoot = DivaArchiveLocation.CurrentDivaArchiveRoot
        '    DivaArchiveView.TransferMax = DivaServerTransfer.TransExper.AllFileCount

        '    DivaArchiveView.Form.ReflectArchiveBegin(DivaArchiveView.TransferMax)
        '    DivaArchiveView.TransferCount = 0
        '    If (DivaServerTransfer.ArchiveExper()) Then
        '        DivaServerTransfer.TransExper.MoveExper()
        '        mAllArchivesSuccessList.Add(True)
        '        mLocalArchivedPathList.Add(DivaArchiveView.PathList(idx))
        '        mServerArchivedPathList.Add(DivaServerTransfer.TransExper.CurrentFullServerUploadTarget)
        '        success += 1
        '    Else
        '        mAllArchivesSuccessList.Add(False)
        '    End If

        'Next

        'MsgBox(String.Format("{0} out of {1} successful", success, attempts), MsgBoxStyle.Information)
        'RaiseEvent ArchiveDoneEvent(True)



    End Sub

End Class
