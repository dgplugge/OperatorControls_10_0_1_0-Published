Public Class frmOverlay

    Private mOverlayView As OverlayView
    Public Property OverlayView() As OverlayView
        Get
            Return mOverlayView
        End Get
        Set(ByVal value As OverlayView)
            mOverlayView = value
        End Set
    End Property

    Public Sub New(view As OverlayView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        OverlayView = view

    End Sub

    Private Sub frmOverlay_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

    End Sub

End Class