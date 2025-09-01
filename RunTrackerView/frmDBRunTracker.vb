Public Class frmDBRunTracker

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private mDBRunTrackerView As DBRunTrackerView
    Public Property DBRunTrackerView As DBRunTrackerView
        Get
            Return mDBRunTrackerView
        End Get
        Set(value As DBRunTrackerView)
            mDBRunTrackerView = value
        End Set
    End Property

    Public Sub New(view As DBRunTrackerView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mDBRunTrackerView = view

    End Sub

    Private Sub frmDBRunTracker_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdManagement.Enabled = True
        cmdRemoveReserve.Enabled = False
        cmdReserve.Enabled = False

    End Sub

    Public Sub ReflectScanStatus()

        txtLastRunName.Text = DBRunTrackerView.LastRunName

    End Sub

    Public Sub Reflect_NCIUsers()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf Reflect_NCIUsers))
        Else
            Dim item
            lstNCIUsers.Items.Clear()
            If (DBRunTrackerView.FlowUserPresistentList Is Nothing) Then
                lstNCIUsers.Items.Add("No NCI Users")
            Else
                lstNCIUsers.Items.Add("- Select NCI Users")
                For Each item In DBRunTrackerView.FlowUserPresistentList
                    lstNCIUsers.Items.Add(item)
                Next
            End If
            lstNCIUsers.SelectedIndex = 0
            lstNCIUsers.Refresh()
        End If

    End Sub
    Private Sub lstNCIUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstNCIUsers.SelectedIndexChanged

        If lstNCIUsers.SelectedIndex = 0 Then Exit Sub
        If DBRunTrackerView.CurrentUser = lstNCIUsers.SelectedItem Then Exit Sub
        lstRealUserRuns.Items.Clear()
        DBRunTrackerView.CurrentUser = lstNCIUsers.SelectedItem
        DBRunTrackerView.TriggerUserSelectEvent()

    End Sub

    Public Sub ReflectUserRun()



    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub cmdServerScan_Click(sender As Object, e As EventArgs) Handles cmdManagement.Click

        DBRunTrackerView.TriggerFcsRunManagementEvent()

    End Sub


    Private Sub cmdFcsRunScan_Click(sender As Object, e As EventArgs)

        DBRunTrackerView.TriggerFcsRunScanEvent()

    End Sub

    Private Sub cmdScanFcsUser_Click(sender As Object, e As EventArgs) Handles cmdScanFcsUser.Click

        DBRunTrackerView.TriggerScanFcsUserEvent()

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            lstRealUserRuns.Items.Add(DBRunTrackerView.Status)
        End If

    End Sub

    Public Sub ReflectUserRunSpecList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectUserRunSpecList))
        Else
            lstRealUserRuns.Items.Clear()
            For Each item In DBRunTrackerView.UserRunSpecList
                lstRealUserRuns.Items.Add(System.IO.Path.GetFileNameWithoutExtension(item))
            Next
        End If

    End Sub

    Private Sub lstRealUserRuns_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstRealUserRuns.DoubleClick

        DBRunTrackerView.SelectedIndex = sender.SelectedIndex
        DBRunTrackerView.TriggerGoToEvent()

    End Sub
    Private Sub cmdRecordAll_Click(sender As Object, e As EventArgs) Handles cmdRecordAll.Click

        DBRunTrackerView.TriggerRecordAllEvent()

    End Sub
    Private Sub lstAllRuns_SelectedIndexChanged(sender As Object, e As EventArgs)

        DBRunTrackerView.TriggerFullRunSelectedEvent()

    End Sub

    Public Sub ReflectReserverOn()
        cmdReserve.Enabled = DBRunTrackerView.ReserverOnFlag And Not DBRunTrackerView.CurrentMachineIndex = 0
    End Sub

    Public Sub ReflectHighestRun()

        txtLastRxxxxx.Text = DBRunTrackerView.HighestRxxxxx
        txtLastRunName.Text = DBRunTrackerView.LastRunName

    End Sub

    Public Sub ReflectMachines()

        lstMachines.Items.Clear()
        Dim item
        lstMachines.Items.Add("Select Machine")
        For Each item In DBRunTrackerView.CytometerList
            lstMachines.Items.Add(item)
        Next
        lstMachines.SelectedIndex = 0
        lstMachines.Refresh()

    End Sub

    Private Sub lstMachines_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstMachines.SelectedIndexChanged

        If DBRunTrackerView.CurrentMachineIndex = lstMachines.SelectedIndex Then Exit Sub
        DBRunTrackerView.CurrentMachineIndex = lstMachines.SelectedIndex
        DBRunTrackerView.TriggerMachineSelectEvent()

    End Sub

    Public Sub ReflectCytoInfo()

        txtSerial.Text = DBRunTrackerView.CytoSerial
        txtDesc.Text = DBRunTrackerView.CytoDescription
        txtLoc.Text = DBRunTrackerView.CytoLocation

    End Sub

    Private Sub txtLock_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNextRxxxxx.TextChanged

        Dim sTmp As String

        sTmp = txtNextRxxxxx.Text.ToUpper
        sTmp = sTmp.Replace("R", "")
        Try
            txtLockedRxxxxx.Text = (String.Format("R{0:D5}", CInt(sTmp)))
        Catch ex As Exception
        End Try

        If txtNextRxxxxx.TextLength = 6 Then
            If txtNextRxxxxx.Text.ToUpper.StartsWith("R") Then
                DBRunTrackerView.NewReserve = txtNextRxxxxx.Text
                DBRunTrackerView.TriggerChangeReserveEvent()
            End If
        End If

        'RunTrackerView.NewReserve = txtLock.Text

    End Sub

    Public Sub Reflect_Run()

        If DBRunTrackerView.LastRunName IsNot Nothing Then
            txtLastRxxxxx.Text = DBRunTrackerView.LastRxxxxx
            txtNextRxxxxx.Text = DBRunTrackerView.NextRxxxxx
            txtLastRunName.Text = DBRunTrackerView.LastRunName
        End If

    End Sub

    Public Sub ReflectAllRuns()

        lstAllRxxxxx.Items.Clear()
        If (DBRunTrackerView.ActiveRunNamesList.Count > 0) Then
            Dim item
            lstAllRxxxxx.Items.Add("User Runs")
            For Each item In DBRunTrackerView.ActiveRunNamesList
                lstAllRxxxxx.Items.Add(item)
            Next
            txtLastRxxxxx.Text = DBRunTrackerView.ActiveRunNamesList(DBRunTrackerView.ActiveRunNamesList.Count - 1)
        Else
            txtLastRxxxxx.Text = ""
            lstAllRxxxxx.Items.Add("No Runs")
        End If
        lstAllRxxxxx.SelectedIndex = 0
        lstAllRxxxxx.Refresh()

    End Sub

    Public Sub ReflectRxxxxxList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRxxxxxList))
        Else
            Dim pos = 0
            lstAllRxxxxx.Items.Clear()
            If (Not DBRunTrackerView.RxxxxxList.Count = 0) Then
                lstAllRxxxxx.Items.Add("User Runs")
                For Each item In DBRunTrackerView.RxxxxxList
                    lstAllRxxxxx.Items.Add(item)
                Next
                txtLastRxxxxx.Text = DBRunTrackerView.RxxxxxList(0)
                pos = 1
            Else
                txtLastRxxxxx.Text = ""
                lstAllRxxxxx.Items.Add("No Runs")
            End If
            lstAllRxxxxx.SelectedIndex = pos
            lstAllRxxxxx.Refresh()
        End If

    End Sub

    Private Sub lstAllRxxxxx_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstAllRxxxxx.SelectedIndexChanged

        If lstAllRxxxxx.SelectedIndex = 0 Then
            txtLastRunName.Text = ""
            Exit Sub
        End If
        DBRunTrackerView.CurrentRunIndex = lstAllRxxxxx.SelectedIndex - 1
        DBRunTrackerView.TriggerRunSelectEvent()

    End Sub

    Public Sub ReflectNextRun()

        '        If DBRunTrackerView.LastRunName IsNot Nothing Then
        '            '            txtLastRunNumber.Text = DBRunTrackerView.LastRunNumber
        '            txtNextRxxxxx.Text = DBRunTrackerView.NextRxxxxx
        '            txtLastRunName.Text = DBRunTrackerView.LastRunName
        '       End If

        txtNextRxxxxx.Text = DBRunTrackerView.NextRxxxxx

    End Sub

    Private Sub cmdReserve_Click(sender As Object, e As EventArgs) Handles cmdReserve.Click



    End Sub

End Class