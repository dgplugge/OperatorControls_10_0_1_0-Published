Public Class frmModifyExper

    Private mModifyExperView = Nothing
    Public ReadOnly Property ModifyExperView As ModifyExperView
        Get
            If mModifyExperView Is Nothing Then mModifyExperView = New ModifyExperView
            Return mModifyExperView
        End Get
    End Property

    Public Sub New(view As ModifyExperView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mModifyExperView = view

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub ConvertRun(ByVal run As Integer)

        ModifyExperView.Rxxxxx = (String.Format("R{0:D5}", CInt(run)))

    End Sub

    Private Sub frmModifyExper_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtLocalPath.Text = ModifyExperView.ExperPath
        txtRxxxxx.Enabled = False
        txtRunNum.Text = ModifyExperView.RunNum

    End Sub

    Private Sub txtRunNum_TextChanged(sender As Object, e As EventArgs) Handles txtRunNum.TextChanged

        Dim runnum = 0
        If Long.TryParse(txtRunNum.Text, runnum) Then
            ModifyExperView.RunNum = runnum
            ConvertRun(runnum)
            txtRxxxxx.Text = ModifyExperView.Rxxxxx
        End If


    End Sub

End Class