Public Class frmFullScanRestore

    Private mFormView As FullScanRestoreView
    Public Property FormView() As FullScanRestoreView
        Get
            Return mFormView
        End Get
        Set(ByVal value As FullScanRestoreView)
            mFormView = value
        End Set
    End Property

    Public Sub New(view As FullScanRestoreView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        FormView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub frmFullScanRestore_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        cmdRestore.Enabled = False
        FormView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectAllyears()

        lstYears.Items.Clear()
        If FormView.AllYears.Count = 0 Then
            lstYears.Items.Add("No Years")
        Else
            lstYears.Items.Add("All Years")
            For Each item In FormView.AllYears
                lstYears.Items.Add(item)
            Next
        End If
        lstYears.SelectedIndex = 0
        lstYears.Refresh()

    End Sub

    Public Sub ReflectYYYYMMDD()

        lstYYYYMMDD.Items.Clear()
        If Not FormView.AllMachines.Count = 0 Then
            For Each item In FormView.CurrentYYYYMMDDList
                lstYYYYMMDD.Items.Add(item)
            Next
        End If

    End Sub

    Public Sub ReflectRuns()

        lstRuns.Items.Clear()
        For Each run In FormView.CurrentRunList
            lstRuns.Items.Add(run)
        Next

    End Sub

    Public Sub ReflectUsers()

        lstUsers.Items.Clear()
        If Not FormView.AllMachines.Count = 0 Then
            For Each item In FormView.Users
                lstUsers.Items.Add(item)
            Next
        End If

    End Sub

    Public Sub ReflectVersion()

        Me.Text = FormView.Version

    End Sub

    Public Sub ReflectAllMachines()

        lstMachines.Items.Clear()
        If FormView.AllMachines.Count = 0 Then
            lstMachines.Items.Add("No Machines")
        Else
            lstMachines.Items.Add("All Machines")
            For Each item In FormView.AllMachines
                lstMachines.Items.Add(item)
            Next
        End If
        lstMachines.SelectedIndex = 0
        lstMachines.Refresh()

    End Sub

    Private Sub lstYears_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstYears.SelectedIndexChanged

        If lstYears.SelectedIndex > 0 Then
            FormView.CurrentFilterYear = lstYears.SelectedItem
            FormView.TriggerYearEvent()
        End If

    End Sub

    Private Sub lstYYYYMMDD_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstYYYYMMDD.SelectedIndexChanged

        cmdRestore.Enabled = False
        lstInfo.Items.Clear()
        FormView.CurrentFilterYYYYMMDD = lstYYYYMMDD.SelectedItem
        FormView.TriggerYYYYMMDDEvent()

    End Sub

    Private Sub lstUsers_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstUsers.SelectedIndexChanged

        If FormView.CurrentIndex = lstUsers.SelectedIndex Then Exit Sub
        cmdRestore.Enabled = False
        FormView.CurrentFilterUser = lstUsers.SelectedItem
        FormView.CurrentIndex = lstUsers.SelectedIndex
        FormView.TriggerUserEvent()
        lstRuns.SelectedIndex = FormView.CurrentIndex

    End Sub

    Private Sub cmdClose_Click(sender As System.Object, e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub lstMachines_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstMachines.SelectedIndexChanged

        If lstMachines.SelectedIndex = 0 Then
            FormView.CurrentFilterMachine = Nothing
        Else
            FormView.CurrentFilterMachine = lstMachines.SelectedItem
        End If
        FormView.TriggerMachineEvent()

    End Sub

    Private Sub cmdRestore_Click(sender As System.Object, e As System.EventArgs) Handles cmdRestore.Click

        FormView.TriggerRestoreEvent()

    End Sub

    Public Sub ReflectRestoreReady()

        cmdRestore.Enabled = FormView.RestoreReady

    End Sub

    Private Sub lstRuns_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstRuns.SelectedIndexChanged

        If FormView.CurrentIndex = lstRuns.SelectedIndex Then Exit Sub
        cmdRestore.Enabled = False
        FormView.CurrentIndex = lstRuns.SelectedIndex
        FormView.TriggerUserEvent()
        lstUsers.SelectedIndex = FormView.CurrentIndex

    End Sub

    Public Sub ReflectInfoHash()

        lstInfo.Items.Clear()
        Dim de As DictionaryEntry
        For Each de In FormView.DivaInfoHash
            lstInfo.Items.Add(de.Value)
        Next

    End Sub


End Class