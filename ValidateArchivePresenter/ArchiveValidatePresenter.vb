Imports System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar

Public Class ArchiveValidatePresenter

    Private mValidateArchiveView = Nothing
    Public Property ValidateArchiveView() As ValidateArchiveView.ValidateArchiveView
        Get
            If mValidateArchiveView Is Nothing Then mValidateArchiveView = New ValidateArchiveView.ValidateArchiveView
            Return mValidateArchiveView
        End Get
        Set(value As ValidateArchiveView.ValidateArchiveView)
            mValidateArchiveView = value
        End Set
    End Property

    Public Sub OpenPresenter()

        AddHandler ValidateArchiveView.LoadEvent, AddressOf ValidateArchiveViewLoadEventHandler
        AddHandler ValidateArchiveView.SelectUserEvent, AddressOf ValidateArchiveViewSelectUserEventHandler
        AddHandler ValidateArchiveView.SyncEvent, AddressOf ValidateArchiveViewSyncEventHandler

        ValidateArchiveView.OpenForm()

    End Sub

    Private mSyncArchive As ValidateArchiveModel.SynchArchive
    Public Property SyncArchive() As ValidateArchiveModel.SynchArchive
        Get
            Return mSyncArchive
        End Get
        Set(ByVal value As ValidateArchiveModel.SynchArchive)
            mSyncArchive = value
        End Set
    End Property

    Private Sub ValidateArchiveViewSyncEventHandler()

        SyncArchive = New ValidateArchiveModel.SynchArchive(ValidateArchiveView.CurrentUser, ValidateArchiveView.CurrentRun)
        Dim info = SyncArchive.SourceDivaPath
        Dim info1 = SyncArchive.TargetPathList

        'AddHandler SyncArchive.DivaFoundEvent, AddressOf DivaLocalArchiveToServersDivaFoundEventHandler
        'AddHandler SyncArchive.DivaScanDoneEvent, AddressOf DivaLocalArchiveToServersDivaScanDoneEventHandler

        AddHandler SyncArchive.InitTransferEvent, AddressOf SyncArchiveInitTransferEventHandler
        AddHandler SyncArchive.InitLoopEvent, AddressOf SyncArchiveInitLoopEventHandler
        AddHandler SyncArchive.UpdateTransferEvent, AddressOf SyncArchiveUpdateTransferEventHandler
        AddHandler SyncArchive.UpdateLoopEvent, AddressOf SyncArchiveUpdateLoopEventHandler
        AddHandler SyncArchive.UploadDoneEvent, AddressOf SyncArchiveUploadDoneEventHandler

        SyncArchive.LaunchArchiveLoop()

    End Sub

    Private Sub SyncArchiveUploadDoneEventHandler(count As Integer, total As Integer)

        ValidateArchiveView.Reporting = New List(Of String)
        ValidateArchiveView.Reporting.Add(String.Format("Done: {0} out of {1}", count, total))
        ValidateArchiveView.Form.ReflectReporting()

    End Sub

    Private Sub SyncArchiveUpdateLoopEventHandler()

        ValidateArchiveView.Reporting = New List(Of String)
        ValidateArchiveView.Reporting.Add(String.Format("Archive Loop"))
        ValidateArchiveView.Form.ReflectReporting()

    End Sub

    Private Sub SyncArchiveUpdateTransferEventHandler()

        ValidateArchiveView.Reporting = New List(Of String)
        ValidateArchiveView.Reporting.Add(String.Format("Transfer"))
        ValidateArchiveView.Form.ReflectReporting()

    End Sub

    Private Sub SyncArchiveInitLoopEventHandler(cnt As Integer)

        ValidateArchiveView.Reporting = New List(Of String)
        ValidateArchiveView.Reporting.Add(String.Format("Archived {0}", cnt))
        ValidateArchiveView.Form.ReflectReporting()

    End Sub

    Private Sub SyncArchiveInitTransferEventHandler(cnt As Integer)

        ValidateArchiveView.Reporting = New List(Of String)
        ValidateArchiveView.Reporting.Add(String.Format("Ready to transfer {0}", cnt))
        ValidateArchiveView.Form.ReflectReporting()

    End Sub

    Private mAnalyzeArchive As ValidateArchiveModel.AnalyzeArchive
    Public Property AnalyzeArchive() As ValidateArchiveModel.AnalyzeArchive
        Get
            Return mAnalyzeArchive
        End Get
        Set(ByVal value As ValidateArchiveModel.AnalyzeArchive)
            mAnalyzeArchive = value
        End Set
    End Property

    Private Sub ValidateArchiveViewSelectUserEventHandler()

        ValidateArchiveView.CurrentRun = ValidateArchive.OrderedRunList(ValidateArchiveView.CurrentUserIndex)

        ValidateArchiveView.Form.ReflectUpdateIndex()

        AnalyzeArchive = New ValidateArchiveModel.AnalyzeArchive(ValidateArchiveView.CurrentUser, ValidateArchiveView.CurrentRun)

        ValidateArchiveView.ValidateMessage = AnalyzeArchive.Message
        ValidateArchiveView.Form.ReflectValidateMessage()

        ValidateArchiveView.FlowPath = AnalyzeArchive.FlowPath
        ValidateArchiveView.IsilonPath = AnalyzeArchive.IsilonPath
        ValidateArchiveView.Form.ReflectPaths()

        ValidateArchiveView.SynchFlag = AnalyzeArchive.SyncFlag

        ValidateArchiveView.Form.ReflectSynchCommand

    End Sub

    Private mValidateArchive = Nothing
    Public ReadOnly Property ValidateArchive() As ValidateArchiveDatabase.ValidateArchive
        Get
            If mValidateArchive Is Nothing Then mValidateArchive = New ValidateArchiveDatabase.ValidateArchive
            Return mValidateArchive
        End Get
    End Property

    Private Sub ValidateArchiveViewLoadEventHandler()

        ValidateArchiveView.CurrentUserIndex = 0

        ValidateArchiveView.OrderedRunList = ValidateArchive.OrderedRunList
        ValidateArchiveView.Form.ReflectOrderedRunList()

        ValidateArchiveView.OrderedDateList = ValidateArchive.OrderedDateList
        ValidateArchiveView.Form.ReflectOrderedDateList()

        ValidateArchiveView.OrderedUserList = ValidateArchive.OrderedUserList
        ValidateArchiveView.Form.ReflectOrderedUserList()

    End Sub

End Class
