Public Class frmValidateArchive

    Private mValidateArchiveView = Nothing
    Public ReadOnly Property ValidateArchiveView As ValidateArchiveView
        Get
            If mValidateArchiveView Is Nothing Then mValidateArchiveView = New ValidateArchiveView
            Return mValidateArchiveView
        End Get
    End Property

    Public Sub New(view As ValidateArchiveView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mValidateArchiveView = view

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub ReflectOrderedDateList()

        lstDates.Items.Clear()
        For Each item In ValidateArchiveView.OrderedDateList
            lstDates.Items.Add(item)
        Next
        lstDates.SelectedIndex = ValidateArchiveView.CurrentUserIndex

    End Sub
    Public Sub ReflectOrderedRunList()

        lstRuns.Items.Clear()
        For Each item In ValidateArchiveView.OrderedRunList
            lstRuns.Items.Add(item)
        Next
        lstRuns.SelectedIndex = ValidateArchiveView.CurrentUserIndex

    End Sub

    Public Sub ReflectOrderedUserList()

        lstNIHUsers.Items.Clear()
        For Each item In ValidateArchiveView.OrderedUserList
            lstNIHUsers.Items.Add(item)
        Next
        lstNIHUsers.SelectedIndex = ValidateArchiveView.CurrentUserIndex

    End Sub

    Private Sub lstNIHUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstNIHUsers.SelectedIndexChanged

        ValidateArchiveView.CurrentUser = lstNIHUsers.SelectedItem
        ValidateArchiveView.CurrentUserIndex = lstNIHUsers.SelectedIndex
        ValidateArchiveView.TriggerSelectUserEvent

    End Sub

    Public Sub ReflectUpdateIndex()

        If Not lstNIHUsers.SelectedIndex = ValidateArchiveView.CurrentUserIndex Then lstNIHUsers.SelectedIndex = ValidateArchiveView.CurrentUserIndex
        If Not lstDates.SelectedIndex = ValidateArchiveView.CurrentUserIndex Then lstDates.SelectedIndex = ValidateArchiveView.CurrentUserIndex
        If Not lstRuns.SelectedIndex = ValidateArchiveView.CurrentUserIndex Then lstRuns.SelectedIndex = ValidateArchiveView.CurrentUserIndex

    End Sub

    Private Sub frmValidateArchive_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ValidateArchiveView.TriggerLoadEvent()

    End Sub

    Private Sub cmdSync_Click(sender As Object, e As EventArgs) Handles cmdSync.Click

        ValidateArchiveView.TriggerSyncEvent()

    End Sub

    Public Sub ReflectSynchCommand()

        cmdSync.Enabled = ValidateArchiveView.SynchFlag

    End Sub

    Public Sub ReflectValidateMessage()

        txtStatus.Text = ValidateArchiveView.ValidateMessage

    End Sub

    Public Sub ReflectPaths()

        txtIsilonServer.Text = ValidateArchiveView.IsilonPath
        txtFlowServer.Text = ValidateArchiveView.FlowPath

    End Sub

    Public Sub ReflectReporting()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectReporting))
        Else
            For Each item In ValidateArchiveView.Reporting
                lstReporting.Items.Add(item)
            Next
        End If

    End Sub

End Class
