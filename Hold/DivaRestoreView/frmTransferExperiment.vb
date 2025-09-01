Public Class frmTransferExperiment

    Private mFormView As TransferExperimentView
    Public Property FormView() As TransferExperimentView
        Get
            Return mFormView
        End Get
        Set(ByVal value As TransferExperimentView)
            mFormView = value
        End Set
    End Property

    Public Sub New(view As TransferExperimentView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        FormView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub frmTransferExperiment_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        FormView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectPaths()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectPaths))
        Else
            txtSource.Text = FormView.SourcePath
            txtTarget.Text = FormView.TargetPath
        End If

    End Sub

    Private Sub cmdDownload_Click(sender As System.Object, e As System.EventArgs) Handles cmdDownload.Click

        FormView.TriggerDownloadEvent()

    End Sub

    Public Sub ReflectInitRestore()

        pbTransfer.Maximum = FormView.FileCount
        pbTransfer.Value = 0

    End Sub

    Private Sub ReflectFileTransfered()

        pbTransfer.Value = mCurCnt

    End Sub

    Private mCurFile
    Private mCurCnt

    Public Sub ReflectFileTransfered(cnt As Integer, file As String)

        If Me.InvokeRequired Then
            mCurFile = file
            mCurCnt = cnt
            Me.Invoke(New MethodInvoker(AddressOf ReflectFileTransfered))
        Else
            ReflectFileTransfered()
        End If

    End Sub

    Private Sub cmdClose_Click(sender As System.Object, e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub
End Class