Public Class frmRunTrackerConfig

    Private mRunTrackerConfigView = Nothing
    Public ReadOnly Property RunTrackerConfigView As RunTrackerConfigView
        Get
            If mRunTrackerConfigView Is Nothing Then mRunTrackerConfigView = New RunTrackerConfigView
            Return mRunTrackerConfigView
        End Get
    End Property

    Public Sub New(view As RunTrackerConfigView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mRunTrackerConfigView = view

    End Sub
    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub Reflect_Run()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf Reflect_Run))
        Else
            If RunTrackerConfigView.LastRunName IsNot Nothing Then
                txtLastRunName.Text = RunTrackerConfigView.LastRxxxxx
                txtNextRxxxxx.Text = RunTrackerConfigView.NextRxxxxx
                txtLastRunName.Text = RunTrackerConfigView.LastRunName
            End If
        End If

    End Sub
    Private Sub txtLock_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNextRxxxxx.TextChanged

        Dim num = 0
        RunTrackerConfigView.ReserveReadyFlag = False
        If Long.TryParse(txtNextRxxxxx.Text, num) Then
            If num > RunTrackerConfigView.LastRunNum Then
                If Not RunTrackerConfigView.ReserveNumList.Contains(num) Then
                    RunTrackerConfigView.NewReserve = String.Format("R{0:D5}", num)
                    txtLockedRxxxxx.Text = RunTrackerConfigView.NewReserve
                    RunTrackerConfigView.ReserveReadyFlag = True
                End If
            End If
        End If
        ReflectReserverOn()

    End Sub

    Public Sub ReflectReserverOn()

        cmdReserve.Enabled = RunTrackerConfigView.ReserveReadyFlag And Not RunTrackerConfigView.CurrentMachineIndex = 0

    End Sub

    Public Sub ReflectCytoInfo()

        txtSerial.Text = RunTrackerConfigView.CytoSerial
        txtDesc.Text = RunTrackerConfigView.CytoDescription
        txtLoc.Text = RunTrackerConfigView.CytoLocation

    End Sub

    Private Sub frmRunTrackerConfig_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdReserve.Enabled = False
        '        Me.BackColor = My.Settings.TrackerBackColor
        Me.BackColor = Color.PaleGreen
        RunTrackerConfigView.TriggerLoadEvent()

    End Sub

    Public Sub Reflect_NCIUsers()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf Reflect_NCIUsers))
        Else

            Dim pos = 0
            lstFcsUsers.Items.Clear()
            lstFcsUsers.Items.Add("Select User")
            For Each item In RunTrackerConfigView.FlowUserPresistentList
                lstFcsUsers.Items.Add(item)
                If item = RunTrackerConfigView.CurrentUser Then pos = lstFcsUsers.Items.Count - 1
            Next
            lstFcsUsers.SelectedIndex = pos

        End If

    End Sub

    Private Sub lstFcsUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstFcsUsers.SelectedIndexChanged

        If lstFcsUsers.SelectedIndex = 0 Then Exit Sub

        RunTrackerConfigView.CurrentUser = lstFcsUsers.SelectedItem
        RunTrackerConfigView.TriggerUserSelectEvent()

    End Sub

    Public Sub ReflectRecentRuns()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRecentRuns))
        Else
            lstRecentRuns.Items.Clear()
            For Each item In RunTrackerConfigView.RecentRunsList
                lstRecentRuns.Items.Add(item)
            Next
        End If

    End Sub

    Public Sub ReflectLastRun()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectLastRun))
        Else
            txtLastRunName.Text = RunTrackerConfigView.LastRun
        End If

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = RunTrackerConfigView.Status
        End If

    End Sub

    Public Sub ReflectUnusedReserveList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectUnusedReserveList))
        Else
            lstReserved.Items.Clear()

            For Each item In RunTrackerConfigView.UnusedReserveList
                lstReserved.Items.Add(item)
            Next
        End If

    End Sub


    Public Sub ReflectSortReserveList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectSortReserveList))
        Else
            lstReserved.Items.Clear()

            For Each item In RunTrackerConfigView.SortReserveList
                lstReserved.Items.Add(System.IO.Path.GetFileNameWithoutExtension(item))
            Next
        End If

    End Sub

    Private Sub cmdReserve_Click(sender As Object, e As EventArgs)

    End Sub

    Public Sub ReflectCytometerList()

        lstMachines.Items.Clear()
        lstMachines.Items.Add("Select Cytometer")
        For Each item In RunTrackerConfigView.CytometerList
            lstMachines.Items.Add(item)
        Next
        lstMachines.SelectedIndex = 0

    End Sub
    Private Sub lstMachines_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstMachines.SelectedIndexChanged

        RunTrackerConfigView.CurrentMachineIndex = lstMachines.SelectedIndex
        RunTrackerConfigView.TriggerMachineSelectEvent()

    End Sub

    Private Sub cmdReserve_Click_1(sender As Object, e As EventArgs) Handles cmdReserve.Click

        RunTrackerConfigView.TriggerReserveEvent

    End Sub

    Private Sub cmdSchedule_Click(sender As Object, e As EventArgs) Handles cmdSchedule.Click

        RunTrackerConfigView.TriggerScheduleEvent

    End Sub

    Private Sub cmdRescan_Click(sender As Object, e As EventArgs) Handles cmdRescan.Click

        RunTrackerConfigView.TriggerRescanEvent()

    End Sub

    Private Sub cmdResetUsers_Click(sender As Object, e As EventArgs) Handles cmdResetUsers.Click

        RunTrackerConfigView.TriggerResetUsersEvent()

    End Sub
End Class