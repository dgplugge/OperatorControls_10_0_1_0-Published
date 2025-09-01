Public Class frmMainExperInfo

    Private mMainExperInfoView As MainExperInfoView
    Public Property MainExperInfoView() As MainExperInfoView
        Get
            Return mMainExperInfoView
        End Get
        Set(ByVal value As MainExperInfoView)
            mMainExperInfoView = value
        End Set
    End Property

    Public Sub New(view As MainExperInfoView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        MainExperInfoView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub


    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub frmMainExperInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'ExperInfoDataSet.FullDivaTable' table. You can move, or remove it, as needed.
        Me.FullDivaTableTableAdapter.FillByTop12(Me.ExperInfoDataSet.FullDivaTable)

    End Sub

    Private Sub FillByTop12ToolStripButton_Click(sender As Object, e As EventArgs) Handles FillByTop12ToolStripButton.Click
        Try
            Me.FullDivaTableTableAdapter.FillByTop12(Me.ExperInfoDataSet.FullDivaTable)
        Catch ex As System.Exception
            System.Windows.Forms.MessageBox.Show(ex.Message)
        End Try

    End Sub

    Public Sub ReflectCurrentDivaPath()

        txtDivaPath.Text = MainExperInfoView.CurrentDivaPath

    End Sub

    Private Sub dgvDivaInfo_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgvDivaInfo.CurrentCellChanged

        Try
            MainExperInfoView.CurrentRow = dgvDivaInfo.SelectedCells.Item(0).RowIndex
            MainExperInfoView.CurrentDivaPath =
            DirectCast(ExperInfoDataSet.FullDivaTable.Rows.Item(MainExperInfoView.CurrentRow),
            ExperInfoView.ExperInfoDataSet.FullDivaTableRow).DivaPath
            MainExperInfoView.TriggerSelectDivaPathEvent()
        Catch ex As Exception

        End Try

    End Sub

    Public Sub ReflectExperInfoDataTable()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectExperInfoDataTable))
        Else
            dgvExperInfo.DataSource = MainExperInfoView.ExperInfoDataTable
        End If

    End Sub
End Class