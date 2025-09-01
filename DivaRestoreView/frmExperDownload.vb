Public Class frmExperDownload

    Private mExperDownloadView As ExperDownloadView
    Public Property ExperDownloadView() As ExperDownloadView
        Get
            Return mExperDownloadView
        End Get
        Set(ByVal value As ExperDownloadView)
            mExperDownloadView = value
        End Set
    End Property

    Public Sub New(view As ExperDownloadView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ExperDownloadView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub frmExperDownload_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtStatus.Enabled = False
        ExperDownloadView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectLocalRoot()

        txtRoot.Text = ExperDownloadView.LocalRoot

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = ExperDownloadView.Status
        End If

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub cmdBrowse_Click(sender As Object, e As EventArgs) Handles cmdBrowse.Click

        fbdLocalRoot.SelectedPath = ExperDownloadView.LocalRoot
        If fbdLocalRoot.ShowDialog = DialogResult.OK Then
            ExperDownloadView.LocalRoot = fbdLocalRoot.SelectedPath
            ExperDownloadView.TriggerChangeLocalRootEvent()
        End If

    End Sub

    Private Sub togAll_CheckedChanged(sender As Object, e As EventArgs) Handles togAll.CheckedChanged

        ExperDownloadView.OnOff = togAll.Checked
        togMachine.Checked = ExperDownloadView.OnOff
        togYear.Checked = ExperDownloadView.OnOff
        togDate.Checked = ExperDownloadView.OnOff
        togUser.Checked = ExperDownloadView.OnOff
        togRun.Checked = ExperDownloadView.OnOff

    End Sub

    Public Sub ReflectTotalSize()

        pbTransfer.Maximum = ExperDownloadView.ExperSizeTimes100
        pbTransfer.Value = 0

    End Sub

    Public Sub ReflectProgressBar()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectProgressBar))
        Else
            Try
                Dim tally = pbTransfer.Value + ExperDownloadView.StatusSizeTimes100
                If tally > pbTransfer.Maximum Then tally = pbTransfer.Maximum
                pbTransfer.Value = tally
            Catch ex As Exception

            End Try
        End If

    End Sub

    Private Sub togMachine_CheckedChanged(sender As Object, e As EventArgs) Handles togMachine.CheckedChanged

        ExperDownloadView.OnOff = togMachine.Checked
        ExperDownloadView.OnOffKeyword = "Machine"
        ExperDownloadView.TriggerToggleEvent()

    End Sub

    Public Sub ReflectFileTransfered()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectFileTransfered))
        Else
            lstTransferFiles.Items.Add(ExperDownloadView.TransferStatus)
            lstTransferFiles.Items.Add(ExperDownloadView.TimeEstimate)
            lstTransferFiles.TopIndex = lstTransferFiles.Items.Count - 1
        End If
    End Sub

    Private Sub togYear_CheckedChanged(sender As Object, e As EventArgs) Handles togYear.CheckedChanged

        ExperDownloadView.OnOff = togYear.Checked
        ExperDownloadView.OnOffKeyword = "Year"
        ExperDownloadView.TriggerToggleEvent()

    End Sub

    Private Sub togDate_CheckedChanged(sender As Object, e As EventArgs) Handles togDate.CheckedChanged

        ExperDownloadView.OnOff = togDate.Checked
        ExperDownloadView.OnOffKeyword = "Date"
        ExperDownloadView.TriggerToggleEvent()

    End Sub

    Public Sub ReflectTarget()

        txtFullTarget.Text = ExperDownloadView.ExperimentTarget

    End Sub

    Private Sub togUser_CheckedChanged(sender As Object, e As EventArgs) Handles togUser.CheckedChanged

        ExperDownloadView.OnOff = togUser.Checked
        ExperDownloadView.OnOffKeyword = "User"
        ExperDownloadView.TriggerToggleEvent()

    End Sub

    Private Sub togRun_CheckedChanged(sender As Object, e As EventArgs) Handles togRun.CheckedChanged

        ExperDownloadView.OnOff = togRun.Checked
        ExperDownloadView.OnOffKeyword = "Run"
        ExperDownloadView.TriggerToggleEvent()
    End Sub

    Public Sub ReflectInitToggles()

        togMachine.Checked = ExperDownloadView.InitToggle(0)
        togYear.Checked = ExperDownloadView.InitToggle(1)
        togDate.Checked = ExperDownloadView.InitToggle(2)
        togUser.Checked = ExperDownloadView.InitToggle(3)
        togRun.Checked = ExperDownloadView.InitToggle(4)

    End Sub

    Private Sub cmdDownload_Click(sender As Object, e As EventArgs) Handles cmdDownload.Click

        ExperDownloadView.TriggerDownloadEvent

    End Sub

    Public Sub ReflectFcsFileList()

        lstTransferFiles.Items.Clear()
        For Each item In ExperDownloadView.FcsFileList
            lstTransferFiles.Items.Add(item)
        Next
        lstTransferFiles.TopIndex = lstTransferFiles.Items.Count - 1

    End Sub
End Class