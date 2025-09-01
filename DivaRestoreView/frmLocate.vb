Imports HelperClasses

Public Class frmLocate

    Private mFormView As LocateView
    Public Property FormView() As LocateView
        Get
            Return mFormView
        End Get
        Set(ByVal value As LocateView)
            mFormView = value
        End Set
    End Property

    Public Sub New(view As LocateView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        FormView = view

    End Sub

    Public Sub ReflectBusy()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectBusy))
        Else
            spinScan.Visible = FormView.BusyFlag
        End If

    End Sub

    Public Sub ReflectUniqueMachines()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectUniqueMachines))
        Else
            lstUniqueMachines.Items.Clear()
            Dim sort = FormView.ArrayFilter.UniqueMachineList
            sort.Sort()
            For Each item In sort
                lstUniqueMachines.Items.Add(item)
            Next
            lstUniqueMachines.Refresh()
        End If

    End Sub

    Public Sub ReflectUniqueRuns()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectUniqueRuns))
        Else
            lstUniqueRuns.Items.Clear()
            Dim sort = FormView.ArrayFilter.UniqueRunList
            sort.Sort()
            For Each item In sort
                lstUniqueRuns.Items.Add(item)
            Next
            lstUniqueRuns.Refresh()
        End If

    End Sub

    Public Sub ReflectUniqueDates()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectUniqueDates))
        Else
            lstUniqueDates.Items.Clear()
            Dim sort = FormView.ArrayFilter.UniqueDateList
            sort.Sort()
            For Each item In sort
                lstUniqueDates.Items.Add(item)
            Next
            lstUniqueDates.Refresh()
        End If

    End Sub

    ' dgp rev 2/20/2012 
    Public Sub ReflectUniqueUsers()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectUniqueUsers))
        Else
            lstUniqueUsers.Items.Clear()
            Dim sort = FormView.ArrayFilter.UniqueUserList
            sort.Sort()
            For Each item In sort
                lstUniqueUsers.Items.Add(item)
            Next
            lstUniqueUsers.Refresh()
        End If

    End Sub


    Private Sub frmLocate_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        Me.Text = String.Format("{0} {1}", VerInfo.AssemblyName, VerInfo.AssemblyVersion())

        FormView.TriggerLoadEvent()

    End Sub

    Private Sub cmdClose_Click(sender As System.Object, e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub lstbDates_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstFullDates.SelectedIndexChanged

        If FormView.CurrentIndex = lstFullDates.SelectedIndex Then Exit Sub
        FormView.CurrentIndex = lstFullDates.SelectedIndex
        lstFullUsers.TopIndex = lstFullDates.TopIndex
        lstFullMachines.TopIndex = lstFullDates.TopIndex
        lstFullRuns.TopIndex = lstFullDates.TopIndex
        lstFullRuns.SelectedIndex = FormView.CurrentIndex
        lstFullUsers.SelectedIndex = FormView.CurrentIndex
        lstFullMachines.SelectedIndex = FormView.CurrentIndex

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub lstbUsers_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstFullUsers.SelectedIndexChanged

        If FormView.CurrentIndex = lstFullUsers.SelectedIndex Then Exit Sub
        FormView.CurrentIndex = lstFullUsers.SelectedIndex
        lstFullRuns.TopIndex = lstFullUsers.TopIndex
        lstFullDates.TopIndex = lstFullUsers.TopIndex
        lstFullMachines.TopIndex = lstFullUsers.TopIndex
        lstFullDates.SelectedIndex = FormView.CurrentIndex
        lstFullRuns.SelectedIndex = FormView.CurrentIndex
        lstFullMachines.SelectedIndex = FormView.CurrentIndex

    End Sub

    Private Sub lstbRuns_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstFullRuns.SelectedIndexChanged

        If FormView.CurrentIndex = lstFullRuns.SelectedIndex Then Exit Sub
        FormView.CurrentIndex = lstFullRuns.SelectedIndex
        lstFullUsers.TopIndex = lstFullRuns.TopIndex
        lstFullDates.TopIndex = lstFullRuns.TopIndex
        lstFullMachines.TopIndex = lstFullRuns.TopIndex
        lstFullDates.SelectedIndex = FormView.CurrentIndex
        lstFullUsers.SelectedIndex = FormView.CurrentIndex
        lstFullMachines.SelectedIndex = FormView.CurrentIndex

    End Sub

    Private Sub ReflectFullMachinesIndices()

        lstFullMachines.Items.Clear()
        For Each pos In FormView.ArrayFilter.CurrentState
            lstFullMachines.Items.Add(FormView.ArrayFilter.FullMachineList(pos))
        Next
        lstFullMachines.Refresh()

    End Sub

    Private Sub ReflectFullRunIndices()

        lstFullRuns.Items.Clear()
        For Each pos In FormView.ArrayFilter.CurrentState
            lstFullRuns.Items.Add(FormView.ArrayFilter.FullRunList(pos))
        Next
        lstFullRuns.Refresh()

    End Sub

    Private Sub ReflectFullDateIndices()

        lstFullDates.Items.Clear()
        For Each pos In FormView.ArrayFilter.CurrentState
            lstFullDates.Items.Add(FormView.ArrayFilter.FullDateList(pos))
        Next
        lstFullDates.Refresh()

    End Sub

    Private Sub ReflectFullUserIndices()

        lstFullUsers.Items.Clear()
        For Each pos In FormView.ArrayFilter.CurrentState
            lstFullUsers.Items.Add(FormView.ArrayFilter.FullUserList(pos))
        Next
        lstFullUsers.Refresh()

    End Sub

    ' dgp rev 11/5/2014 Reflect the 4 unique indices
    Private Sub ReflectUniqueDateIndices()

        lstUniqueDates.Items.Clear()
        For Each pos In FormView.ArrayFilter.UniqueDateIndices
            lstUniqueDates.Items.Add(FormView.ArrayFilter.UniqueDateList(pos))
        Next
        lstUniqueDates.Refresh()

    End Sub

    Private Sub ReflectUniqueUserIndices()

        lstUniqueUsers.Items.Clear()
        For Each pos In FormView.ArrayFilter.UniqueUserIndices
            lstUniqueUsers.Items.Add(FormView.ArrayFilter.UniqueUserList(pos))
        Next
        lstUniqueUsers.Refresh()

    End Sub

    Private Sub ReflectUniqueRunIndices()

        lstUniqueRuns.Items.Clear()
        For Each pos In FormView.ArrayFilter.UniqueRunIndices
            lstUniqueRuns.Items.Add(FormView.ArrayFilter.UniqueRunList(pos))
        Next
        lstUniqueRuns.Refresh()

    End Sub

    Private Sub ReflectUniqueMachineIndices()

        lstUniqueMachines.Items.Clear()
        For Each pos In FormView.ArrayFilter.UniqueMachineIndices
            lstUniqueMachines.Items.Add(FormView.ArrayFilter.UniqueMachineList(pos))
        Next
        lstUniqueMachines.Refresh()

    End Sub

    Private ClearFlag As Boolean = False

    Private Sub cmdExplore_Click(sender As System.Object, e As System.EventArgs) Handles cmdExplore.Click

        FormView.ArrayFilter.SearchUser = lstFullUsers.SelectedItem
        FormView.ArrayFilter.SearchRun = lstFullRuns.SelectedItem
        FormView.ArrayFilter.SearchDate = lstFullDates.SelectedItem
        FormView.TriggerExploreEvent()

    End Sub

    Private Sub cmdRestore_Click(sender As System.Object, e As System.EventArgs) Handles cmdRestore.Click

        FormView.ArrayFilter.SearchUser = lstFullUsers.SelectedItem
        FormView.ArrayFilter.SearchRun = lstFullRuns.SelectedItem
        FormView.ArrayFilter.SearchDate = lstFullDates.SelectedItem
        FormView.TriggerRestoreEvent()

    End Sub

    Public Sub ReflectInitRestore()

        pbTransferStatus.Maximum = FormView.FileCount
        pbTransferStatus.Value = 0
        spinScan.Visible = True

    End Sub

    Public Sub RestoreDone()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf RestoreDone))
        Else
            spinScan.Visible = False
        End If

    End Sub

    Private Sub ReflectFileTransfered()

        pbTransferStatus.Value = mCurCnt

    End Sub

    Private mCurFile
    Private mCurCnt

    Public Sub ReflectFileTransfered(cnt As Integer, file As String)

        If Me.InvokeRequired Then
            mCurFile = file
            mCurCnt = cnt
            Me.Invoke(New MethodInvoker(AddressOf ReflectFileTransfered))
        Else
            ReflectFileTransfered()
        End If

    End Sub

    Private Sub ToggleControl()



    End Sub

    Private Sub ReFilterIndices()



    End Sub

    Private Sub txtMachine_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtMachine.TextChanged

        FormView.ArrayFilter.TogMachine = False
        FormView.ArrayFilter.MultipleTog("Machine", False)
        FormView.ArrayFilter.ChangeMachineWild(txtMachine.Text.ToLower)
        ReflectToggles()

    End Sub

    Private Sub txtRuns_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtRuns.TextChanged

        FormView.ArrayFilter.TogRun = False
        FormView.ArrayFilter.MultipleTog("Run", False)
        FormView.ArrayFilter.ChangeRunWild(txtRuns.Text.ToLower)
        ReflectToggles()

    End Sub

    Private Sub txtUsers_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtUsers.TextChanged

        FormView.ArrayFilter.TogUser = False
        FormView.ArrayFilter.MultipleTog("User", False)
        FormView.ArrayFilter.ChangeUserWild(txtUsers.Text.ToLower)
        ReflectToggles()

    End Sub

    Private Sub txtDates_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtDates.TextChanged

        FormView.ArrayFilter.TogDate = False
        FormView.ArrayFilter.MultipleTog("Date", False)
        FormView.ArrayFilter.ChangeDateWild(txtDates.Text.ToLower)
        ReflectToggles()

    End Sub

    Sub ReflectRestoreRoot()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectRestoreRoot))
        Else
            txtRestoreRoot.Text = FormView.RestoreTargetRoot
        End If

    End Sub

    Private Sub cmdBrowse_Click(sender As System.Object, e As System.EventArgs) Handles cmdBrowse.Click

        fbdTarget.SelectedPath = FormView.RestoreTargetRoot
        If fbdTarget.ShowDialog = Windows.Forms.DialogResult.OK Then
            FormView.RestoreTargetRoot = fbdTarget.SelectedPath
            FormView.TriggerRootChangeEvent()
        End If

    End Sub

    Private Sub lstUsers_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstUniqueUsers.SelectedIndexChanged

        txtUsers.Text = lstUniqueUsers.SelectedItem
        FormView.ArrayFilter.OnlyOneTog("User", True)
        ReflectToggles()

    End Sub

    Private Sub lstUniqueRuns_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstUniqueRuns.SelectedIndexChanged

        txtRuns.Text = lstUniqueRuns.SelectedItem
        FormView.ArrayFilter.OnlyOneTog("Run", True)
        ReflectToggles()

    End Sub

    Private Sub lstUniqueDates_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstUniqueDates.SelectedIndexChanged

        txtDates.Text = lstUniqueDates.SelectedItem
        FormView.ArrayFilter.OnlyOneTog("Date", True)
        ReflectToggles()

    End Sub

    Private Sub lstUniqueMachines_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstUniqueMachines.SelectedIndexChanged

        txtMachine.Text = lstUniqueMachines.SelectedItem
        FormView.ArrayFilter.OnlyOneTog("Machine", True)
        ReflectToggles()

    End Sub

    Private Sub lstFullMachines_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstFullMachines.SelectedIndexChanged

        If FormView.CurrentIndex = lstFullMachines.SelectedIndex Then Exit Sub
        FormView.CurrentIndex = lstFullMachines.SelectedIndex
        lstFullUsers.TopIndex = lstFullMachines.TopIndex
        lstFullDates.TopIndex = lstFullMachines.TopIndex
        lstFullRuns.TopIndex = lstFullMachines.TopIndex
        lstFullDates.SelectedIndex = FormView.CurrentIndex
        lstFullUsers.SelectedIndex = FormView.CurrentIndex
        lstFullRuns.SelectedIndex = FormView.CurrentIndex

    End Sub

    Private Sub ReflectToggles()

        togMachine.Checked = FormView.ArrayFilter.FilterHash("Machine")
        togRuns.Checked = FormView.ArrayFilter.FilterHash("Run")
        togUsers.Checked = FormView.ArrayFilter.FilterHash("User")
        togDates.Checked = FormView.ArrayFilter.FilterHash("Date")

    End Sub

    Private Sub togMachine_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles togMachine.CheckedChanged

        FormView.ArrayFilter.TogMachine = togMachine.Checked
        FormView.ArrayFilter.MultipleTog("Machine", togMachine.Checked)
        ReflectToggles()

        FormView.ArrayFilter.ChangeMachineIndices(togMachine.Checked)

        ReflectUniqueMachines()
        ReflectFullIndices()

    End Sub

    Private Sub togRuns_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles togRuns.CheckedChanged

        FormView.ArrayFilter.TogRun = togRuns.Checked
        FormView.ArrayFilter.MultipleTog("Run", togRuns.Checked)
        ReflectToggles()

        FormView.ArrayFilter.ChangeRunIndices(togRuns.Checked)

        ReflectUniqueRunIndices()
        ReflectFullIndices()

    End Sub

    Public Sub ReflectFullIndices()

        ReflectFullDateIndices()
        ReflectFullUserIndices()
        ReflectFullRunIndices()
        ReflectFullMachinesIndices()

    End Sub

    Private Sub togUsers_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles togUsers.CheckedChanged

        FormView.ArrayFilter.TogUser = togUsers.Checked
        FormView.ArrayFilter.MultipleTog("User", togUsers.Checked)
        ReflectToggles()

        FormView.ArrayFilter.ChangeUserIndices(togUsers.Checked)

        ReflectUniqueUserIndices()
        ReflectFullIndices()

    End Sub

    Private Sub togDates_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles togDates.CheckedChanged

        FormView.ArrayFilter.TogDate = togDates.Checked
        FormView.ArrayFilter.MultipleTog("Date", togDates.Checked)
        ReflectToggles()

        FormView.ArrayFilter.ChangeDateIndices(togDates.Checked)

        ReflectUniqueDateIndices()
        ReflectFullIndices()

    End Sub

    Private Sub cmdConfig_Click(sender As System.Object, e As System.EventArgs) Handles cmdConfig.Click

        FormView.TriggerConfigEvent()

    End Sub

End Class