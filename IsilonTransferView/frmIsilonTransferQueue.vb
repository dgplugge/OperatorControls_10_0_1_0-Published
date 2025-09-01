Public Class frmIsilonTransferQueue

    Private mIsilonTransferQueueView As IsilonTransferQueueView
    Public Property IsilonTransferQueueView() As IsilonTransferQueueView
        Get
            Return mIsilonTransferQueueView
        End Get
        Set(ByVal value As IsilonTransferQueueView)
            mIsilonTransferQueueView = value
        End Set
    End Property

    Public Sub New(view As IsilonTransferQueueView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        IsilonTransferQueueView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub frmIsilonTransferQueue_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtSourceExper.Text = IsilonTransferQueueView.SourceExper
        cmdQueue.Enabled = IsilonTransferQueueView.RecordFlag
        IsilonTransferQueueView.TriggerLoadEvent()
        dgvQueue.DataSource = IsilonTransferQueueView.QueueTable

    End Sub

    Private Sub cmdValidate_Click(sender As Object, e As EventArgs) Handles cmdValidate.Click

        IsilonTransferQueueView.TriggerValidateEvent()

    End Sub

    Public Sub ReflectRecordReady()

        cmdQueue.Enabled = IsilonTransferQueueView.RecordFlag

    End Sub

    Private Sub cmdQueue_Click(sender As Object, e As EventArgs) Handles cmdQueue.Click

        IsilonTransferQueueView.TriggerQueueExperEvent()

    End Sub

    Private Sub cmdTransfer_Click(sender As Object, e As EventArgs) Handles cmdTransfer.Click

        IsilonTransferQueueView.TriggerTransferExperEvent()

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            lstStatus.Items.Add(IsilonTransferQueueView.Status)
            lstStatus.TopIndex = lstStatus.Items.Count - 1
        End If

    End Sub
End Class
