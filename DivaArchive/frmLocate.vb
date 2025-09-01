Imports DivaLibrary
Imports System.Globalization

Public Class frmLocate
    ' dgp rev 2/20/2012 
    Private Sub cmdClose_Click(sender As System.Object, e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub ReflectScan()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectScan))
        Else
            spinScan.Visible = False
            ReflectRuns()
            ReflectUsers()
            ReflectDates()
            ReflectMachines()
        End If

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub frmVerification_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        spinScan.Visible = True
        AddHandler DivaExperTracker.ScanEvent, AddressOf ReflectScan
        DivaExperTracker.ForceScan()

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub txtDates_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtDates.TextChanged

        If mIgnore Then Exit Sub
        mIgnore = True
        txtRuns.Text = ""
        txtUsers.Text = ""
        mIgnore = False
        DivaExperTracker.DisplayFilterDates(txtDates.Text)
        ReflectUsers()
        ReflectRuns()
        ReflectDates()

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub txtUsers_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtUsers.TextChanged

        If mIgnore Then Exit Sub
        mIgnore = True
        txtRuns.Text = ""
        txtDates.Text = ""
        mIgnore = False
        DivaExperTracker.DisplayFilterUsers(txtUsers.Text)
        ReflectUsers()
        ReflectRuns()
        ReflectDates()

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub ReflectRunsList()

        lstbRuns.Items.Clear()
        Dim idx = 0
        For Each item In DivaExperTracker.CurrentRuns
            If DivaExperTracker.FullScanFilteredTog(idx) Then lstbRuns.Items.Add(item)
            idx += 1
        Next
        If Not lstbRuns.Items.Count = 0 Then lstbRuns.SelectedIndex = 0
        lstbRuns.Refresh()

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub ReflectMachines()

        lstMachine.Items.Clear()
        lstMachine.Items.Add("All Machines")
        Dim sort = DivaExperTracker.CurrentUniqueMachine
        sort.Sort()
        For Each item In sort
            lstMachine.Items.Add(item)
        Next
        lstMachine.SelectedIndex = 0
        lstMachine.Refresh()

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub ReflectRuns()

        lstRuns.Items.Clear()
        lstRuns.Items.Add("All Runs")
        Dim sort = DivaExperTracker.CurrentUniqueRuns
        sort.Sort()
        For Each item In sort
            lstRuns.Items.Add(item)
        Next
        lstRuns.SelectedIndex = 0
        lstRuns.Refresh()

        ReflectRunsList()

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub ReflectUsersList()

        lstbUsers.Items.Clear()
        Dim idx = 0
        For Each item In DivaExperTracker.CurrentUsers
            If DivaExperTracker.FullScanFilteredTog(idx) Then lstbUsers.Items.Add(item)
            idx += 1
        Next
        If Not lstbUsers.Items.Count = 0 Then lstbUsers.SelectedIndex = 0
        lstbUsers.Refresh()

    End Sub

    Private mDisplayIndex As New ArrayList

    ' dgp rev 2/20/2012 
    Private Sub ReflectUsers()

        lstUsers.Items.Clear()
        lstUsers.Items.Add("All Users")
        Dim sort = DivaExperTracker.CurrentUniqueUsers
        sort.Sort()
        For Each item In sort
            lstUsers.Items.Add(item)
        Next
        lstUsers.SelectedIndex = 0
        lstUsers.Refresh()

        ReflectUsersList()

    End Sub

    Private provider As CultureInfo = CultureInfo.InvariantCulture

    ' dgp rev 2/20/2012 
    Private Sub ReflectDatesList()

        lstbDates.Items.Clear()
        Dim idx = 0
        mDisplayIndex = New ArrayList
        For Each item In DivaExperTracker.CurrentDates
            If DivaExperTracker.FullScanFilteredTog(idx) Then
                lstbDates.Items.Add(item)
                mDisplayIndex.Add(idx)
            End If
            idx += 1
        Next
        If Not lstbDates.Items.Count = 0 Then lstbDates.SelectedIndex = 0
        lstbDates.Refresh()

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub ReflectDates()

        lstDate.Items.Clear()
        lstDate.Items.Add("All Dates")
        Dim sort = DivaExperTracker.CurrentUniqueDates
        sort.Sort()
        For Each item In sort
            lstDate.Items.Add(item)
        Next
        lstDate.SelectedIndex = 0
        lstDate.Refresh()

        ReflectDatesList()

    End Sub

    Private mIgnore = False

    ' dgp rev 2/20/2012 
    Private Sub txtRuns_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtRuns.TextChanged

        If mIgnore Then Exit Sub
        mIgnore = True
        txtUsers.Text = ""
        txtDates.Text = ""
        mIgnore = False
        DivaExperTracker.DisplayFilterRuns(txtRuns.Text)
        ReflectUsers()
        ReflectRuns()
        ReflectDates()

    End Sub

    Private mCurSelection = 0

    ' dgp rev 2/20/2012 
    Private Sub lstbDates_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstbDates.SelectedIndexChanged

        If mCurSelection = lstbDates.SelectedIndex Then Exit Sub
        mCurSelection = lstbDates.SelectedIndex
        lstbRuns.TopIndex = lstbDates.TopIndex
        lstbUsers.TopIndex = lstbDates.TopIndex
        lstbUsers.SelectedIndex = mCurSelection
        lstbRuns.SelectedIndex = mCurSelection

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub lstbUsers_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstbUsers.SelectedIndexChanged

        If mCurSelection = lstbUsers.SelectedIndex Then Exit Sub
        mCurSelection = lstbUsers.SelectedIndex
        lstbRuns.TopIndex = lstbUsers.TopIndex
        lstbDates.TopIndex = lstbUsers.TopIndex
        lstbDates.SelectedIndex = mCurSelection
        lstbRuns.SelectedIndex = mCurSelection

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub lstbRuns_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstbRuns.SelectedIndexChanged

        If mCurSelection = lstbRuns.SelectedIndex Then Exit Sub
        mCurSelection = lstbRuns.SelectedIndex
        lstbUsers.TopIndex = lstbRuns.TopIndex
        lstbDates.TopIndex = lstbRuns.TopIndex
        lstbDates.SelectedIndex = mCurSelection
        lstbUsers.SelectedIndex = mCurSelection

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub cmdExplore_Click(sender As System.Object, e As System.EventArgs) Handles cmdExplore.Click

        Dim pos = mDisplayIndex(mCurSelection)
        Dim path = DivaExperTracker.FullScanFilteredSearch(pos)
        If System.IO.Directory.Exists(path) Then
            Dim results = Shell("explorer " & path, vbNormalFocus)
        End If

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub lstDate_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstDate.SelectedIndexChanged

        If lstDate.SelectedIndex < 1 Then Exit Sub
        txtDates.Text = lstDate.SelectedItem

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub lstUsers_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstUsers.SelectedIndexChanged

        If lstUsers.SelectedIndex < 1 Then Exit Sub
        txtUsers.Text = lstUsers.SelectedItem

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub lstRuns_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstRuns.SelectedIndexChanged

        If lstRuns.SelectedIndex < 1 Then Exit Sub
        txtRuns.Text = lstRuns.SelectedItem

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub lstMachine_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstMachine.SelectedIndexChanged

        If lstMachine.SelectedIndex = 0 Then Exit Sub
        mIgnore = True
        txtRuns.Text = ""
        txtUsers.Text = ""
        txtDates.Text = ""
        mIgnore = False
        DivaExperTracker.DisplayFilterMachines(lstMachine.SelectedItem)
        ReflectUsers()
        ReflectRuns()
        ReflectDates()

    End Sub

    ' dgp rev 2/20/2012 
    Private Sub cmdRestore_Click(sender As System.Object, e As System.EventArgs) Handles cmdRestore.Click

        Dim pos = mDisplayIndex(mCurSelection)
        Dim path = DivaExperTracker.FullScanFilteredSearch(pos)
        If System.IO.Directory.Exists(path) Then
            pbTransferStatus.Maximum = System.IO.Directory.GetFiles(path).Count
            pbTransferStatus.Value = 0
            spinScan.Visible = True
            If DivaExperArchive.DivaExperimentToRestore(path) Then
                If fbdTarget.ShowDialog = Windows.Forms.DialogResult.OK Then
                    DivaExperArchive.RestoreTargetRoot = fbdTarget.SelectedPath
                    AddHandler DivaExperArchive.RestoreDoneEvent, AddressOf RestoreDone
                    AddHandler DivaExperArchive.RestoreTransferEvent, AddressOf ReflectFileTransfered
                    DivaExperArchive.LaunchRestore()
                End If
            End If
        End If

    End Sub

    Private Sub RestoreDone()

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

    Private Sub ReflectFileTransfered(cnt As Integer, file As String)

        If Me.InvokeRequired Then
            mCurFile = file
            mCurCnt = cnt
            Me.Invoke(New MethodInvoker(AddressOf ReflectFileTransfered))
        Else
            ReflectFileTransfered()
        End If

    End Sub

End Class