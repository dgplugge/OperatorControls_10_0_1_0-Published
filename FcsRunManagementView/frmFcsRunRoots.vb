Public Class frmFcsRunRoots

    Private mFcsRunRootsView = Nothing
    Public ReadOnly Property FcsRunRootsView As FcsRunRootsView
        Get
            If mFcsRunRootsView Is Nothing Then mFcsRunRootsView = New FcsRunRootsView
            Return mFcsRunRootsView
        End Get
    End Property

    Public Sub New(view As FcsRunRootsView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mFcsRunRootsView = view

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub ReflectDataTable()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDataTable))
        Else
            dgvDBTable.DataSource = FcsRunRootsView.MyDataTable
        End If

    End Sub

    Private Sub frmFcsRunRoots_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        FcsRunRootsView.TriggerLoadEvent()

    End Sub

End Class
