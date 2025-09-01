Public Class frmServerLocalMenu

    Private mServerLocalMenuView As ServerLocalMenuView
    Public Property ServerLocalMenuView() As ServerLocalMenuView
        Get
            Return mServerLocalMenuView
        End Get
        Set(ByVal value As ServerLocalMenuView)
            mServerLocalMenuView = value
        End Set
    End Property

    Public Sub New(view As ServerLocalMenuView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ServerLocalMenuView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub frmServerLocalMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Text = ServerLocalMenuView.Computer
        ServerLocalMenuView.TriggerLoadEvent()

    End Sub

    Private Sub cmdScanLocalDiva_Click(sender As Object, e As EventArgs) Handles cmdScanLocalDiva.Click

        ServerLocalMenuView.TriggerLocalDivaScanEvent()

    End Sub

    Private Sub cmdScanLocalFcs_Click(sender As Object, e As EventArgs) Handles cmdScanLocalFcs.Click

        ServerLocalMenuView.TriggerLocalFcsScanEvent()

    End Sub

    Private Sub cmdTransLocalFcs_Click(sender As Object, e As EventArgs) Handles cmdTransLocalFcs.Click

        ServerLocalMenuView.TriggerTransLocalFcsEvent

    End Sub

End Class