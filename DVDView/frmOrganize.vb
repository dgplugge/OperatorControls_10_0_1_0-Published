Public Class frmOrganize

    Private mOrganizeView As OrganizeView
    Public Property OrganizeView() As OrganizeView
        Get
            Return mOrganizeView
        End Get
        Set(ByVal value As OrganizeView)
            mOrganizeView = value
        End Set
    End Property

    Public Sub New(view As OrganizeView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        OrganizeView = view

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub frmOrganize_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        OrganizeView.TriggerLoadEvent()

    End Sub
End Class