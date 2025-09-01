Imports System.Reflection
Imports DBTableClasses
Imports IsilonTransferModel

Public Class IsilonTransferPresenter

    Private mIsilonTransferQueueView = Nothing
    Public ReadOnly Property IsilonTransferQueueView() As IsilonTransferView.IsilonTransferQueueView
        Get
            If mIsilonTransferQueueView Is Nothing Then mIsilonTransferQueueView = New IsilonTransferView.IsilonTransferQueueView
            Return mIsilonTransferQueueView
        End Get
    End Property

    Private mCurrentPath As String
    Public Property CurrentPath() As String
        Get
            Return mCurrentPath
        End Get
        Set(ByVal value As String)
            mCurrentPath = value
        End Set
    End Property

    Private mIsilonTransferQueue As DBTableClasses.IsilonTransferQueue
    Public Property IsilonTransferQueue() As DBTableClasses.IsilonTransferQueue
        Get
            Return mIsilonTransferQueue
        End Get
        Set(ByVal value As DBTableClasses.IsilonTransferQueue)
            mIsilonTransferQueue = value
        End Set
    End Property

    Private mDataGridTableView = Nothing
    Public ReadOnly Property DataGridTableView() As IsilonTransferView.DataGridTableView
        Get
            If mDataGridTableView Is Nothing Then mDataGridTableView = New IsilonTransferView.DataGridTableView
            Return mDataGridTableView
        End Get
    End Property

    Public Sub OpenFormQueue()

        AddHandler DataGridTableView.LoadEvent, AddressOf DataGridTableViewLoadEventHandler
        AddHandler DataGridTableView.TransferRowsEvent, AddressOf DataGridTableViewTransferRowsEventHandler
        AddHandler DataGridTableView.QueueRowsEvent, AddressOf DataGridTableViewQueueRowsEventHandler
        AddHandler DataGridTableView.TransferQueuedEvent, AddressOf DataGridTableViewTransferQueuedEventHandler

        DataGridTableView.Range = 10
        DataGridTableView.OpenForm()

    End Sub

    Private mIsilonTransferQueuedSingle As IsilonTransferModel.IsilonTransferQueuedSingle
    Public Property IsilonTransferQueuedSingle() As IsilonTransferModel.IsilonTransferQueuedSingle
        Get
            Return mIsilonTransferQueuedSingle
        End Get
        Set(ByVal value As IsilonTransferModel.IsilonTransferQueuedSingle)
            mIsilonTransferQueuedSingle = value
        End Set
    End Property

    Private Sub DataGridTableViewTransferQueuedEventHandler()

        IsilonTransferQueuedSingle = New IsilonTransferModel.IsilonTransferQueuedSingle()

        AddHandler IsilonTransferQueuedSingle.ProcessDone, AddressOf IsilonTransferQueuedSingleProcessDoneHandler
        AddHandler IsilonTransferQueuedSingle.ProcessFileEvent, AddressOf IsilonTransferQueuedSingleProcessFileEventHandler
        AddHandler IsilonTransferQueuedSingle.ProcessExperEvent, AddressOf IsilonTransferQueuedSingleProcessExperEventHandler

        IsilonTransferQueueStatusView.OpenForm()

        IsilonTransferQueuedSingle.LaunchTransferProcess()

    End Sub

    Private Sub IsilonTransferQueuedSingleProcessExperEventHandler(path As String)

        IsilonTransferQueueStatusView.Path = path
        IsilonTransferQueueStatusView.Form.ReflectPathStatus()


    End Sub

    Private Sub IsilonTransferQueuedSingleProcessFileEventHandler(path As String)

        IsilonTransferQueueStatusView.File = path
        IsilonTransferQueueStatusView.Form.ReflectFileStatus()

    End Sub

    Private Sub IsilonTransferQueuedSingleProcessDoneHandler(cnt As Integer)

        IsilonTransferQueueStatusView.Status = String.Format("{0} Done", cnt.ToString)
        IsilonTransferQueueStatusView.Form.ReflectStatus()


    End Sub

    Private mIsilonTransferQueueList As IsilonTransferModel.IsilonTransferQueueList
    Public Property IsilonTransferQueueList() As IsilonTransferModel.IsilonTransferQueueList
        Get
            Return mIsilonTransferQueueList
        End Get
        Set(ByVal value As IsilonTransferModel.IsilonTransferQueueList)
            mIsilonTransferQueueList = value
        End Set
    End Property


    Private Sub DataGridTableViewQueueRowsEventHandler()

        IsilonTransferQueueList = New IsilonTransferModel.IsilonTransferQueueList(DataGridTableView.QueuedPathList)

        AddHandler IsilonTransferQueueList.ProcessFileEvent, AddressOf IsilonTransferProcessListProcessFileEventHandler
        AddHandler IsilonTransferQueueList.ProcessDone, AddressOf IsilonTransferProcessListProcessDoneHandler
        AddHandler IsilonTransferQueueList.ProcessPathEvent, AddressOf IsilonTransferProcessListProcessPathEventHandler
        AddHandler IsilonTransferQueueList.ProcessDoneSingle, AddressOf IsilonTransferProcessListProcessDoneSingleHandler

        IsilonTransferQueueStatusView.OpenForm()

        IsilonTransferQueueList.LaunchQueueProcess()


    End Sub

    Private mIsilonTransferProcessList As IsilonTransferModel.IsilonTransferProcessList
    Public Property IsilonTransferProcessList() As IsilonTransferModel.IsilonTransferProcessList
        Get
            Return mIsilonTransferProcessList
        End Get
        Set(ByVal value As IsilonTransferModel.IsilonTransferProcessList)
            mIsilonTransferProcessList = value
        End Set
    End Property

    Private mIsilonTransferQueueStatusView = Nothing
    Public ReadOnly Property IsilonTransferQueueStatusView() As IsilonTransferView.IsilonTransferQueueStatusView
        Get
            If mIsilonTransferQueueStatusView Is Nothing Then mIsilonTransferQueueStatusView = New IsilonTransferView.IsilonTransferQueueStatusView
            Return mIsilonTransferQueueStatusView
        End Get
    End Property

    Private Sub DataGridTableViewTransferRowsEventHandler()

        IsilonTransferProcessList = New IsilonTransferModel.IsilonTransferProcessList(DataGridTableView.QueuedPathList)

        AddHandler IsilonTransferProcessList.ProcessFileEvent, AddressOf IsilonTransferProcessListProcessFileEventHandler
        AddHandler IsilonTransferProcessList.ProcessDone, AddressOf IsilonTransferProcessListProcessDoneHandler
        AddHandler IsilonTransferProcessList.ProcessPathEvent, AddressOf IsilonTransferProcessListProcessPathEventHandler
        AddHandler IsilonTransferProcessList.ProcessDoneSingle, AddressOf IsilonTransferProcessListProcessDoneSingleHandler

        IsilonTransferQueueStatusView.OpenForm()

        IsilonTransferProcessList.LaunchTransferProcess()

    End Sub

    Private Sub IsilonTransferProcessListProcessDoneSingleHandler(cnt As Integer)

        IsilonTransferQueueStatusView.Status = String.Format("{0} m Done", cnt)
        IsilonTransferQueueStatusView.Form.ReflectStatus()

    End Sub

    Private Sub IsilonTransferProcessListProcessPathEventHandler(path As String)

        IsilonTransferQueueStatusView.Path = path
        IsilonTransferQueueStatusView.Form.ReflectPathStatus()

    End Sub

    Private Sub IsilonTransferProcessListProcessFileEventHandler(path As String)

        IsilonTransferQueueStatusView.File = path
        IsilonTransferQueueStatusView.Form.ReflectFileStatus()

    End Sub

    Private Sub IsilonTransferProcessListProcessDoneHandler(cnt As Integer)

        IsilonTransferQueueStatusView.Status = String.Format("{0} Experiments Transfered - ", cnt)
        IsilonTransferQueueStatusView.Form.ReflectStatus()

    End Sub

    Public Sub OpenFormRecording()

        AddHandler IsilonTransferQueueView.LoadEvent, AddressOf DataGridTableViewLoadEventHandler
        AddHandler IsilonTransferQueueView.ValidateEvent, AddressOf IsilonTransferQueueViewValidateEventHandler
        AddHandler IsilonTransferQueueView.QueueExperEvent, AddressOf IsilonTransferQueueViewQueueExperEventHandler
        AddHandler IsilonTransferQueueView.TransferExperEvent, AddressOf IsilonTransferQueueViewTransferExperEventHandler

        '        IsilonTransferQueueView.Version = String.Format("{0} - {1}", HelperClasses.VerInfo.AssemblyName, HelperClasses.VerInfo.AssemblyVersion)
        IsilonTransferQueueView.SourceExper = CurrentPath
        IsilonTransferQueueView.OpenForm()

    End Sub

    Private mFullDivaTableAdapter = Nothing
    Public ReadOnly Property FullDivaTableAdapter() As DivaRestoreModel.FCSRunsSamplesDataSetTableAdapters.FullDivaTableTableAdapter
        Get
            If mFullDivaTableAdapter Is Nothing Then mFullDivaTableAdapter = New DivaRestoreModel.FCSRunsSamplesDataSetTableAdapters.FullDivaTableTableAdapter
            Return mFullDivaTableAdapter
        End Get
    End Property

    Private mIsilonTransferLogTableAdapter = Nothing
    Public ReadOnly Property IsilonTransferLogTableAdapter() As IsilonTransferDataSetTableAdapters.IsilonTransferLogTableAdapter
        Get
            If mIsilonTransferLogTableAdapter Is Nothing Then mIsilonTransferLogTableAdapter = New IsilonTransferDataSetTableAdapters.IsilonTransferLogTableAdapter
            Return mIsilonTransferLogTableAdapter
        End Get
    End Property

    Public Class UserRunComparer

        Implements IEqualityComparer(Of RunUserPaths)

        Public Function Equals(x As RunUserPaths, y As RunUserPaths) As Boolean Implements IEqualityComparer(Of RunUserPaths).Equals
            Return x.NihUser = y.NihUser And x.Rxxxxx = y.Rxxxxx
        End Function

        Public Function GetHashCode(obj As RunUserPaths) As Integer Implements IEqualityComparer(Of RunUserPaths).GetHashCode

            Return obj.NihUser.GetHashCode And obj.Rxxxxx.GetHashCode

        End Function
    End Class

    Public Class RunUserPaths

        Public Property NihUser As String
        Public Property Rxxxxx As String
        Public Property DivaPath As String
        Public Property ExperDate As DateTime

        Public Sub New(user As String, run As String, path As String, experdat As DateTime)

            NihUser = user
            Rxxxxx = run
            DivaPath = path
            ExperDate = experdat

        End Sub

    End Class

    ' dgp xyzzy list comparison
    Private Sub DataGridTableViewLoadEventHandler()

        Dim alldiva = FullDivaTableAdapter.GetData
        Dim allisilon = IsilonTransferLogTableAdapter.GetData
        Dim queued = IsilonTransferQueueTableAdapter.GetData

        Dim alldivarows = (From row In alldiva Select New RunUserPaths(row.FcsUser, row.Rxxxxx, row.DivaPath, row.RunDate)).ToList
        Dim allisilonrows = (From row In allisilon Select New RunUserPaths(row.NciUser.Trim, row.Rxxxxx, row.IsilonPath, row.ExperDate)).ToList
        Dim allqueuedrows = (From row In queued Select New RunUserPaths(row.NihUser.Trim, row.Rxxxxx, row.SourcePath, row.ExperDate)).ToList
        allisilonrows.AddRange(allqueuedrows)

        'Dim q = From e In alldivarows.AsEnumerable Join r In allisilonrows.AsEnumerable On e.Field(Of Integer)("NciUser") Equals r.Field(Of Integer)("FcsUser")

        Dim userruncomparer = New UserRunComparer
        Dim results = (From row In alldivarows).Except(allisilonrows, userruncomparer).ToList

        Dim table As New DataTable("RunUserPaths")
        Dim fields() As PropertyInfo = GetType(RunUserPaths).GetProperties
        For Each field As PropertyInfo In fields
            table.Columns.Add(field.Name, field.PropertyType)
        Next
        For Each item As RunUserPaths In results
            Dim row As DataRow = table.NewRow()
            For Each field As PropertyInfo In fields
                row(field.Name) = field.GetValue(item)
            Next
            table.Rows.Add(row)
        Next

        DataGridTableView.MyDataTable = table

        'Dim results = (From line In alldivarows Select line).Where(Function(X) X.Contains(AdminDivaView.CurrentServerRoot)).ToList


        'DivaInsertList = AdminDivaView.RootList.Except(results).ToList


        'Dim queryGetAllColumns = (From a In alldivarows
        '                              Join b In allisilonrows
        '                          On a(1) Equals b(7) And a(2) Equals b(8)
        '                              Select a).CopyToDataTable()

        'Dim datecomparer = New UserRunComparer
        'Dim NotTransfered = (alldiva.Except(allisilon.Selec, datecomparer)).ToList

        '        testListA.Select(x >= x.ProductID).Except(testListB.Select(x >= x.ProductID))

        '        DataGridTableView.MyDataTable = FullDivaTableAdapter.GetData()
    End Sub

    Private mIsilonTransferProcessSingle As IsilonTransferModel.IsilonTransferProcessSingle
    Public Property IsilonTransferProcessSingle() As IsilonTransferModel.IsilonTransferProcessSingle
        Get
            Return mIsilonTransferProcessSingle
        End Get
        Set(ByVal value As IsilonTransferModel.IsilonTransferProcessSingle)
            mIsilonTransferProcessSingle = value
        End Set
    End Property

    Private Sub IsilonTransferQueueViewTransferExperEventHandler()

        IsilonTransferProcessSingle = New IsilonTransferModel.IsilonTransferProcessSingle(DivaExperInfo)
        AddHandler IsilonTransferProcessSingle.ProcessEvent, AddressOf IsilonTransferProcessProcessEventHandler
        AddHandler IsilonTransferProcessSingle.ProcessDone, AddressOf IsilonTransferProcessProcessDoneHandler
        IsilonTransferProcessSingle.LaunchTransferProcess()

    End Sub

    Private Sub IsilonTransferProcessProcessDoneHandler(cnt As Integer)

        IsilonTransferQueueView.Status = "Transfer Done"
        IsilonTransferQueueView.Form.ReflectStatus()

    End Sub

    Private Sub IsilonTransferProcessProcessEventHandler(path As String)

        IsilonTransferQueueView.Status = String.Format(path)
        IsilonTransferQueueView.Form.ReflectStatus()

    End Sub

    Private mIsilonTransferQueueTableAdapter = Nothing
    Public ReadOnly Property IsilonTransferQueueTableAdapter() As IsilonTransferModel.IsilonTransferDataSetTableAdapters.IsilonTransferQueueTableAdapter
        Get
            If mIsilonTransferQueueTableAdapter Is Nothing Then mIsilonTransferQueueTableAdapter = New IsilonTransferModel.IsilonTransferDataSetTableAdapters.IsilonTransferQueueTableAdapter
            Return mIsilonTransferQueueTableAdapter
        End Get
    End Property

    Private mDivaExperInfo As DivaExperModel.DivaExperInfo
    Public Property DivaExperInfo() As DivaExperModel.DivaExperInfo
        Get
            Return mDivaExperInfo
        End Get
        Set(ByVal value As DivaExperModel.DivaExperInfo)
            mDivaExperInfo = value
        End Set
    End Property

    ' dgp xyzzy
    Private Sub IsilonTransferQueueViewQueueExperEventHandler()

        'Try
        '    IsilonTransferQueue = New DBTableClasses.IsilonTransferQueue(
        '    DivaExperInfo.LocalPath, DivaExperInfo.NciUser, DivaExperInfo.Rxxxxx, DivaExperInfo.SerialNumber,
        '    DivaExperInfo.ExperDate, DivaExperInfo.DateYYYYMMDD, DivaExperInfo.Checksum, DivaExperInfo.ExperDiskSpace)

        '    IsilonTransferQueueTableAdapter.Insert(IsilonTransferQueue.SourcePath, IsilonTransferQueue.NihUser, IsilonTransferQueue.Rxxxxx,
        '                                       IsilonTransferQueue.Machine, IsilonTransferQueue.ExperDate,
        '                                       IsilonTransferQueue.YYYYMMDD, IsilonTransferQueue.Checksum,
        '                                       IsilonTransferQueue.ExperSize)
        'Catch ex As Exception

        'End Try

    End Sub

    ' dgp xyzzy
    Private Sub IsilonTransferQueueViewValidateEventHandler()

        DivaExperInfo = New DivaExperModel.DivaExperInfo(IsilonTransferQueueView.SourceExper)
        IsilonTransferQueueView.RecordFlag = DivaExperInfo.Valid
        IsilonTransferQueueView.Form.ReflectRecordReady()

    End Sub

End Class
