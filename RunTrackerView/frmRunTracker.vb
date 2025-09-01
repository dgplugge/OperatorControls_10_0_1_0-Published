' Author: Donald G Plugge
' Date: 2/12/09
' Form: Main RTS Form
' Purpose: Retreiving the next available run for a user

Public Class frmRunTracker

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private mRunTrackerView As RunTrackerView
    Public Property RunTrackerView As RunTrackerView
        Get
            Return mRunTrackerView
        End Get
        Set(value As RunTrackerView)
            mRunTrackerView = value
        End Set
    End Property

    Public Sub New(view As RunTrackerView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mRunTrackerView = view

    End Sub

    Dim BDList As ArrayList

    Dim VantageCount As Integer

    Dim MachIndex As Integer
    Dim MapList As ArrayList
    Dim VMSDelay As Boolean = False

    Private mVantageFilesIndex As Integer

    Public Sub ReflectStatus()

        lblStatus.Text = RunTrackerView.Status
        lblStatus.Refresh()

    End Sub

    ' dgp rev 2/26/09
    Public Sub Reflect_BDList()

        lstMachines.Items.Clear()
        Dim item
        lstMachines.Items.Add("Select Machine")
        For Each item In RunTrackerView.MachineList
            lstMachines.Items.Add(item)
        Next
        lstMachines.SelectedIndex = 0
        lstMachines.Refresh()

    End Sub

    Private mTrackerLog = Nothing
    Public ReadOnly Property TrackerLog() As LoggingLibrary.LogClass
        Get
            If mTrackerLog Is Nothing Then mTrackerLog = New LoggingLibrary.LogClass("Tracker")
            Return mTrackerLog
        End Get
    End Property

    ' dgp rev 2/12/09 
    Private Sub frmMain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.Text = RunTrackerView.AssemblyFullInfo
        grpReserve.Enabled = False
        txtStatus.Enabled = False

        '        RunTrackerView.TriggerSoftwareLaunchEvent()
        RunTrackerView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectIdle()

        SPBusy.Hide()
        SPBusy.Refresh()

    End Sub

    Public Sub ReflectBusy()

        SPBusy.Show()
        SPBusy.Refresh()

    End Sub

    ' dgp rev 2/12/09 
    Public Sub Reflect_NCIUsers()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf Reflect_NCIUsers))
        Else
            Dim item
            lstNCIUsers.Items.Clear()
            If (RunTrackerView.FlowUserPresistentList Is Nothing) Then
                lstNCIUsers.Items.Add("No NCI Users")
            Else
                lstNCIUsers.Items.Add("- Select NCI Users")
                For Each item In RunTrackerView.FlowUserPresistentList
                    lstNCIUsers.Items.Add(item)
                Next
            End If
            lstNCIUsers.SelectedIndex = 0
            lstNCIUsers.Refresh()
        End If


    End Sub

    ' dgp rev 2/12/09 
    Private Sub cmdNCIUsers_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdNCIUsers.Click

        RunTrackerView.AppendStatus("Retreiving NCI User List...")
        RunTrackerView.Form.ReflectStatus()
        RunTrackerView.Form.ReflectBusy()

        RunTrackerView.TriggerScanUsersEvent()

    End Sub

    ' dgp rev 2/13/09 Close form
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub


    ' dgp rev 2/13/09 Reflect PC and VMS runs
    Public Sub Reflect_Run()

        If RunTrackerView.LastRunName IsNot Nothing Then
            txtLastRunNumber.Text = RunTrackerView.LastRunNumber
            txtNextRxxxxx.Text = RunTrackerView.NextRxxxxx
            txtLastRunName.Text = RunTrackerView.LastRunName
        End If

    End Sub

    Public Sub Reflect_CurrentReserveMachines()

        Dim item
        lstMachine.Items.Clear()
        If RunTrackerView.ReservedMachineList.Count = 0 Then
            lstMachine.Items.Add("")
        Else
            lstMachine.Items.Add("")
            For Each item In RunTrackerView.ReservedMachineList
                lstMachine.Items.Add(item)
            Next
        End If
        lstMachine.SelectedIndex = lstMachine.Items.Count - 1
        lstMachine.Refresh()

    End Sub


    ' dgp rev 7/17/09 
    Public Sub Reflect_CurrentReserveDates()

        Dim item
        lstReserveDates.Items.Clear()
        If RunTrackerView.ReservedDateList.Count = 0 Then
            lstReserveDates.Items.Add("")
        Else
            lstReserveDates.Items.Add("")
            For Each item In RunTrackerView.ReservedDateList
                lstReserveDates.Items.Add(item)
            Next
        End If
        lstReserveDates.SelectedIndex = lstReserveDates.Items.Count - 1
        lstReserveDates.Refresh()

    End Sub

    ' dgp rev 7/17/09 
    Public Sub Reflect_CurrentReserve()

        Dim item
        lstReserved.Items.Clear()
        If RunTrackerView.ReserverList.Count = 0 Then
            lstReserved.Items.Add("Nothing Reserved")
        Else
            lstReserved.Items.Add("Currently Reserved")
            For Each item In RunTrackerView.ReserverList
                lstReserved.Items.Add(item)
            Next
        End If
        lstReserved.SelectedIndex = lstReserved.Items.Count - 1
        lstReserved.Refresh()

    End Sub

    ' dgp rev 2/13/09 NCI User selected
    ' define map, then get retrieve last run

    Private Sub lstNCIUsers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstNCIUsers.SelectedIndexChanged

        If lstNCIUsers.SelectedIndex = 0 Then Exit Sub
        RunTrackerView.CurrentUser = lstNCIUsers.SelectedItem
        RunTrackerView.TriggerUserSelectEvent()

    End Sub

    ' dgp rev 2/19/09 Reflect Aria runs
    Public Sub ReflectAllRuns()

        lstAllRxxxxx.Items.Clear()
        If (RunTrackerView.ActiveRunNamesList.Count > 0) Then
            Dim item
            lstAllRxxxxx.Items.Add("User Runs")
            For Each item In RunTrackerView.ActiveRunNamesList
                lstAllRxxxxx.Items.Add(item)
            Next
            txtLastRunNumber.Text = RunTrackerView.ActiveRunNamesList(RunTrackerView.ActiveRunNamesList.Count - 1)
        Else
            txtLastRunNumber.Text = ""
            lstAllRxxxxx.Items.Add("No Runs")
        End If
        lstAllRxxxxx.SelectedIndex = 0
        lstAllRxxxxx.Refresh()

    End Sub

    ' dgp rev 2/19/09 Callback to Reserve the current run on current machine
    Private Sub cmdReserve_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdReserve.Click

        RunTrackerView.TriggerReserveRunEvent()
        Dim index = lstNCIUsers.SelectedIndex
        lstNCIUsers.SelectedIndex = 0
        lstNCIUsers.SelectedIndex = index

    End Sub

    Private mReserveFlag As Boolean = False

    ' dgp rev 2/26/09 
    Private Sub lstMachines_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstMachines.SelectedIndexChanged

        RunTrackerView.CurrentMachineIndex = lstMachines.SelectedIndex
        If (lstMachines.SelectedIndex = 0) Then Exit Sub

        RunTrackerView.CurrentMachineIndex = lstMachines.SelectedIndex
        RunTrackerView.TriggerMachineSelectEvent()

    End Sub

    Public Sub ReflectCytoInfo()

        txtSerial.Text = RunTrackerView.CytoSerial
        txtDesc.Text = RunTrackerView.CytoDescription
        txtLoc.Text = RunTrackerView.CytoLocation

    End Sub

    ' dgp rev 7/16/09 
    Private Sub txtLock_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNextRxxxxx.LostFocus

        Dim sTmp As String

        sTmp = txtNextRxxxxx.Text.ToUpper
        sTmp = sTmp.Replace("R", "")
        Try
            txtNextRxxxxx.Text = (String.Format("R{0:D5}", CInt(sTmp)))
        Catch ex As Exception
        End Try

    End Sub

    ' dgp rev 7/17/09 Reflect all reserve stuff
    Public Sub Reflect_AllReserve()

        If (RunTrackerView.ReserverList Is Nothing) Then
            grpReserve.Enabled = False
        Else
            grpReserve.Enabled = True
            Reflect_CurrentReserve()
            Reflect_CurrentReserveDates()
            Reflect_ReserveStatus()
        End If

    End Sub

    Public Sub Reflect_ReserveStatus()

        cmdReserve.Enabled = False
        If (lstMachines.SelectedIndex = 0) Then
            lblLock.BackColor = Color.Yellow
            lblLock.Text = "No Machine"
        Else
            If (RunTrackerView.RunAlreadyReserved) Then
                lblLock.BackColor = Color.LightGreen
                lblLock.Text = "Run Reserved"
            Else
                If (RunTrackerView.ActualRunExits) Then
                    lblLock.BackColor = Color.Salmon
                    lblLock.Text = "Run Duplicate"
                Else
                    lblLock.BackColor = Color.Salmon
                    lblLock.Text = "Not Yet Reserved"
                    cmdReserve.Enabled = True
                End If
            End If
        End If

    End Sub

    ' dgp rev 5/9/07 Run Number formatting
    ' dgp rev 7/16/09 run to reserve
    Private Sub txtLock_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNextRxxxxx.TextChanged

        Dim sTmp As String

        sTmp = txtNextRxxxxx.Text.ToUpper
        sTmp = sTmp.Replace("R", "")
        Try
            txtLockedRun.Text = (String.Format("R{0:D5}", CInt(sTmp)))
        Catch ex As Exception
        End Try

        If txtNextRxxxxx.TextLength = 6 Then
            If txtNextRxxxxx.Text.ToUpper.StartsWith("R") Then
                RunTrackerView.NewReserve = txtNextRxxxxx.Text
                RunTrackerView.TriggerChangeReserveEvent()
            End If
        End If

        'RunTrackerView.NewReserve = txtLock.Text

    End Sub

    Private Sub cmdRemoveReserve_Click(sender As System.Object, e As System.EventArgs) Handles cmdRemoveReserve.Click

        If (MsgBox(String.Format("Remove Reserve {0}", RunTrackerView.SelectedReserve), MsgBoxStyle.YesNo) = MsgBoxResult.Yes) Then
            RunTrackerView.TriggerRemoveReserveEvent()
            Dim index = lstNCIUsers.SelectedIndex
            lstNCIUsers.SelectedIndex = 0
            lstNCIUsers.SelectedIndex = index
        End If

    End Sub

    Private Sub lstReserved_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstReserved.SelectedIndexChanged

        If lstReserved.SelectedIndex = 0 Then Exit Sub
        RunTrackerView.SelectedReserve = lstReserved.SelectedItem

    End Sub

    Public Sub Reflect_UnloggedReserves()

        lstUnlogged.Items.Clear()
        Dim item
        For Each item In RunTrackerView.ReserveUnloggedList
            lstUnlogged.Items.Add(item)
        Next

    End Sub

    Private Sub cmdManagement_Click(sender As Object, e As EventArgs) Handles cmdManagement.Click

        RunTrackerView.TriggerManagementEvent()

    End Sub

End Class
