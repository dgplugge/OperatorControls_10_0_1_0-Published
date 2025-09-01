Public Class frmDivaDownload

    Private mFormView As DivaDownloadView
    Public Property FormView() As DivaDownloadView
        Get
            Return mFormView
        End Get
        Set(ByVal value As DivaDownloadView)
            mFormView = value
        End Set
    End Property

    Public Sub New(view As DivaDownloadView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        FormView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private TriggerOnFlag As Boolean = True

    Private Sub frmDivaDownload_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        fbdRoot.RootFolder = Environment.SpecialFolder.Desktop
        txtSource.Text = FormView.SourcePath
        FormView.TriggerLoadEvent()

    End Sub

    Private Sub togAll_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles togAll.CheckedChanged

        If Not TriggerOnFlag Then Exit Sub
        TriggerOnFlag = False

        togMachine.Checked = togAll.Checked
        togYear.Checked = togAll.Checked
        togDate.Checked = togAll.Checked
        togUser.Checked = togAll.Checked
        togRun.Checked = togAll.Checked

        TriggerOnFlag = True

        FormView.TriggerChangeFlagEvent()

    End Sub

    Public Sub ReflectFlags()

        TriggerOnFlag = False
        togAll.Checked = False
        togMachine.Checked = FormView.MachineFlag
        togYear.Checked = FormView.YearFlag
        togDate.Checked = FormView.DateFlag
        togUser.Checked = FormView.UserFlag
        togRun.Checked = FormView.RunFlag
        TriggerOnFlag = True
        FormView.TriggerChangeFlagEvent()

    End Sub

    Private Sub togMachine_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles togMachine.CheckedChanged

        FormView.MachineFlag = togMachine.Checked
        If TriggerOnFlag Then FormView.TriggerChangeFlagEvent()

    End Sub

    Private Sub togYear_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles togYear.CheckedChanged

        FormView.YearFlag = togYear.Checked
        If TriggerOnFlag Then FormView.TriggerChangeFlagEvent()

    End Sub

    Private Sub togDate_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles togDate.CheckedChanged

        FormView.DateFlag = togDate.Checked
        If TriggerOnFlag Then FormView.TriggerChangeFlagEvent()

    End Sub

    Private Sub togUser_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles togUser.CheckedChanged

        FormView.UserFlag = togUser.Checked
        If TriggerOnFlag Then FormView.TriggerChangeFlagEvent()

    End Sub

    Private Sub togRun_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles togRun.CheckedChanged

        FormView.RunFlag = togRun.Checked
        If TriggerOnFlag Then FormView.TriggerChangeFlagEvent()

    End Sub

    Private Sub cmdClose_Click(sender As System.Object, e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub TriggerAll()

        togAll.Checked = True

    End Sub

    Public Sub ReflectOriginalLocation()

        txtOriginal.Text = FormView.OriginalLocation

    End Sub

    Public Sub ReflectTarget()

        txtTarget.Text = FormView.SuggestedTargetPath

    End Sub

    Public Sub ReflectInitRestore()

        pbTransfer.Maximum = FormView.FileCount
        pbTransfer.Value = 0

    End Sub

    Private mListVisible = Nothing
    Public ReadOnly Property ListVisible() As Integer
        Get
            If mListVisible Is Nothing Then mListVisible = CInt(lstTransferFiles.DisplayRectangle.Height / lstTransferFiles.ItemHeight)
            Return mListVisible
        End Get
    End Property

    Private Sub ReflectFileTransfered()

        pbTransfer.Value = mCurCnt
        lstTransferFiles.Items.Add(mCurFile)
        If lstTransferFiles.Items.Count > ListVisible Then lstTransferFiles.TopIndex = lstTransferFiles.Items.Count - ListVisible
        txtStatus.Text = mCurFile

    End Sub

    Public Sub ReflectDone()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectDone))
        Else
            txtStatus.Text = "Transfer Finished"
        End If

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

    Private Sub cmdBrowse_Click(sender As System.Object, e As System.EventArgs) Handles cmdBrowse.Click

        fbdRoot.SelectedPath = FormView.CurrentRoot

        If fbdRoot.ShowDialog = Windows.Forms.DialogResult.OK Then
            FormView.CurrentRoot = fbdRoot.SelectedPath
            FormView.TriggerChangeRootEvent()
        End If

    End Sub

    Private Sub cmdGoTo_Click(sender As System.Object, e As System.EventArgs) Handles cmdGoTo.Click

        If System.IO.Directory.Exists(FormView.SuggestedTargetPath) Then
            Dim results = Shell("explorer " & FormView.SuggestedTargetPath, vbNormalFocus)
        End If

    End Sub

    Private Sub cmdRestoreOriginal_Click(sender As System.Object, e As System.EventArgs) Handles cmdRestoreOriginal.Click

        FormView.FinalTargetPath = FormView.OriginalLocation
        FormView.TriggerDownloadEvent()

    End Sub

    Public Sub ReflectStatus()

        txtStatus.Text = FormView.StatusMessage

    End Sub

    Private Sub cmdDownload_Click(sender As System.Object, e As System.EventArgs) Handles cmdDownload.Click

        FormView.FinalTargetPath = FormView.SuggestedTargetPath
        FormView.TriggerDownloadEvent()

    End Sub

    Private Sub cmdGoToOriginal_Click(sender As System.Object, e As System.EventArgs) Handles cmdGoToOriginal.Click

        If System.IO.Directory.Exists(FormView.OriginalLocation) Then
            Dim results = Shell("explorer " & FormView.OriginalLocation, vbNormalFocus)
        End If

    End Sub

End Class