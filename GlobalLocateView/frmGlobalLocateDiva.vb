Public Class frmGlobalLocateDiva

    Private mGlobalLocateDivaView = Nothing
    Public ReadOnly Property GlobalLocateDivaView As GlobalLocateDivaView
        Get
            If mGlobalLocateDivaView Is Nothing Then mGlobalLocateDivaView = New GlobalLocateDivaView
            Return mGlobalLocateDivaView
        End Get
    End Property

    Public Sub New(view As GlobalLocateDivaView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mGlobalLocateDivaView = view

    End Sub

    Private Sub frmIsilonTest_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        GlobalLocateDivaView.TriggerLoadEvent()

    End Sub

    Private Sub lstUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstUsers.SelectedIndexChanged

        GlobalLocateDivaView.CurrentUser = lstUsers.SelectedItem
        txtUserSearch.Text = GlobalLocateDivaView.CurrentUser

    End Sub


    Public Sub ReflectUsers()

        lstUsers.Items.Clear()
        Dim pos = 0
        For Each item In GlobalLocateDivaView.UserList
            lstUsers.Items.Add(item)
            If GlobalLocateDivaView.CurrentUser = item Then pos = lstUsers.Items.Count - 1
        Next
        lstUsers.SelectedIndex = pos

    End Sub

    Private Sub txtUserSearch_TextChanged(sender As Object, e As EventArgs) Handles txtUserSearch.TextChanged

        GlobalLocateDivaView.CurrentUser = txtUserSearch.Text

    End Sub

    Private Sub cmdSearch_Click(sender As Object, e As EventArgs) Handles cmdSearch.Click

        GlobalLocateDivaView.TriggerSearchEvent

    End Sub

    Private Sub lstRuns_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstRuns.SelectedIndexChanged

        GlobalLocateDivaView.CurrentRun = lstRuns.SelectedItem
        GlobalLocateDivaView.TriggerSelectRunEvent()

    End Sub

    Public Sub ReflectRuns()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRuns))
        Else
            lstRuns.Items.Clear()
            For Each item In GlobalLocateDivaView.RunList
                lstRuns.Items.Add(item)
            Next
            If Not GlobalLocateDivaView.RunList.Count = 0 Then lstRuns.SelectedIndex = GlobalLocateDivaView.RunList.Count - 1
        End If


    End Sub

    Public Sub ReflectDatabases()

        lstDatabases.Items.Clear()
        For Each item In GlobalLocateDivaView.DatabaseList
            lstDatabases.Items.Add(item)
        Next
        If Not GlobalLocateDivaView.DatabaseList.Count = 0 Then lstDatabases.SelectedIndex = 0

    End Sub
    Private Sub lstDatabases_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstDatabases.SelectedIndexChanged

        GlobalLocateDivaView.DatabaseListIndex = lstDatabases.SelectedIndex

    End Sub

    Public Sub ReflectPaths()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectPaths))
        Else
            lstFullRunname.Items.Clear()
            For Each item In GlobalLocateDivaView.PathList
                lstFullRunname.Items.Add(System.IO.Path.GetFileNameWithoutExtension(item))
            Next
        End If

    End Sub

End Class