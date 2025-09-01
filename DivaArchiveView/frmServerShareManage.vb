Public Class frmServerShareManage

    Private mServerShareManageView As ServerShareManageView
    Public Property ServerShareManageView As ServerShareManageView
        Get
            Return mServerShareManageView
        End Get
        Set(value As ServerShareManageView)
            mServerShareManageView = value
        End Set
    End Property

    Public Sub New(view As ServerShareManageView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mServerShareManageView = view

    End Sub

    Private Sub frmServerShareManage_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ServerShareManageView.TriggerLoadEvent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub cmdOpenLocal_Click(sender As Object, e As EventArgs) Handles cmdOpenLocal.Click

        Dim file = System.IO.Path.Combine(ServerShareManageView.LocalConfigPath, ServerShareManageView.CurrentLocalConfig)
        Dim results = Shell("C:\Program Files\TextPad 8\TextPad.exe " & file, vbNormalFocus)

    End Sub

    Public Sub ReflectLocalList()

        lstLocalConfig.Items.Clear()
        For Each item In ServerShareManageView.LocalConfigList
            lstLocalConfig.Items.Add(item)
        Next
        lstLocalConfig.SelectedIndex = 0

    End Sub

    Public Sub ReflectServerList()

        lstServerConfigList.Items.Clear()
        For Each item In ServerShareManageView.ServerConfigList
            lstServerConfigList.Items.Add(item)
        Next
        lstServerConfigList.SelectedIndex = 0

    End Sub

    Private Sub lstLocalConfig_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstLocalConfig.SelectedIndexChanged

        ServerShareManageView.CurrentLocalConfig = lstLocalConfig.SelectedItem

    End Sub

    Private Sub cmdServerOpen_Click(sender As Object, e As EventArgs) Handles cmdServerOpen.Click

        Dim file = System.IO.Path.Combine(ServerShareManageView.ServerConfigPath, ServerShareManageView.CurrentServerConfig)
        Dim results = Shell("C:\Program Files\TextPad 8\TextPad.exe " & file, vbNormalFocus)

    End Sub

    Private Sub lstServerConfigList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstServerConfigList.SelectedIndexChanged

        ServerShareManageView.CurrentServerConfig = lstServerConfigList.SelectedItem

    End Sub

    Private Sub cmdServerDelete_Click(sender As Object, e As EventArgs) Handles cmdServerDelete.Click

        Dim file = System.IO.Path.Combine(ServerShareManageView.ServerConfigPath, ServerShareManageView.CurrentServerConfig)
        System.IO.File.Delete(file)
        ServerShareManageView.TriggerDeleteEvent()

    End Sub

    Private Sub cmdDeleteLocal_Click(sender As Object, e As EventArgs) Handles cmdDeleteLocal.Click

        Dim file = System.IO.Path.Combine(ServerShareManageView.LocalConfigPath, ServerShareManageView.CurrentLocalConfig)
        System.IO.File.Delete(file)
        ServerShareManageView.TriggerDeleteEvent

    End Sub
End Class