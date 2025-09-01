Public Class frmTestControl

    Private mTestControlView = Nothing
    Public ReadOnly Property TestControlView As TestControlView
        Get
            If mTestControlView Is Nothing Then mTestControlView = New TestControlView
            Return mTestControlView
        End Get
    End Property

    Public Sub New(view As TestControlView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mTestControlView = view

    End Sub

    Private Sub frmIsilonTable_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'FcsRunRootInfoDataSet.FcsRunRootInfo' table. You can move, or remove it, as needed.

        TestControlView.TriggerLoadEvent()

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'DataSetFlowControl.FcsRunRootInfo' table. You can move, or remove it, as needed.
        Me.FcsRunRootInfoTableAdapter.FillByUploadFlag(Me.DataSetFlowControl.FcsRunRootInfo)

    End Sub

    Private Sub lstUploadPaths_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstUploadPaths.SelectedIndexChanged

    End Sub
End Class
