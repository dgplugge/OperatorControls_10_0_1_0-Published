Public Class frmAnalysisHub

    Private mAnalysisHubView As AnalysisHubView
    Public Property AnalysisHubView() As AnalysisHubView
        Get
            Return mAnalysisHubView
        End Get
        Set(ByVal value As AnalysisHubView)
            mAnalysisHubView = value
        End Set
    End Property

    Public Sub New(view As AnalysisHubView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        AnalysisHubView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Public Sub ReflectVersion()

        Me.Text = AnalysisHubView.Version

    End Sub

    Private Sub frmOperatorControls_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        AnalysisHubView.Form.ReflectVersion()

    End Sub

    Private Sub cmdFlowControl_Click(sender As Object, e As EventArgs) Handles cmdFlowControl.Click

        AnalysisHubView.TriggerFlowControlEvent()

    End Sub

    Private Sub cmdProtocolEditor_Click(sender As Object, e As EventArgs) Handles cmdProtocolEditor.Click

        AnalysisHubView.TriggerProtocolEditorEvent()

    End Sub

    Private Sub cmdCropper_Click(sender As Object, e As EventArgs) Handles cmdCropper.Click

        AnalysisHubView.TriggerCropperEvent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub cmdEnvironment_Click(sender As Object, e As EventArgs) Handles cmdEnvironment.Click

        AnalysisHubView.TriggerEnvironmentEvent()

    End Sub

    Private Sub cmdDataSync_Click(sender As Object, e As EventArgs) Handles cmdWorkSync.Click

        AnalysisHubView.TriggerWorkSyncEvent()

    End Sub

    Private Sub cmdDataSync_Click_1(sender As Object, e As EventArgs) Handles cmdDataSync.Click

        AnalysisHubView.TriggerDataSyncEvent()

    End Sub

    Private Sub cmdDataDownload_Click(sender As Object, e As EventArgs) Handles cmdDataDownload.Click

        AnalysisHubView.TriggerDataDownloadEvent

    End Sub

End Class
