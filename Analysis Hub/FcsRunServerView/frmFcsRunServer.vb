Public Class frmFcsRunServer

    Private mFcsRunServerView As FcsRunServerView
    Public Property FcsRunServerView() As FcsRunServerView
        Get
            Return mFcsRunServerView
        End Get
        Set(ByVal value As FcsRunServerView)
            mFcsRunServerView = value
        End Set
    End Property

    Public Sub New(view As FcsRunServerView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        FcsRunServerView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub frmFcsRunServer_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

End Class
