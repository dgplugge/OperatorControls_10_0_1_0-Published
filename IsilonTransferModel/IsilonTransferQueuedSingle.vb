Public Class IsilonTransferQueuedSingle

    Private mIsilonTransferQueue As DBTableClasses.IsilonTransferQueue
    Public ReadOnly Property IsilonTransferQueue() As DBTableClasses.IsilonTransferQueue
        Get
            Return mIsilonTransferQueue
        End Get
    End Property

    Private mTargetDivaExperInfo As DivaExperModel.DivaExperInfo
    Public ReadOnly Property TargetDivaExperInfo() As DivaExperModel.DivaExperInfo
        Get
            Return mTargetDivaExperInfo
        End Get
    End Property

    Public Sub New()

        RetrieveQueued()

    End Sub

    Public Sub New(queue As DBTableClasses.IsilonTransferQueue)

        mIsilonTransferQueue = queue

    End Sub

    Private ProcessThread As Threading.Thread
    Public Event ProcessFileEvent(path As String)
    Public Event ProcessExperEvent(path As String)
    Public Event ProcessDone(cnt As Integer)
    Public Sub LaunchTransferProcess()

        ProcessThread = New Threading.Thread(New Threading.ThreadStart(AddressOf TransferProcess))
        ProcessThread.Name = "Diva Transfer"
        ProcessThread.Start()

    End Sub

    Private mIsilonRoot As String = "\\ncifs-eib-p.nci.nih.gov\Group04\EIB\NCIEIBFlowlabRoot\GlobalUserRoot\Users"
    Public ReadOnly Property IsilonRoot() As String
        Get
            Return mIsilonRoot
        End Get
    End Property

    Private mStartTime As DateTime
    Private mStopTime As DateTime
    Private mDuration As Integer
    Private Function IsilonCreateAndTranser() As Boolean


        IsilonCreateAndTranser = False
        If HelperClasses.Utility.Create_Tree(IsilonTransferQueue.TargetPath) Then
            mTranserLog.Add(String.Format("Path Created - {0}", IsilonTransferQueue.TargetPath))
            RaiseEvent ProcessFileEvent(String.Format("Transfering ", IsilonTransferQueue.SourcePath))

            For Each fil In System.IO.Directory.GetFiles(IsilonTransferQueue.SourcePath.Trim)
                Dim name = System.IO.Path.GetFileName(fil)
                Dim target = System.IO.Path.Combine(IsilonTransferQueue.TargetPath.Trim, name)
                Try
                    If Not System.IO.File.Exists(target) Then
                        System.IO.File.Copy(fil, target)
                        mTranserLog.Add(String.Format("File Created - {0}", IsilonTransferQueue.TargetPath))
                        RaiseEvent ProcessFileEvent(target)
                    Else
                        RaiseEvent ProcessFileEvent(String.Format("Already exists {0}", target))
                    End If
                    IsilonCreateAndTranser = True
                Catch ex As Exception
                    mTranserLog.Add(ex.ToString)
                End Try
            Next
        End If

    End Function

    Private mQueuedInfo As DBTableClasses.IsilonTransferQueue
    Public Property QueuedInfo() As DBTableClasses.IsilonTransferQueue
        Get
            Return mQueuedInfo
        End Get
        Set(ByVal value As DBTableClasses.IsilonTransferQueue)
            mQueuedInfo = value
        End Set
    End Property

    Private mIsilonTransferQueueTableAdapter As IsilonTransferModel.IsilonTransferDataSetTableAdapters.IsilonTransferQueueTableAdapter
    Public Property IsilonTransferQueueTableAdapter() As IsilonTransferModel.IsilonTransferDataSetTableAdapters.IsilonTransferQueueTableAdapter
        Get
            Return mIsilonTransferQueueTableAdapter
        End Get
        Set(ByVal value As IsilonTransferModel.IsilonTransferDataSetTableAdapters.IsilonTransferQueueTableAdapter)
            mIsilonTransferQueueTableAdapter = value
        End Set
    End Property

    Private mIsilonTransferQueuedList = Nothing
    Public ReadOnly Property IsilonTransferQueuedList() As List(Of DBTableClasses.IsilonTransferQueue)
        Get
            If mIsilonTransferQueuedList Is Nothing Then RetrieveQueued()
            Return mIsilonTransferQueuedList
        End Get
    End Property

    Private Sub RetrieveQueued()

        IsilonTransferQueueTableAdapter = New IsilonTransferDataSetTableAdapters.IsilonTransferQueueTableAdapter
        Dim rows = IsilonTransferQueueTableAdapter.GetData

        mIsilonTransferQueuedList = (From row In rows Select New DBTableClasses.IsilonTransferQueue(
                row.Checksum, row.NihUser, row.Rxxxxx, row.Machine,
                row.ExperDate, row.YYYYMMDD, row.ExperSize,
                row.SourcePath, row.TargetPath)).ToList

    End Sub


    Private Function IsilonValidation() As Boolean

        IsilonValidation = False
        Try
            mTranserLog.Add(String.Format("Validate ", IsilonTransferQueue.TargetPath))
            mTargetDivaExperInfo = New DivaExperModel.DivaExperInfo(IsilonTransferQueue.TargetPath)
            If mTargetDivaExperInfo.Checksum = mIsilonTransferQueue.Checksum Then
                mTranserLog.Add(String.Format("Checksums match ", mTargetDivaExperInfo.Checksum))
                RaiseEvent ProcessFileEvent(String.Format("Checksums match ", mTargetDivaExperInfo.Checksum))
                IsilonValidation = True
            Else
                RaiseEvent ProcessFileEvent(String.Format("Checksum mismatch ", mTargetDivaExperInfo.Checksum))
                mTranserLog.Add(String.Format("Checksums mismatch "))
                mTranserLog.Add(String.Format("Source ", mIsilonTransferQueue.Checksum))
                mTranserLog.Add(String.Format("Target ", mTargetDivaExperInfo.Checksum))
            End If
        Catch ex As Exception

        End Try

    End Function

    Private mIsilonTransferLog As DBTableClasses.IsilonTransferLog
    Public Property IsilonTransferLog() As DBTableClasses.IsilonTransferLog
        Get
            Return mIsilonTransferLog
        End Get
        Set(ByVal value As DBTableClasses.IsilonTransferLog)
            mIsilonTransferLog = value
        End Set
    End Property

    Private mIsilonTransferLogTableAdapter As IsilonTransferDataSetTableAdapters.IsilonTransferLogTableAdapter
    Public ReadOnly Property IsilonTransferLogTableAdapter() As IsilonTransferDataSetTableAdapters.IsilonTransferLogTableAdapter
        Get
            If mIsilonTransferLogTableAdapter Is Nothing Then mIsilonTransferLogTableAdapter = New IsilonTransferDataSetTableAdapters.IsilonTransferLogTableAdapter
            Return mIsilonTransferLogTableAdapter
        End Get
    End Property

    Private mIsilonTransferLogDataSet = Nothing
    Public ReadOnly Property IsilonTransferLogDataSet() As IsilonTransferDataSet.IsilonTransferLogDataTable
        Get
            If mIsilonTransferLogDataSet Is Nothing Then mIsilonTransferLogDataSet = IsilonTransferLogTableAdapter.GetData
            Return mIsilonTransferLogDataSet
        End Get
    End Property

    Private mChecksumList = Nothing
    Public ReadOnly Property ChecksumList() As List(Of String)
        Get
            If mChecksumList Is Nothing Then mChecksumList = (From row In IsilonTransferLogDataSet Select row.TransferChecksum).ToList
            Return mChecksumList
        End Get
    End Property

    Private Function IsilonLog() As Boolean

        IsilonLog = False
        If Not ChecksumList.Contains(TargetDivaExperInfo.Checksum) Then
            Try
                IsilonTransferLog = New DBTableClasses.IsilonTransferLog(TargetDivaExperInfo.LocalPath, mStartTime, mStopTime, mDuration,
                                TargetDivaExperInfo.ExperDiskSpace, TargetDivaExperInfo.Checksum, TargetDivaExperInfo.SerialNumber,
                                TargetDivaExperInfo.NciUser, TargetDivaExperInfo.Rxxxxx, TargetDivaExperInfo.DivaDate)

                '            IsilonTransferLogTableAdapter = New IsilonTransferDataSetTableAdapters.IsilonTransferLogTableAdapter

                IsilonTransferLogTableAdapter.Insert(IsilonTransferLog.IsilonPath, IsilonTransferLog.TransferStart, IsilonTransferLog.TransferStop,
                                               IsilonTransferLog.TransferDuration, IsilonTransferLog.TransferSize, IsilonTransferLog.TransferChecksum, IsilonTransferLog.Machine,
                                               IsilonTransferLog.NciUser, IsilonTransferLog.Rxxxxx, IsilonTransferLog.ExperDate)
                IsilonLog = True
            Catch ex As Exception

            End Try
        Else
            IsilonLog = True
        End If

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

    Private Sub RemoveQueuedExper()

        Try

            IsilonTransferQueueTableAdapter.Delete(IsilonTransferQueue.Checksum, IsilonTransferQueue.NihUser, IsilonTransferQueue.Rxxxxx, IsilonTransferQueue.Machine,
                                               IsilonTransferQueue.ExperDate, IsilonTransferQueue.YYYYMMDD, IsilonTransferQueue.ExperSize,
                                               IsilonTransferQueue.SourcePath, IsilonTransferQueue.TargetPath)
        Catch ex As Exception

        End Try

    End Sub

    Private Sub TransferProcess()


        mSuccessfulTranser = False
        For Each item In IsilonTransferQueuedList
            mIsilonTransferQueue = item
            RaiseEvent ProcessExperEvent(item.TargetPath)
            mStartTime = Now
            If IsilonCreateAndTranser() Then
                If IsilonValidation() Then
                    mStopTime = Now
                    mDuration = Math.Round((mStopTime - mStartTime).TotalSeconds, 2)
                    If IsilonLog() Then
                        RemoveQueuedExper()
                        mSuccessfulTranser = True
                    End If
                End If
            End If
            RaiseEvent ProcessDone(System.IO.Directory.GetFiles(IsilonTransferQueue.TargetPath).Count)
        Next

    End Sub

End Class
