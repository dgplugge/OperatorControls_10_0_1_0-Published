Public Class frmAdminHub

    Private mAdminHubView As AdminHubView
    Public Property AdminHubView() As AdminHubView
        Get
            Return mAdminHubView
        End Get
        Set(ByVal value As AdminHubView)
            mAdminHubView = value
        End Set
    End Property

    Public Sub New(view As AdminHubView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        AdminHubView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Public Sub ReflectVersion()

        Me.Text = AdminHubView.Version

    End Sub

    Private Sub frmAdminHub_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdServers.Enabled = AdminHubView.ServerFlag
        AdminHubView.Form.ReflectVersion()
        AdminHubView.TriggerLoadEvent()

    End Sub

    Private Sub cmdFcsUpload_Click(sender As Object, e As EventArgs) Handles cmdFcsUpload.Click

        AdminHubView.TriggerFcsConfigEvent

    End Sub

    Private Sub cmdDivaArchive_Click(sender As Object, e As EventArgs) Handles cmdDivaArchive.Click

        AdminHubView.TriggerDivaConfigEvent()

    End Sub

    Private Sub cmdRunTracker_Click(sender As Object, e As EventArgs) Handles cmdRunTracker.Click

        AdminHubView.TriggerTrackerConfigEvent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub cmdIsilonRestore_Click(sender As Object, e As EventArgs) Handles cmdIsilonRestore.Click

        AdminHubView.TriggerDatabaseConfigEvent

    End Sub

    Private Sub cmdUsers_Click(sender As Object, e As EventArgs) Handles cmdUsers.Click

        AdminHubView.TriggerUserAdminEvent()

    End Sub

    Private Sub cmdAppointments_Click(sender As Object, e As EventArgs) Handles cmdAppointments.Click

        AdminHubView.TriggerScheduleEvent

    End Sub

    Private Sub cmdServers_Click(sender As Object, e As EventArgs) Handles cmdServers.Click

        AdminHubView.TriggerServersEvent()

    End Sub
    Private Sub cmdChecksums_Click(sender As Object, e As EventArgs) Handles cmdChecksums.Click

        AdminHubView.TriggerChecksumsEvent()

    End Sub

End Class
