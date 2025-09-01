Imports System.Windows.Forms

Public Class frmIsilonTable

    Private mIsilonTableView = Nothing
    Public ReadOnly Property IsilonTableView As IsilonTableView
        Get
            If mIsilonTableView Is Nothing Then mIsilonTableView = New IsilonTableView
            Return mIsilonTableView
        End Get
    End Property

    Public Sub New(view As IsilonTableView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mIsilonTableView = view

    End Sub

    Private Sub frmIsilonTable_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        IsilonTableView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectDataTable()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDataTable))
        Else
            dgvDBTable.DataSource = IsilonTableView.MyDataTable
        End If

    End Sub


End Class