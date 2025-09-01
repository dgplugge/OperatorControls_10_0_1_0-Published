Public Class IsilonTransferQueueList

    Private mSourceDivaExperInfo As DivaExperModel.DivaExperInfo
    Public ReadOnly Property SourceDivaExperInfo() As DivaExperModel.DivaExperInfo
        Get
            Return mSourceDivaExperInfo
        End Get
    End Property

    'Private mTargetDivaExperInfo As DivaExperModel.DivaExperInfo
    'Public ReadOnly Property TargetDivaExperInfo() As DivaExperModel.DivaExperInfo
    '    Get
    '        Return mTargetDivaExperInfo
    '    End Get
    'End Property

    Private mSourcePathList As List(Of String)
    Public ReadOnly Property SourcePathList() As List(Of String)
        Get
            Return mSourcePathList
        End Get
    End Property
    Private Sub FillSourceInfoList()

        mSourceDivaExperInfoList = New List(Of DivaExperModel.DivaExperInfo)
        For Each item In SourcePathList
            Dim tmp = New DivaExperModel.DivaExperInfo(item)
            If tmp.Valid Then
                mSourceDivaExperInfoList.add(tmp)
            End If
        Next

    End Sub

    Private mSourceDivaExperInfoList = Nothing
    Public ReadOnly Property SourceDivaExperInfoList() As List(Of DivaExperModel.DivaExperInfo)
        Get
            If mSourceDivaExperInfoList Is Nothing Then FillSourceInfoList()
            Return mSourceDivaExperInfoList
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mSourcePathList = lst

    End Sub

    Private ProcessThread As Threading.Thread
    Public Event ProcessFileEvent(path As String)
    Public Event ProcessPathEvent(path As String)
    Public Event ProcessDone(cnt As Integer)
    Public Event ProcessDoneSingle(cnt As Integer)
    Public Sub LaunchQueueProcess()

        ProcessThread = New Threading.Thread(New Threading.ThreadStart(AddressOf QueueProcess))
        ProcessThread.Name = "Diva Transfer"
        ProcessThread.Start()

    End Sub

    Private mIsilonRoot As String = "\\ncifs-eib-p.nci.nih.gov\Group04\EIB\NCIEIBFlowlabRoot\GlobalUserRoot\Users"
    Public ReadOnly Property IsilonRoot() As String
        Get
            Return mIsilonRoot
        End Get
    End Property

    Private mIsilonTargetPath = Nothing
    Public ReadOnly Property IsilonTargetPath() As String
        Get
            '            If mIsilonTargetPath Is Nothing Then
            mIsilonTargetPath = System.IO.Path.Combine(IsilonRoot, SourceDivaExperInfo.NciUser)
                mIsilonTargetPath = System.IO.Path.Combine(mIsilonTargetPath, "Diva Experiments")
                Dim uniquepath = String.Format("{0}_{1}_{2}_{3}_{4}", SourceDivaExperInfo.SerialNumber, SourceDivaExperInfo.DateNameFormat, SourceDivaExperInfo.TimeNameFormat, SourceDivaExperInfo.NciUser, SourceDivaExperInfo.Rxxxxx)
                mIsilonTargetPath = System.IO.Path.Combine(mIsilonTargetPath, uniquepath)
                mIsilonTargetPath = System.IO.Path.Combine(mIsilonTargetPath, SourceDivaExperInfo.User)
            '            End If
            Return mIsilonTargetPath
        End Get
    End Property

    Private mStartTime As DateTime
    Private mStopTime As DateTime
    Private mDuration As Integer

    Private mIsilonTransferQueue As DBTableClasses.IsilonTransferQueue
    Public Property IsilonTransferQueue() As DBTableClasses.IsilonTransferQueue
        Get
            Return mIsilonTransferQueue
        End Get
        Set(ByVal value As DBTableClasses.IsilonTransferQueue)
            mIsilonTransferQueue = value
        End Set
    End Property

    Private mIsilonTransferLogTableAdapter As IsilonTransferDataSetTableAdapters.IsilonTransferQueueTableAdapter
    Public Property IsilonTransferQueueTableAdapter() As IsilonTransferDataSetTableAdapters.IsilonTransferQueueTableAdapter
        Get
            Return mIsilonTransferLogTableAdapter
        End Get
        Set(ByVal value As IsilonTransferDataSetTableAdapters.IsilonTransferQueueTableAdapter)
            mIsilonTransferLogTableAdapter = value
        End Set
    End Property

    Private Function IsilonLog() As Boolean

        IsilonLog = False
        Try
            IsilonTransferQueue = New DBTableClasses.IsilonTransferQueue(SourceDivaExperInfo.Checksum, SourceDivaExperInfo.NciUser,
                                SourceDivaExperInfo.Rxxxxx,
                                SourceDivaExperInfo.SerialNumber,
                                SourceDivaExperInfo.DivaDate,
                                SourceDivaExperInfo.DateYYYYMMDD,
                                SourceDivaExperInfo.ExperDiskSpace,
                                SourceDivaExperInfo.LocalPath,
                                IsilonTargetPath)

            IsilonTransferQueueTableAdapter = New IsilonTransferDataSetTableAdapters.IsilonTransferQueueTableAdapter

            IsilonTransferQueueTableAdapter.Insert(IsilonTransferQueue.Checksum, IsilonTransferQueue.NihUser,
                                               IsilonTransferQueue.Rxxxxx,
                                               IsilonTransferQueue.Machine, IsilonTransferQueue.ExperDate,
                                               IsilonTransferQueue.YYYYMMDD, IsilonTransferQueue.ExperSize,
                                               IsilonTransferQueue.SourcePath, IsilonTransferQueue.TargetPath)
            IsilonLog = True
        Catch ex As Exception

        End Try

    End Function

    Private mSuccessfulTranser As Boolean
    Public ReadOnly Property SuccessfulTransfer() As Boolean
        Get
            Return mSuccessfulTranser
        End Get
    End Property

    Private mTranserLog As New List(Of String)
    Public ReadOnly Property TranserLog() As List(Of String)
        Get
            Return mTranserLog
        End Get
    End Property

    Private Sub QueueProcess()

        mSuccessfulTranser = False
        For Each item In SourceDivaExperInfoList
            mStartTime = Now
            mSourceDivaExperInfo = item
            mIsilonTargetPath = Nothing
            RaiseEvent ProcessPathEvent(item.LocalPath)
            '            If IsilonCreateAndTranser() Then
            '            If IsilonValidation() Then
            mStopTime = Now
            mDuration = Math.Round((mStopTime - mStartTime).TotalSeconds, 2)
            If IsilonLog() Then
                mSuccessfulTranser = True
            End If
            '                End If
            '            End If
            RaiseEvent ProcessDoneSingle(System.IO.Directory.GetFiles(item.LocalPath).Count)
        Next
        RaiseEvent ProcessDone(SourceDivaExperInfoList.Count)

    End Sub

End Class
