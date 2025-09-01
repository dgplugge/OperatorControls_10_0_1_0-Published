Public Class frmRestore

    Private mRestoreView As RestoreView
    Public Property RestoreView As RestoreView
        Get
            Return mRestoreView
        End Get
        Set(value As RestoreView)
            mRestoreView = value
        End Set
    End Property

    Public Sub New(view As RestoreView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mRestoreView = view

    End Sub

    ' dgp rev 9/3/2010
    Public Sub ReflectMachines()

        Dim pos = 0
        lstMachine.Items.Clear()

        If RestoreView.LocalMachineList.Count = 0 Then
            lstMachine.Items.Add("No Machines")
        Else
            Dim exp
            lstMachine.Items.Add("Select Machine")
            For Each exp In RestoreView.LocalMachineList
                If exp = RestoreView.CurrentMachine Then pos = lstMachine.Items.Count
                lstMachine.Items.Add(exp)
            Next
        End If
        lstMachine.SelectedIndex = pos
        lstMachine.Refresh()

    End Sub

    ' dgp rev 9/3/2010
    Public Sub ReflectRuns()

        Dim pos = 0
        lstRuns.Items.Clear()
        lstbRuns.Items.Clear()

        If RestoreView.EachRunList.Count = 0 Then
            lstRuns.Items.Add("")
        Else
            lstRuns.Items.Add("Select Run")
            For Each dat In RestoreView.EachRunList
                If Not lstRuns.Items.Contains(dat) Then lstRuns.Items.Add(dat)
                lstbRuns.Items.Add(dat)
            Next
            lstbRuns.SelectedIndex = 0
        End If

        lstRuns.SelectedIndex = 0
        lstRuns.Refresh()
        lstbRuns.Refresh()

    End Sub

    ' dgp rev 9/3/2010 Reflect Dates
    Public Sub ReflectDates()

        lstDate.Items.Clear()
        lstbDates.Items.Clear()

        If RestoreView.UniqueDateList.Count = 0 Then
            lstDate.Items.Add("No Dates Found")
        Else
            lstDate.Items.Add("Select Date")
            For Each dat In RestoreView.UniqueDateList
                lstDate.Items.Add(dat)
            Next
            For Each dat In RestoreView.EachDateList
                lstbDates.Items.Add(dat)
            Next
        End If

        lstDate.SelectedIndex = 0
        lstbDates.SelectedIndex = 0
        lstDate.Refresh()
        lstbDates.Refresh()

    End Sub


    ' dgp rev 11/8/2011
    Public Sub ReflectUsers()

        lstUsers.Items.Clear()
        lstbUsers.Items.Clear()
        If RestoreView.UniqueUserList.Count = 0 Then
            lstUsers.Items.Add("No Users Found")
        Else
            lstUsers.Items.Add("Select User")
            For Each item In RestoreView.UniqueUserList
                lstUsers.Items.Add(item)
            Next
            For Each item In RestoreView.EachUserList
                lstbUsers.Items.Add(item)
            Next
            lstbUsers.SelectedIndex = 0
        End If
        lstUsers.SelectedIndex = 0
        lstUsers.Refresh()
        lstbUsers.Refresh()

    End Sub

    ' dgp rev 11/8/2011
    Public Sub ReflectUniqueName()

        If RestoreView.ElementList.Count = 0 Then
            lblInfo.Text = "Nothing"
        Else
            RestoreView.CurElement = RestoreView.ElementList(mCurIndex)
            lblInfo.Text = RestoreView.CurElement.<Unique>.Value
            lstbDates.SelectedIndex = mCurIndex
            lstbRuns.SelectedIndex = mCurIndex
            lstbUsers.SelectedIndex = mCurIndex
        End If

    End Sub


    ' dgp rev 6/1/2011 Restore form
    Private Sub frmRestore_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        spinScan.Visible = False
        RestoreView.TriggerLoadEvent()

    End Sub

    ' dgp rev 6/1/2011 Close    
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    ' dgp rev 11/8/2011
    Private Sub lstMachine_SelectedIndexChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstMachine.SelectedIndexChanged

        If RestoreView.CurrentMachine = lstMachine.SelectedItem Then Return
        RestoreView.CurrentMachine = lstMachine.SelectedItem

        RestoreView.TriggerSelectMachineEvent()

        '        ScanDatabase()
        RestoreView.RestoreMachine = ""
        If lstMachine.SelectedIndex = 0 Then Exit Sub

    End Sub

    Public Sub ReflectMachine()

        cmdRestore.Enabled = True
        RestoreView.RestoreMachine = lstMachine.SelectedItem

    End Sub

    ' dgp rev 11/10/2011 
    Private Function LocateRemoteLocation() As Boolean

        LocateRemoteLocation = False

    End Function

    ' dgp rev 11/7/2011 Restore
    Private Sub cmdRestore_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRestore.Click

        RestoreView.TriggerRestoreEvent()

    End Sub

    ' dgp rev 11/8/2011
    Private Sub cmdReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdReset.Click

        RestoreView.TriggerResetEvent()

    End Sub
    ' dgp rev 11/8/2011
    Private Sub lstRuns_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstRuns.SelectedIndexChanged

        If lstRuns.SelectedIndex < 1 Then Exit Sub

        RestoreView.CurrentRun = lstRuns.SelectedItem
        RestoreView.TriggerSelectRunEvent()

    End Sub

    ' dgp rev 11/8/2011
    Private Sub lstUsers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstUsers.SelectedIndexChanged

        If lstUsers.SelectedIndex < 1 Then Exit Sub
        RestoreView.CurrentUser = lstUsers.SelectedItem
        RestoreView.TriggerSelectUserEvent()

    End Sub

    Private mCurIndex As Integer

    ' dgp rev 11/8/2011
    Private Sub lstDate_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstDate.SelectedIndexChanged

        If lstDate.SelectedIndex < 1 Then Exit Sub
        RestoreView.CurrentDate = lstDate.SelectedItem
        RestoreView.TriggerSelectDateEvent()

    End Sub


    ' dgp rev 11/8/2011
    Private Sub lstbDates_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstbDates.SelectedIndexChanged

        If lstbDates.SelectedIndex = mCurIndex Then Exit Sub
        mCurIndex = lstbDates.SelectedIndex
        ReflectUniqueName()

    End Sub

    ' dgp rev 11/8/2011
    Private Sub lstbUsers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstbUsers.SelectedIndexChanged

        If lstbUsers.SelectedIndex = mCurIndex Then Exit Sub
        mCurIndex = lstbUsers.SelectedIndex
        ReflectUniqueName()

    End Sub

    ' dgp rev 11/8/2011
    Private Sub lstbRuns_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstbRuns.SelectedIndexChanged

        If lstbRuns.SelectedIndex = mCurIndex Then Exit Sub
        mCurIndex = lstbRuns.SelectedIndex
        ReflectUniqueName()

    End Sub

    ' dgp rev 11/10/2011 
    Private Sub ReflectRestoreDone()

        If Me.InvokeRequired Then
            Me.Invoke(New Windows.Forms.MethodInvoker(AddressOf ReflectRestoreDone))
        Else
            spinScan.Visible = False
        End If

    End Sub

    ' dgp rev 11/10/2011 
    Public Sub ReflectRestoreDone(ByVal Count As Short)

        RestoreView.RestoreCount = Count
        ReflectRestoreDone()

    End Sub

End Class