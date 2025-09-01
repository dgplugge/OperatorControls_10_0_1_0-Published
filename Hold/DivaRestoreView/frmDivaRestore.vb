Public Class frmDivaRestore

    Private mDivaRestoreView As DivaRestoreView
    Public Property DivaRestoreView() As DivaRestoreView
        Get
            Return mDivaRestoreView
        End Get
        Set(ByVal value As DivaRestoreView)
            mDivaRestoreView = value
        End Set
    End Property

    Public Sub New(view As DivaRestoreView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        DivaRestoreView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub


    Private Sub frmDivaRestore_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        DivaRestoreView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectYears()

        Dim pos = 0
        lstYears.Items.Clear()
        For Each item In DivaRestoreView.YearsList
            lstYears.Items.Add(item)
            If DivaRestoreView.CurrentYear = item Then pos = lstYears.Items.Count - 1
        Next
        lstYears.SelectedIndex = pos

    End Sub

    Private Sub cmdRestore_Click(sender As Object, e As EventArgs) Handles cmdRestore.Click

    End Sub

End Class
