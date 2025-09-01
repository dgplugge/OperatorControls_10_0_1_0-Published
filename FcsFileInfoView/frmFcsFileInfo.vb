Public Class frmFcsFileInfo

    Private mFcsFileInfoView As FcsFileInfoView
    Public Property FcsFileInfoView As FcsFileInfoView
        Get
            Return mFcsFileInfoView
        End Get
        Set(value As FcsFileInfoView)
            mFcsFileInfoView = value
        End Set
    End Property

    Public Sub New(view As FcsFileInfoView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mFcsFileInfoView = view

    End Sub

    Private Sub frmFcsFileInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        FcsFileInfoView.TriggerLoadEvent()
        togLocal.Checked = False

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub ReflectFileSpec()

        txtFileSpec.Text = FcsFileInfoView.CurrentDisplayFcsSpec

    End Sub

    Public Sub ReflectPrefix()

        txtPrefix.Text = FcsFileInfoView.Prefix

    End Sub

    Public Sub ReflectVersion()

        txtVersion.Text = FcsFileInfoView.Version

    End Sub

    Public Sub ReflectPointerList()

        If FcsFileInfoView.PointerList.Count = 4 Then
            txtHeaderStart.Text = FcsFileInfoView.PointerList(0)
            txtHeaderEnd.Text = FcsFileInfoView.PointerList(1)
            txtDataStart.Text = FcsFileInfoView.PointerList(2)
            txtDataEnd.Text = FcsFileInfoView.PointerList(3)
        Else
            txtStatus.Text = "Pointer Error"
        End If


    End Sub

    Public Sub ReflectStatus()

        txtStatus.Text = FcsFileInfoView.StatusMessage

    End Sub

    Public Sub ReflectLocalRunList()

        lstLocalRuns.Items.Clear()
        If Not FcsFileInfoView.LocalRxxxxxList.Count = 0 Then
            For Each item In FcsFileInfoView.LocalRxxxxxList
                lstLocalRuns.Items.Add(item)
            Next
            lstLocalRuns.SelectedIndex = FcsFileInfoView.LocalRxxxxxList.Count - 1
        End If

    End Sub

    Private Sub lstLocalRuns_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstLocalRuns.SelectedIndexChanged

        FcsFileInfoView.CurrentLocalRxxxxx = lstLocalRuns.SelectedItem
        FcsFileInfoView.CurrentLocalRunIndex = lstLocalRuns.SelectedIndex
        FcsFileInfoView.TriggerSelectLocalRun()


    End Sub

    Private Sub lstLocalFiles_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstLocalFiles.SelectedIndexChanged

        FcsFileInfoView.CurrentLocalFile = lstLocalFiles.SelectedItem
        FcsFileInfoView.CurrentLocalFileIndex = lstLocalFiles.SelectedIndex
        FcsFileInfoView.TriggerSelectLocalFile()

    End Sub

    Public Sub ReflectLocalFileList()

        lstLocalFiles.Items.Clear()
        If Not FcsFileInfoView.LocalFileNameList.Count = 0 Then
            For Each item In FcsFileInfoView.LocalFileNameList
                lstLocalFiles.Items.Add(item)
            Next
            lstLocalFiles.SelectedIndex = 0
        End If

    End Sub

    Private Sub togLocal_CheckedChanged(sender As Object, e As EventArgs) Handles togLocal.CheckedChanged

        togServer.Checked = Not togLocal.Checked
        FcsFileInfoView.LocalFlag = togLocal.Checked

    End Sub

    Public Sub SetServerFlag()

        togServer.Checked = True

    End Sub

    Private Sub togServer_CheckedChanged(sender As Object, e As EventArgs) Handles togServer.CheckedChanged

        togLocal.Checked = Not togServer.Checked
        FcsFileInfoView.LocalFlag = togLocal.Checked
        FcsFileInfoView.TriggerDisplayFileEvent()

    End Sub

    Public Sub ReflectUniqueServers()

        lstUniqueServers.Items.Clear()
        Dim pos = FcsFileInfoView.UniqueServers.Count - 1
        If Not FcsFileInfoView.UniqueServers.Count = 0 Then
            For Each item In FcsFileInfoView.UniqueServers
                lstUniqueServers.Items.Add(item)
                If item.ToLower = FcsFileInfoView.UniqueServer.ToString.ToLower Then pos = lstUniqueServers.Items.Count - 1
            Next
            lstUniqueServers.SelectedIndex = pos
        End If

    End Sub

    Public Sub ReflectServerRuns()

        lstServerRuns.Items.Clear()
        Dim pos = 0
        If Not FcsFileInfoView.ServerRunList.Count = 0 Then
            For Each item In FcsFileInfoView.ServerRunList
                lstServerRuns.Items.Add(item)
                If item.Contains("R00014") Then pos = lstServerRuns.Items.Count - 1
            Next
            lstServerRuns.SelectedIndex = pos
        End If

    End Sub


    Private mCurrentUsername As String = Environment.UserName
    Public Property CurrentUsername() As String
        Get
            Return mCurrentUsername
        End Get
        Set(ByVal value As String)
            mCurrentUsername = value
        End Set
    End Property

    Public Sub ReflectUsers()

        Dim pos = 0
        lstNihUsers.Items.Clear()
        For Each item In FcsFileInfoView.UserList
            lstNihUsers.Items.Add(item)
            '            If item.ToLower = CurrentUsername.ToLower Then pos = lstNihUsers.Items.Count - 1
            If item.ToLower.Contains("deng") Then pos = lstNihUsers.Items.Count - 1
        Next
        lstNihUsers.SelectedIndex = pos

    End Sub

    Private Sub lstServerRoots_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstUniqueServers.SelectedIndexChanged

        FcsFileInfoView.UniqueServer = lstUniqueServers.SelectedItem
        FcsFileInfoView.TriggerChangeUserServerEvent()

    End Sub

    Private Sub lstNihUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstNihUsers.SelectedIndexChanged

        FcsFileInfoView.CurrentUser = lstNihUsers.SelectedItem
        FcsFileInfoView.TriggerChangeUserServerEvent()

    End Sub

    Private Sub lstServerRuns_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstServerRuns.SelectedIndexChanged

        FcsFileInfoView.CurrentServerRun = lstServerRuns.SelectedItem
        FcsFileInfoView.CurrentServerRunIndex = lstServerRuns.SelectedIndex
        FcsFileInfoView.TriggerSelectServerRunEvent()

    End Sub

    Private Sub lstServerFiles_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstServerFiles.SelectedIndexChanged

        FcsFileInfoView.CurrentServerFile = lstServerFiles.SelectedItem
        FcsFileInfoView.CurrentServerFileIndex = lstServerFiles.SelectedIndex
        FcsFileInfoView.TriggerSelectServerFileEvent()

    End Sub

    Public Sub ReflectServerFileList()

        lstServerFiles.Items.Clear()
        If Not FcsFileInfoView.ServerFileNameList.Count = 0 Then
            For Each item In FcsFileInfoView.ServerFileNameList
                lstServerFiles.Items.Add(item)
            Next
            lstServerFiles.SelectedIndex = 0
        End If

    End Sub

    Public Sub SetLocalFlag()

        togLocal.Checked = True

    End Sub

    Public Sub Reflect3Data()

        txtBeginData.Text = FcsFileInfoView.BeginData
        txtEndData.Text = FcsFileInfoView.EndData

    End Sub

    Public Sub ReflectHeader()

        lstKeywords.Items.Clear()
        lstValues.Items.Clear()
        Dim pos = 0
        For Each item As DictionaryEntry In FcsFileInfoView.Header
            lstKeywords.Items.Add(item.Key)
            lstValues.Items.Add(item.Value)
            If item.Key = "$TOT" Then pos = lstKeywords.Items.Count - 1
        Next
        lstKeywords.SelectedIndex = pos

    End Sub

    Private Sub lstKeywords_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstKeywords.SelectedIndexChanged

        lstValues.SelectedIndex = lstKeywords.SelectedIndex

    End Sub

    Public Sub ReflectFcsData()

        lstHexData.Clear()
        lstNumber.Clear()
        For Each item In FcsFileInfoView.ByteStringArray
            lstHexData.AppendText(item & Environment.NewLine)
        Next
        For Each item In FcsFileInfoView.DataArray
            lstNumber.AppendText(item & Environment.NewLine)
        Next

    End Sub

    Private Sub cmdPlot_Click(sender As Object, e As EventArgs) Handles cmdPlot.Click

        FcsFileInfoView.TriggerDataPlotRunEvent

    End Sub

End Class
