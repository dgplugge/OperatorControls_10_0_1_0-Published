Public Class frmReservedRuns

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private mReservedRunsView As ReservedRunsView
    Public Property ReservedRunsView As ReservedRunsView
        Get
            Return mReservedRunsView
        End Get
        Set(value As ReservedRunsView)
            mReservedRunsView = value
        End Set
    End Property

    Public Sub New(view As ReservedRunsView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mReservedRunsView = view

    End Sub

    Private Sub frmReservedRuns_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ReservedRunsView.TriggerLoadEvent()

    End Sub

    Private Sub cmdScanReserved_Click(sender As Object, e As EventArgs) Handles cmdScanReserved.Click

        ReservedRunsView.TriggerScanReservedEvent

    End Sub

    Private Sub cmdFcsRuns_Click(sender As Object, e As EventArgs) Handles cmdFcsRuns.Click

        ReservedRunsView.TriggerScanFcsRunsEvent()

    End Sub
End Class