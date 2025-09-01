Public Class ExperDownloadPresenter

    Private mExperDownloadView = Nothing
    Public ReadOnly Property ExperDownloadView() As DivaRestoreView.ExperDownloadView
        Get
            If mExperDownloadView Is Nothing Then mExperDownloadView = New DivaRestoreView.ExperDownloadView
            Return mExperDownloadView
        End Get
    End Property

    Private mExperimentSource As String
    Public Property ExperimentSource() As String
        Get
            Return mExperimentSource
        End Get
        Set(ByVal value As String)
            mExperimentSource = value
        End Set
    End Property

    Private mExperimentTarget As String
    Public Property ExperimentTarget() As String
        Get
            Return mExperimentTarget
        End Get
        Set(ByVal value As String)
            mExperimentTarget = value
        End Set
    End Property
    Public Sub OpenForm()

        AddHandler ExperDownloadView.LoadEvent, AddressOf ExperDownloadViewLoadEventHandler
        AddHandler ExperDownloadView.ChangeLocalRootEvent, AddressOf ExperDownloadViewChangeLocalRootEventHandler
        AddHandler ExperDownloadView.ToggleEvent, AddressOf ExperDownloadViewToggleEventHandler
        AddHandler ExperDownloadView.DownloadEvent, AddressOf ExperDownloadViewDownloadEventHandler
        ExperDownloadView.OpenForm()

    End Sub

    Private mDivaRestoreDownload As DivaRestoreModel.DivaRestoreDownload
    Public Property DivaRestoreDownload() As DivaRestoreModel.DivaRestoreDownload
        Get
            Return mDivaRestoreDownload
        End Get
        Set(ByVal value As DivaRestoreModel.DivaRestoreDownload)
            mDivaRestoreDownload = value
        End Set
    End Property

    Private mDownloadTimer As DivaRestoreModel.DivaRestoreTimer
    Public Property DownloadTimer() As DivaRestoreModel.DivaRestoreTimer
        Get
            Return mDownloadTimer
        End Get
        Set(ByVal value As DivaRestoreModel.DivaRestoreTimer)
            mDownloadTimer = value
        End Set
    End Property

    Private mRestoreProgress As DivaRestoreModel.DivaRestoreProgress
    Public Property RestoreProgress() As DivaRestoreModel.DivaRestoreProgress
        Get
            Return mRestoreProgress
        End Get
        Set(ByVal value As DivaRestoreModel.DivaRestoreProgress)
            mRestoreProgress = value
        End Set
    End Property

    Private Sub ExperDownloadViewDownloadEventHandler()

        RestoreProgress = New DivaRestoreModel.DivaRestoreProgress(ExperimentSource)

        DivaRestoreDownload = New DivaRestoreModel.DivaRestoreDownload(ExperimentSource, ExperDownloadView.ExperimentTarget)
        ExperDownloadView.ExperSizeTimes100 = CInt(RestoreProgress.TotalSize * 100)

        DownloadTimer = New DivaRestoreModel.DivaRestoreTimer(ExperDownloadView.ExperSizeTimes100)

        ExperDownloadView.Form.ReflectTotalSize()

        ExperDownloadView.TransferStatus = "Begin Transfer..."
        ExperDownloadView.TimeEstimate = ""
        ExperDownloadView.Form.ReflectFileTransfered()

        AddHandler DivaRestoreDownload.TransferEvent, AddressOf DivaRestoreDownloadTransferEventHandler
        AddHandler DivaRestoreDownload.TransferDoneEvent, AddressOf DivaRestoreDownloadTransferDoneEventHandler
        DivaRestoreDownload.LaunchTransferFiles()

    End Sub

    Private Sub DivaRestoreDownloadTransferDoneEventHandler()

        ExperDownloadView.TransferStatus = "Transfer Complete"
        ExperDownloadView.TimeEstimate = ""

        ExperDownloadView.Form.ReflectFileTransfered()

    End Sub

    Private Sub DivaRestoreDownloadTransferEventHandler(cnt As Long)

        ExperDownloadView.StatusSizeTimes100 = CInt(RestoreProgress.FileSizeInfoList(cnt).Filesize * 100)
        ExperDownloadView.Form.ReflectProgressBar()

        ExperDownloadView.TransferStatus = DivaRestoreDownload.TransferInfoList(cnt).LocalTargetSpec

        DownloadTimer.CurrentInterval(ExperDownloadView.StatusSizeTimes100)

        ExperDownloadView.TimeEstimate = String.Format("Elasped time {0}:{1:D2} Remaining {2}:{3:D2} Estimate {4}:{5:D2} Rate {6:#0.00} MB/Sec", DownloadTimer.CurrentMinutes, DownloadTimer.CurrentSeconds, DownloadTimer.RemainingMinutes, DownloadTimer.RemainingSeconds, DownloadTimer.EstimatedMinutes, DownloadTimer.EstimatedSeconds, DownloadTimer.TransferRate)
        ExperDownloadView.Form.ReflectFileTransfered()

    End Sub

    Private mPathNaming As DivaRestoreModel.DivaRestorePathNaming
    Public Property PathNaming() As DivaRestoreModel.DivaRestorePathNaming
        Get
            Return mPathNaming
        End Get
        Set(ByVal value As DivaRestoreModel.DivaRestorePathNaming)
            mPathNaming = value
        End Set
    End Property

    Private Sub ExperDownloadViewToggleEventHandler()

        Select Case ExperDownloadView.OnOffKeyword.ToLower
            Case "machine"
                PathNaming.StateHash(DivaRestoreModel.DivaRestorePathNaming.ExperState.ExperMachine) = ExperDownloadView.OnOff
            Case "year"
                PathNaming.StateHash(DivaRestoreModel.DivaRestorePathNaming.ExperState.ExperYear) = ExperDownloadView.OnOff
            Case "date"
                PathNaming.StateHash(DivaRestoreModel.DivaRestorePathNaming.ExperState.ExperDate) = ExperDownloadView.OnOff
            Case "user"
                PathNaming.StateHash(DivaRestoreModel.DivaRestorePathNaming.ExperState.ExperUser) = ExperDownloadView.OnOff
            Case "run"
                PathNaming.StateHash(DivaRestoreModel.DivaRestorePathNaming.ExperState.ExperRun) = ExperDownloadView.OnOff
        End Select

        ExperDownloadView.ExperimentTarget = PathNaming.TargetPath
        ExperDownloadView.Form.ReflectTarget

    End Sub

    Private Sub ExperDownloadViewChangeLocalRootEventHandler()

        DivaRestoreLocal.LocalRoot = ExperDownloadView.LocalRoot
        PathNaming.LocalRoot = ExperDownloadView.LocalRoot
        ExperDownloadView.Form.ReflectLocalRoot()

        ExperDownloadView.ExperimentTarget = PathNaming.TargetPath
        ExperDownloadView.Form.ReflectTarget()

    End Sub

    Private mDivaRestoreLocal As DivaRestoreModel.DivaRestoreLocal
    Public Property DivaRestoreLocal() As DivaRestoreModel.DivaRestoreLocal
        Get
            Return mDivaRestoreLocal
        End Get
        Set(ByVal value As DivaRestoreModel.DivaRestoreLocal)
            mDivaRestoreLocal = value
        End Set
    End Property

    Private mDivaExperInfo As DivaRestoreModel.DivaRestoreExperInfo
    Public Property DivaExperInfo() As DivaRestoreModel.DivaRestoreExperInfo
        Get
            Return mDivaExperInfo
        End Get
        Set(ByVal value As DivaRestoreModel.DivaRestoreExperInfo)
            mDivaExperInfo = value
        End Set
    End Property

    Private Sub ExperDownloadViewLoadEventHandler()

        DivaRestoreLocal = New DivaRestoreModel.DivaRestoreLocal(ExperimentSource)
        ExperDownloadView.Status = ExperimentSource

        PathNaming = New DivaRestoreModel.DivaRestorePathNaming(ExperimentSource)
        PathNaming.LocalRoot = DivaRestoreLocal.LocalRoot

        ExperDownloadView.LocalRoot = DivaRestoreLocal.LocalRoot
        ExperDownloadView.Form.ReflectLocalRoot
        ExperDownloadView.Form.ReflectStatus()

        ExperDownloadView.InitToggle = PathNaming.InitToggle
        ExperDownloadView.Form.ReflectInitToggles()

        ExperDownloadView.FcsFileList = DivaExperInfo.FcsFileList
        ExperDownloadView.Form.ReflectFcsFileList

    End Sub
End Class
