Public Class frmOperator

    Private mOperatorView = Nothing
    Public ReadOnly Property OperatorView As OperatorView
        Get
            If mOperatorView Is Nothing Then mOperatorView = New OperatorView
            Return mOperatorView
        End Get
    End Property

    Public Sub New(view As OperatorView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mOperatorView = view

    End Sub

    Private Sub frmOperator_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        OperatorView.TriggerLoadEvent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub
    Private Sub lstOperators_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstOperators.SelectedIndexChanged

        OperatorView.CurrentOperator = lstOperators.SelectedItem
        txtOperator.Text = OperatorView.CurrentOperator

        OperatorView.OperatorFlag = True
        cmdAdd.Enabled = Not OperatorView.OperatorFlag
        cmdRemove.Enabled = OperatorView.OperatorFlag
        cmdLeave.Enabled = OperatorView.OperatorFlag

    End Sub

    Private Sub cmdAdd_Click(sender As Object, e As EventArgs) Handles cmdAdd.Click

        OperatorView.TriggerAddEvent

    End Sub

    Public Sub ReflectNIHUsers()

        Dim pos = 0
        lstNIHUsers.Items.Clear()
        For Each item In OperatorView.NIHUserList
            lstNIHUsers.Items.Add(item)
            If item.ToLower = OperatorView.Username.ToLower Then pos = lstNIHUsers.Items.Count - 1
        Next
        lstNIHUsers.SelectedIndex = pos

    End Sub

    Public Sub ReflectOperators()

        Dim pos = 0
        lstOperators.Items.Clear()
        For Each item In OperatorView.OperatorList
            lstOperators.Items.Add(item)
            If item.ToString.ToLower = OperatorView.Username.ToLower Then pos = lstOperators.Items.Count - 1
        Next
        If Not pos = 0 Then lstOperators.SelectedIndex = pos


    End Sub

    Private Sub lstNIHUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstNIHUsers.SelectedIndexChanged

        OperatorView.CurrentUser = lstNIHUsers.SelectedItem
        txtOperator.Text = OperatorView.CurrentUser

        OperatorView.OperatorFlag = OperatorView.OperatorList.Contains(OperatorView.CurrentUser)
        cmdAdd.Enabled = Not OperatorView.OperatorFlag
        cmdRemove.Enabled = False
        cmdLeave.Enabled = False

    End Sub

    Private Sub cmdRemove_Click(sender As Object, e As EventArgs) Handles cmdRemove.Click

        OperatorView.TriggerRemoveEvent()

    End Sub

    Private Sub cmdLeave_Click(sender As Object, e As EventArgs) Handles cmdLeave.Click

        OperatorView.TriggerLeaveEvent

    End Sub

End Class