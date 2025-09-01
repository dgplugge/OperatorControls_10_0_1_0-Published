Public Class frmServerData

    Private mServerDataView As ServerDataView
    Public Property ServerDataView() As ServerDataView
        Get
            Return mServerDataView
        End Get
        Set(ByVal value As ServerDataView)
            mServerDataView = value
        End Set
    End Property

    Public Sub New(view As ServerDataView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ServerDataView = view

    End Sub

    Private Sub frmServerData_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtSource.Text = ServerDataView.SourceRoot
        ServerDataView.TriggerLoadEvent()
        cmdScanServer.Enabled = False

    End Sub

    Public Sub ReflectListItem()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectListItem))
        Else
            lstSourceList.Items.Add(ServerDataView.CurrentSpec)
        End If

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub txtSource_TextChanged(sender As Object, e As EventArgs) Handles txtSource.TextChanged

        cmdScanRoot.Enabled = System.IO.Directory.Exists(txtSource.Text)
        If cmdScanRoot.Enabled Then ServerDataView.SourceRoot = txtSource.Text

    End Sub

    Private Sub cmdScan_Click(sender As Object, e As EventArgs) Handles cmdScanRoot.Click

        ServerDataView.TriggerSourceScanEvent()

    End Sub
    Private Sub lstSourceList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstSourceList.MouseClick

        ServerDataView.CurrentExperiment = sender.SelectedItem
        ServerDataView.TriggerCurrentExperEvent()

    End Sub

    Public Sub ReflectCurrentExper()

        txtDivaSource.Text = ServerDataView.CurrentExperiment
        txtSubPath.Text = ServerDataView.ExperSubPath
        cmdVerify.Enabled = False
        cmdScanServer.Enabled = True

    End Sub

    Private Sub cmdScanServer_Click(sender As Object, e As EventArgs) Handles cmdScanServer.Click

        lstEmpty.Items.Clear()
        lstExisting.Items.Clear()
        ServerDataView.TriggerTargetScanEvent

    End Sub

    Public Sub ReflectExisting()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectExisting))
        Else
            lstExisting.Items.Add(ServerDataView.CurrentExisting)
        End If

    End Sub

    Public Sub ReflectEmpty()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectEmpty))
        Else
            lstEmpty.Items.Add(ServerDataView.CurrentEmpty)
        End If

    End Sub

    Private Sub cmdVerify_Click(sender As Object, e As EventArgs) Handles cmdVerify.Click

        ServerDataView.TriggerVerifyEvent

    End Sub

    Public Sub ReflectVerifyCommand()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectVerifyCommand))
        Else
            cmdVerify.Enabled = ServerDataView.VerifyFlag
        End If

    End Sub
End Class
