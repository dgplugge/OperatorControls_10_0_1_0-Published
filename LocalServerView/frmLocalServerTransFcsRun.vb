Public Class frmLocalServerTransFcsRun

    Private mLocalServerTransFcsRunView As LocalServerTransFcsRunView
    Public Property LocalServerTransFcsRunView() As LocalServerTransFcsRunView
        Get
            Return mLocalServerTransFcsRunView
        End Get
        Set(ByVal value As LocalServerTransFcsRunView)
            mLocalServerTransFcsRunView = value
        End Set
    End Property

    Public Sub New(view As LocalServerTransFcsRunView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        LocalServerTransFcsRunView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub



End Class