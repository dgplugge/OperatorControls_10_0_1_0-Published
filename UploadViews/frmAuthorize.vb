Public Class frmAuthorize

    Private mAuthorizeView As AuthorizeView
    Public Property AuthorizeView() As AuthorizeView
        Get
            Return mAuthorizeView
        End Get
        Set(ByVal value As AuthorizeView)
            mAuthorizeView = value
        End Set
    End Property

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Public Sub New(view As AuthorizeView)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        AuthorizeView = view

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub frmAuthorize_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdAuth.Enabled = False
        AuthorizeView.TriggerLoadEvent()

    End Sub

    Private Sub lstOperators_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstOperators.SelectedIndexChanged

        AuthorizeView.CurrentOperator = lstOperators.SelectedItem

    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged

        AuthorizeView.CurrentPassword = txtPassword.Text
        cmdAuth.Enabled = Not txtPassword.Text.Length = 0 And Not lstOperators.SelectedIndex = -1

    End Sub

    Private Sub cmdAuth_Click(sender As Object, e As EventArgs) Handles cmdAuth.Click

        AuthorizeView.TriggerAuthorizeEvent()

    End Sub

    Public Sub ReflectOperators()

        lstOperators.Items.Clear()
        For Each item In AuthorizeView.Operators
            lstOperators.Items.Add(item)
        Next

    End Sub

    Public Sub ReflectStatus()

        txtStatus.Text = AuthorizeView.Status

    End Sub
End Class