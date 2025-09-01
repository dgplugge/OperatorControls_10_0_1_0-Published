Public Class frmDatabaseConfig

    Private mDatabaseConfigView As DatabaseConfigView
    Public Property DatabaseConfigView() As DatabaseConfigView
        Get
            Return mDatabaseConfigView
        End Get
        Set(ByVal value As DatabaseConfigView)
            mDatabaseConfigView = value
        End Set
    End Property

    Public Sub New(view As DatabaseConfigView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        DatabaseConfigView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub frmDatabaseConfig_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        DatabaseConfigView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectTableList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectTableList))
        Else
            lstDBTables.Items.Clear()

            For Each item In DatabaseConfigView.TableList
                lstDBTables.Items.Add(item)
            Next
            lstDBTables.SelectedIndex = 0

        End If

    End Sub

    Private Sub cmdOpenTable_Click(sender As Object, e As EventArgs) Handles cmdOpenTable.Click

        DatabaseConfigView.TriggerLoadTableEvent()

    End Sub

    Private Sub lstDBTables_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstDBTables.SelectedIndexChanged

        DatabaseConfigView.CurrentTable = lstDBTables.SelectedItem

    End Sub
End Class