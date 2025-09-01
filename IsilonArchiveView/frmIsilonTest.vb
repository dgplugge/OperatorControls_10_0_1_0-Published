Imports System.Windows.Forms

Public Class frmIsilonTest

    Private mIsilonTestView = Nothing
    Public ReadOnly Property IsilonTestView As IsilonTestView
        Get
            If mIsilonTestView Is Nothing Then mIsilonTestView = New IsilonTestView
            Return mIsilonTestView
        End Get
    End Property

    Public Sub New(view As IsilonTestView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mIsilonTestView = view

    End Sub


    Private Sub frmIsilonTest_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdInsert.Enabled = False
        cmdProcess.Enabled = False
        cmdArchiveIsilon.Enabled = False

        togMissing.Checked = IsilonTestView.MissingFlag

        IsilonTestView.DisableFlag = False
        IsilonTestView.TriggerLoadEvent()


    End Sub

    Private Sub cmdScan_Click(sender As Object, e As EventArgs) Handles cmdScan.Click

        IsilonTestView.MissingFlag = False
        IsilonTestView.DisableFlag = True

        IsilonTestView.TriggerScanEvent()

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = IsilonTestView.Status
        End If

    End Sub

    Public Sub ReflectExperList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectExperList))
        Else
            lstExperiments.Items.Clear()
            For Each item In IsilonTestView.ExperimentList
                lstExperiments.Items.Add(item)
            Next
        End If

    End Sub

    Public Sub ReflectMissingFound()

        txtStatus.Text = String.Format("{0} Runs missing", IsilonTestView.MissingCount)

    End Sub

    Public Sub ReflectProgress()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectProgress))
        Else
            If IsilonTestView.RunningProgress > IsilonTestView.MaxProgress Then IsilonTestView.RunningProgress = IsilonTestView.MaxProgress
            pbTransfer.Value = IsilonTestView.RunningProgress
        End If

    End Sub

    Public Sub InitializeProgress()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf InitializeProgress))
        Else
            pbTransfer.Maximum = IsilonTestView.MaxProgress
            pbTransfer.Value = 0
        End If

    End Sub

    Public Sub ReflectPathFound()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectPathFound))
        Else
            cmdInsert.Enabled = Not IsilonTestView.PathFound
        End If

    End Sub

    Public Sub ReflectIsilonPathFound()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectIsilonPathFound))
        Else
            cmdArchiveIsilon.Enabled = Not IsilonTestView.IsilonPathFound
        End If

    End Sub

    Private Sub cmdConnectDB_Click(sender As Object, e As EventArgs) Handles cmdDivaExperInfo.Click

        cmdProcess.Enabled = False
        cmdInsert.Enabled = False
        cmdVerify.Enabled = False
        IsilonTestView.TriggerRetrieveDivaExperInfoEvent()

    End Sub

    Private Sub cmdFcsRunLocation_Click(sender As Object, e As EventArgs) Handles cmdDivaExperLocation.Click

        cmdProcess.Enabled = False
        cmdInsert.Enabled = False
        cmdVerify.Enabled = True
        IsilonTestView.TriggerRetrieveDivaExperLocationEvent()

    End Sub

    Private Sub lstExperiments_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstExperiments.SelectedIndexChanged

        IsilonTestView.CurrentPath = lstExperiments.SelectedItem
        IsilonTestView.TriggerCheckPathEvent()

    End Sub

    Private Sub cmdInsert_Click(sender As Object, e As EventArgs) Handles cmdInsert.Click

        cmdProcess.Enabled = False
        IsilonTestView.TriggerInsertPathEvent()

    End Sub

    Private Sub cmdVerify_Click(sender As Object, e As EventArgs) Handles cmdVerify.Click

        cmdProcess.Enabled = True
        IsilonTestView.TriggerVerifyDivaInfoEvent()

    End Sub

    Private Sub cmdProcess_Click(sender As Object, e As EventArgs) Handles cmdProcess.Click

        IsilonTestView.TriggerProcessPathEvent()

    End Sub

    Private Sub cmdProcessAll_Click(sender As Object, e As EventArgs) Handles cmdProcessAll.Click

        IsilonTestView.TriggerInsertAllPathsEvent()

    End Sub

    Private Sub cmdCheckIsilon_Click(sender As Object, e As EventArgs) Handles cmdCheckIsilon.Click

        IsilonTestView.TriggerCheckIsilonArchiveEvent()

    End Sub

    Private Sub cmdArchiveIsilon_Click(sender As Object, e As EventArgs) Handles cmdArchiveIsilon.Click

        IsilonTestView.TriggerIsilonArchiveEvent()

    End Sub

    Private Sub togMissing_CheckedChanged(sender As Object, e As EventArgs) Handles togMissing.CheckedChanged

        If Not IsilonTestView.DisableFlag Then
            IsilonTestView.MissingFlag = togMissing.Checked
            IsilonTestView.TriggerIsilonMissingFlagEvent()
        End If

    End Sub

    Public Sub ReflectMissingFlag()

        togMissing.Checked = IsilonTestView.MissingFlag

    End Sub

End Class