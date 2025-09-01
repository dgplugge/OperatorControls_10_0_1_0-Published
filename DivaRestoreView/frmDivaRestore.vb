Public Class frmDivaRestore

    Private mDivaRestoreView As DivaRestoreView
    Public Property DivaRestoreView() As DivaRestoreView
        Get
            Return mDivaRestoreView
        End Get
        Set(ByVal value As DivaRestoreView)
            mDivaRestoreView = value
        End Set
    End Property

    Public Sub New(view As DivaRestoreView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        DivaRestoreView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub


    Private Sub frmDivaRestore_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdRestore.Enabled = False
        txtStatus.Enabled = False
        DivaRestoreView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectYears()

        Dim pos = 0
        lstYears.Items.Clear()
        For Each item In DivaRestoreView.YearsList
            lstYears.Items.Add(item)
            If DivaRestoreView.CurrentYear = item Then pos = lstYears.Items.Count - 1
        Next
        lstYears.SelectedIndex = pos

    End Sub

    Private Sub cmdRestore_Click(sender As Object, e As EventArgs) Handles cmdRestore.Click

        DivaRestoreView.TriggerRestoreEvent()

    End Sub

    Public Sub ReflectExperInfo()

        cmdRestore.Enabled = True
        lstInfo.Items.Clear()
        For Each item In DivaRestoreView.DivaInfo
            lstInfo.Items.Add(item)
        Next

    End Sub

    Private Sub lstYears_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstYears.SelectedIndexChanged

        cmdRestore.Enabled = False
        DivaRestoreView.CurrentYear = lstYears.SelectedItem
        DivaRestoreView.TriggerYearEvent()

    End Sub

    Public Sub ReflectUniqueUsers()

        lstUsers.Items.Clear()
        For Each item In DivaRestoreView.UniqueDisplayUsers
            lstUsers.Items.Add(item)
        Next

    End Sub

    Public Sub ReflectUniqueRuns()

        lstRuns.Items.Clear()
        For Each item In DivaRestoreView.UserRunList
            lstRuns.Items.Add(item)
        Next

    End Sub

    Public Sub ReflectFormClear()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectFormClear))
        Else
            lstYYYYMMDD.Items.Clear()
            lstUsers.Items.Clear()
            lstRuns.Items.Clear()
            lstInfo.Items.Clear()
        End If

    End Sub

    Public Sub ReflectRestoreList()


    End Sub

    Public Sub ReflectRestoreUniqueDatesList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectRestoreUniqueDatesList))
        Else
            lstYYYYMMDD.Items.Clear()
            If DivaRestoreView.UniqueDates IsNot Nothing Then
                If DivaRestoreView.UniqueDates IsNot Nothing Then
                    For Each Item In DivaRestoreView.UniqueDates
                        lstYYYYMMDD.Items.Add(Item)
                    Next
                End If
            End If
        End If

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub lstYYYYMMDD_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstYYYYMMDD.SelectedIndexChanged

        cmdRestore.Enabled = False
        If DivaRestoreView.CurrentDate = lstYYYYMMDD.SelectedItem Then Exit Sub
        lstInfo.Items.Clear()
        lstRuns.Items.Clear()
        DivaRestoreView.CurrentDate = lstYYYYMMDD.SelectedItem
        DivaRestoreView.TriggerYYYYMMDDEvent()

    End Sub

    Private Sub lstUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstUsers.SelectedIndexChanged

        cmdRestore.Enabled = False
        If DivaRestoreView.CurrentUser = lstUsers.SelectedItem Then Exit Sub
        lstInfo.Items.Clear()
        lstRuns.Items.Clear()

        DivaRestoreView.CurrentUser = lstUsers.SelectedItem
        DivaRestoreView.TriggerUserEvent()

    End Sub

    Private Sub lstRuns_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstRuns.SelectedIndexChanged

        cmdRestore.Enabled = False
        DivaRestoreView.CurrentRun = lstRuns.SelectedItem
        DivaRestoreView.TriggerRunEvent()

    End Sub
    Private Sub cmdRefreshScan_Click(sender As Object, e As EventArgs) Handles cmdRefreshScan.Click

        DivaRestoreView.TriggerScanEvent

    End Sub

    Public Sub ReflectScanEvent()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectScanEvent))
        Else
            txtStatus.Text = DivaRestoreView.Status
        End If


    End Sub



End Class
