Public Class frmOperatorControls

    Private mOperatorControlsView As OperatorControlsView
    Public Property OperatorControlsView() As OperatorControlsView
        Get
            Return mOperatorControlsView
        End Get
        Set(ByVal value As OperatorControlsView)
            mOperatorControlsView = value
        End Set
    End Property

    Public Sub New(view As OperatorControlsView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        OperatorControlsView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Public Sub ReflectVersion()

        Me.Text = OperatorControlsView.Version

    End Sub

    Private Sub frmOperatorControls_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        OperatorControlsView.Form.ReflectVersion()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub ValidateTester()

        OperatorControlsView.ForcedBetaTesterFlag = AltDown
        mAltDown = False

    End Sub

    ' Event only raised when non-modifier key Is pressed
    Private Sub cmdRunTracker_Click(sender As Object, e As EventArgs) Handles cmdRunTracker.Click

        ValidateTester()
        OperatorControlsView.TriggerRunTrackerEvent()

    End Sub

    Private mAltDown As Boolean = False
    Public ReadOnly Property AltDown() As Boolean
        Get
            Return mAltDown
        End Get
    End Property

    Private Sub cmdRunTracker_KeyUp(sender As Object, e As KeyEventArgs) Handles cmdRunTracker.KeyUp

        mAltDown = False

    End Sub

    ' Event raised as soon as shift Is pressed
    Private Sub cmdRunTracker_Keydown(sender As Object, e As KeyEventArgs) Handles cmdRunTracker.KeyDown

        mAltDown = e.Alt

    End Sub

    '    Private Sub cmdRunTracker_Click(sender As Object, e As EventArgs) Handles cmdRunTracker.Click
    '
    '
    '        OperatorControlsView.TriggerRunTrackerEvent()
    '
    '    End Sub

    Private Sub cmdFcsUpload_Click(sender As Object, e As EventArgs) Handles cmdFcsUpload.Click

        OperatorControlsView.TriggerFcsUploadEvent()

    End Sub

    Private Sub cmdDivaArchive_Click(sender As Object, e As EventArgs) Handles cmdDivaArchive.Click

        '        OperatorControlsView.TriggerDivaArchiveEvent()
        OperatorControlsView.TriggerDBArchiveEvent()

    End Sub

    Private Sub cmdDivaRestore_Click(sender As Object, e As EventArgs) Handles cmdDivaRestore.Click

        '        OperatorControlsView.TriggerDivaRestoreEvent()
        OperatorControlsView.TriggerDBRestoreEvent()

    End Sub

    Private Sub cmdServerData_Click(sender As Object, e As EventArgs)

        OperatorControlsView.TriggerServerDataEvent()

    End Sub

    Private Sub cmdDVDUpload_Click(sender As Object, e As EventArgs)

        OperatorControlsView.TriggerDVDUploadEvent()

    End Sub

    Private Sub cmdTeamIssues_Click(sender As Object, e As EventArgs) Handles cmdTeamIssues.Click

        OperatorControlsView.TriggerTeamIssuesEvent()

    End Sub

    Private Sub cmdDVD_Click(sender As Object, e As EventArgs) Handles cmdDVD.Click

        OperatorControlsView.TriggerDVDBackupEvent()

    End Sub

    Private Sub cmdAppointments_Click(sender As Object, e As EventArgs) Handles cmdAppointments.Click

        OperatorControlsView.TriggerAppointmentsEvent()

    End Sub

    Private Sub cmdReports_Click(sender As Object, e As EventArgs) Handles cmdReports.Click

        OperatorControlsView.TriggerReportsEvent()

    End Sub

    Private Sub cmdApps_Click(sender As Object, e As EventArgs) Handles cmdApps.Click

        OperatorControlsView.TriggerAppsEvent()

    End Sub

End Class
