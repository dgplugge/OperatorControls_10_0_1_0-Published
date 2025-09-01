Public Class frmFlowLabDeparted

    Private mFlowLabDepartedView = Nothing
    Public ReadOnly Property FlowLabDepartedView As FlowLabDepartedView
        Get
            If mFlowLabDepartedView Is Nothing Then mFlowLabDepartedView = New FlowLabDepartedView
            Return mFlowLabDepartedView
        End Get
    End Property

    Public Sub New(view As FlowLabDepartedView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mFlowLabDepartedView = view

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub ReflectUsersList()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectUsersList))
        Else
            lstUsers.Items.Clear()
            For Each item In FlowLabDepartedView.UserInfoDepartedList
                lstUsers.Items.Add(item.Username)
            Next
        End If

    End Sub

    Private Sub frmFlowLabUsers_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdSaveDeparted.Enabled = False
        FlowLabDepartedView.TriggerLoadEvent()

    End Sub

    Private Sub lstUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstUsers.SelectedIndexChanged

        FlowLabDepartedView.UserIndex = lstUsers.SelectedIndex
        FlowLabDepartedView.CurrentUser = lstUsers.SelectedItem
        FlowLabDepartedView.InitFlag = True
        txtNewUser.Text = FlowLabDepartedView.CurrentUser
        txtFirstName.Text = FlowLabDepartedView.UserInfoDepartedList(FlowLabDepartedView.UserIndex).Firstname
        TxtLastname.Text = FlowLabDepartedView.UserInfoDepartedList(FlowLabDepartedView.UserIndex).Lastname

        If Not lstAssignedPI.SelectedIndex = FlowLabDepartedView.UserIndex Then lstAssignedPI.SelectedIndex = FlowLabDepartedView.UserIndex
        lstAssignedPI.TopIndex = lstUsers.TopIndex
        FlowLabDepartedView.InitFlag = False

    End Sub

    Private Sub lstLab_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstPrimaryList.SelectedIndexChanged

        Dim first = ""
        Dim last = ""
        FlowLabDepartedView.CurrentPIName = lstPrimaryList.SelectedItem
        If Not lstPrimaryList.SelectedIndex = 0 Then
            Dim info = (From row In FlowLabDepartedView.UserInfoList
                        Where row.Username.Trim = FlowLabDepartedView.CurrentPIName Select row.Firstname, row.Lastname).FirstOrDefault
            first = info.Firstname
            last = info.Lastname
        End If
        txtPIFirst.Text = first
        txtPILast.Text = last
        Try
            If Not FlowLabDepartedView.AssignedPeeEyeList(FlowLabDepartedView.UserIndex) = FlowLabDepartedView.CurrentPIName Then
                FlowLabDepartedView.TriggerAssignPeeEyeEvent()
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub lstAssignedPI_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstAssignedPI.SelectedIndexChanged

        FlowLabDepartedView.UserIndex = lstAssignedPI.SelectedIndex
        FlowLabDepartedView.CurrentPIName = FlowLabDepartedView.AssignedPeeEyeList(FlowLabDepartedView.UserIndex)

        If Not lstUsers.SelectedIndex = FlowLabDepartedView.UserIndex Then lstUsers.SelectedIndex = FlowLabDepartedView.UserIndex
        lstUsers.TopIndex = lstAssignedPI.TopIndex

        lstPrimaryList.SelectedIndex = FlowLabDepartedView.PrimaryInvestorsList.IndexOf(FlowLabDepartedView.CurrentPIName)

    End Sub

    Public Sub ReflectNewPeeEye()

        lstAssignedPI.Items(FlowLabDepartedView.UserIndex) = FlowLabDepartedView.CurrentPIName

    End Sub

    Public Sub ReflectAssignedPeeEyeList()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectAssignedPeeEyeList))
        Else
            lstAssignedPI.Items.Clear()

            For Each item In FlowLabDepartedView.AssignedPeeEyeList
                lstAssignedPI.Items.Add(item)
            Next

            If Not FlowLabDepartedView.InitializeFormFlag Then
                lstAssignedPI.SelectedIndex = FlowLabDepartedView.UserIndex
                lstAssignedPI.TopIndex = lstUsers.TopIndex
            End If
        End If

    End Sub

    Public Sub ReflectPrimaryInvestorsList()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectPrimaryInvestorsList))
        Else
            lstPrimaryList.Items.Clear()
            For Each item In FlowLabDepartedView.PrimaryInvestorsList
                lstPrimaryList.Items.Add(item)
            Next
        End If

    End Sub

    Private Sub cmdSavePeeEye_Click(sender As Object, e As EventArgs) Handles cmdSaveDeparted.Click

        FlowLabDepartedView.TriggerSavePeeEyeEvent()

    End Sub

    Public Sub ReflectStatus()

        txtStatus.Text = FlowLabDepartedView.Status

    End Sub

    Public Sub ReflectPeeEyeSave()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectPeeEyeSave))
        Else
            cmdSaveDeparted.Enabled = (From row In FlowLabDepartedView.UserInfoDepartedList Where row.Username.Trim = FlowLabDepartedView.NewUser).ToList.Count = 0
            '            cmdSaveDeparted.Enabled = Not FlowLabDepartedView.UserInfoDepartedList.Contains(FlowLabDepartedView.NewUser = ""
        End If

    End Sub

    Private Sub txtFirstName_TextChanged(sender As Object, e As EventArgs) Handles txtFirstName.TextChanged

        If Not FlowLabDepartedView.FirstName = txtFirstName.Text And Not FlowLabDepartedView.InitFlag Then
            cmdUpdateDatabase.Enabled = True
        End If

        FlowLabDepartedView.FirstName = txtFirstName.Text

    End Sub

    Private Sub TxtLastname_TextChanged(sender As Object, e As EventArgs) Handles TxtLastname.TextChanged

        If Not FlowLabDepartedView.LastName = TxtLastname.Text And Not FlowLabDepartedView.InitFlag Then
            cmdUpdateDatabase.Enabled = True
        End If

        FlowLabDepartedView.LastName = TxtLastname.Text

    End Sub

    Private Sub txtNewUser_TextChanged(sender As Object, e As EventArgs) Handles txtNewUser.TextChanged

        FlowLabDepartedView.NewUser = txtNewUser.Text
        ReflectPeeEyeSave()

    End Sub

    Private Sub cmdUpdateDatabase_Click(sender As Object, e As EventArgs) Handles cmdUpdateDatabase.Click

        FlowLabDepartedView.TriggerUpdateDatabaseEvent()

    End Sub

    Public Sub ReflectUpdateCommand()

        cmdUpdateDatabase.Enabled = Not FlowLabDepartedView.SavePeeEyeList.Count = 0 Or FlowLabDepartedView.DirtyFlag

    End Sub

    Private Sub cmdDeleteDeparted_Click(sender As Object, e As EventArgs) Handles cmdDeleteDeparted.Click

        FlowLabDepartedView.TriggerDeleteDepartedEvent

    End Sub

End Class