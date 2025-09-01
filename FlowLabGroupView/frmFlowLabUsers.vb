Public Class frmFlowLabUsers

    Private mFlowLabUsersView = Nothing
    Public ReadOnly Property FlowLabUsersView As FlowLabUsersView
        Get
            If mFlowLabUsersView Is Nothing Then mFlowLabUsersView = New FlowLabUsersView
            Return mFlowLabUsersView
        End Get
    End Property

    Public Sub New(view As FlowLabUsersView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mFlowLabUsersView = view

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub cmdUpdate_Click(sender As Object, e As EventArgs) Handles cmdUpdate.Click

        FlowLabUsersView.TriggerUpdateEvent()

    End Sub

    Public Sub ReflectUsersList()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectUsersList))
        Else
            lstUsers.Items.Clear()
            For Each item In FlowLabUsersView.UserList
                lstUsers.Items.Add(item)
            Next
        End If

    End Sub

    Private Sub frmFlowLabUsers_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        FlowLabUsersView.TriggerLoadEvent()

    End Sub

    Private Sub lstUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstUsers.SelectedIndexChanged

        FlowLabUsersView.UserIndex = lstUsers.SelectedIndex
        FlowLabUsersView.CurrentUser = lstUsers.SelectedItem
        txtFirstName.Text = FlowLabUsersView.UserInfoList(FlowLabUsersView.UserIndex).Firstname
        TxtLastname.Text = FlowLabUsersView.UserInfoList(FlowLabUsersView.UserIndex).Lastname

        If Not lstAssignedPI.SelectedIndex = FlowLabUsersView.UserIndex Then lstAssignedPI.SelectedIndex = FlowLabUsersView.UserIndex
        lstAssignedPI.TopIndex = lstUsers.TopIndex

    End Sub

    Private Sub lstLab_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstPrimaryList.SelectedIndexChanged

        Dim first = ""
        Dim last = ""
        FlowLabUsersView.CurrentLabName = lstPrimaryList.SelectedItem
        If Not lstPrimaryList.SelectedIndex = 0 Then
            Dim info = (From row In FlowLabUsersView.UserInfoList
                        Where row.Username.Trim = FlowLabUsersView.CurrentLabName Select row.Firstname, row.Lastname).FirstOrDefault
            first = info.Firstname
            last = info.Lastname
        End If
        txtPIFirst.Text = first
        txtPILast.Text = last
        If Not FlowLabUsersView.AssignedPeeEyeList(FlowLabUsersView.UserIndex) = FlowLabUsersView.CurrentLabName Then
            FlowLabUsersView.TriggerAssignPeeEyeEvent()
        End If


    End Sub

    Private Sub lstAssignedPI_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstAssignedPI.SelectedIndexChanged

        FlowLabUsersView.UserIndex = lstAssignedPI.SelectedIndex
        FlowLabUsersView.CurrentPIName = FlowLabUsersView.AssignedPeeEyeList(FlowLabUsersView.UserIndex)

        If Not lstUsers.SelectedIndex = FlowLabUsersView.UserIndex Then lstUsers.SelectedIndex = FlowLabUsersView.UserIndex
        lstUsers.TopIndex = lstAssignedPI.TopIndex

        lstPrimaryList.SelectedIndex = FlowLabUsersView.PrimaryInvestorsList.IndexOf(FlowLabUsersView.CurrentPIName)

    End Sub

    Public Sub ReflectNewPeeEye()

        lstAssignedPI.Items(FlowLabUsersView.UserIndex) = FlowLabUsersView.CurrentPIName

    End Sub

    Public Sub ReflectAssignedPeeEyeList()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectAssignedPeeEyeList))
        Else
            lstAssignedPI.Items.Clear()

            For Each item In FlowLabUsersView.AssignedPeeEyeList
                lstAssignedPI.Items.Add(item)
            Next

            If Not FlowLabUsersView.InitializeFormFlag Then
                lstAssignedPI.SelectedIndex = FlowLabUsersView.UserIndex
                lstAssignedPI.TopIndex = lstUsers.TopIndex
            End If
        End If

    End Sub

    Public Sub ReflectPrimaryInvestorsList()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectPrimaryInvestorsList))
        Else
            lstPrimaryList.Items.Clear()
            For Each item In FlowLabUsersView.PrimaryInvestorsList
                lstPrimaryList.Items.Add(item)
            Next
        End If

    End Sub

    Private Sub cmdSavePeeEye_Click(sender As Object, e As EventArgs) Handles cmdSavePeeEye.Click

        FlowLabUsersView.TriggerSavePeeEyeEvent

    End Sub

    Public Sub ReflectStatus()

        txtStatus.Text = FlowLabUsersView.Status

    End Sub

    Public Sub ReflectPeeEyeSave()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectPeeEyeSave))
        Else
            cmdSavePeeEye.Enabled = Not FlowLabUsersView.SavePeeEyeList.Count = 0
        End If

    End Sub
End Class
