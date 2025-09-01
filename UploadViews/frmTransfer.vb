' Author: Donald G Plugge
' Date:     3/6/09
' Purpose:  Transfer and Backup Data 
Imports System.Threading

Public Class frmTransfer

    Private mTransferView As TransferView
    Public Property TransferView() As TransferView
        Get
            Return mTransferView
        End Get
        Set(ByVal value As TransferView)
            mTransferView = value
        End Set
    End Property

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Public Sub New(view As TransferView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        TransferView = view

    End Sub

    Dim PlaceHolder As String

    Public Sub Waiting(ByVal flag As Boolean)

        If (flag) Then
            Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Else
            Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default
        End If

    End Sub


    Public Sub ReflectStatus()

        If TransferView.BusyFlag Then
            cmdUpload.BackColor = FormUploadBusyColor
        Else
            cmdUpload.BackColor = FormUploadDefaultColor
        End If

    End Sub



    Public Sub ReflectUploadProgress()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectUploadProgress))
        Else
            If TransferView.CurrentIndex = 1 Then progUpload.Maximum = TransferView.CurrentTotal
            progUpload.Value = TransferView.CurrentIndex
            progUpload.Refresh()
        End If

    End Sub

    Public Sub ReflectTransferUpdate()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectTransferUpdate))
        Else
            If progUpload.Value < progUpload.Maximum Then progUpload.Value += 1
            progUpload.Refresh()
        End If
    End Sub


    Public Sub ReflectLoopUpdate()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectLoopUpdate))
        Else
            If progOverall.Value < progOverall.Maximum Then progOverall.Value += 1
            progOverall.Refresh()
        End If
    End Sub

    Public Sub ReflectTransferInit()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectTransferInit))
        Else
            progUpload.Maximum = TransferView.TransferCount
            progUpload.Value = 0
            progUpload.Refresh()
        End If
    End Sub

    Public Sub ReflectLoopInit()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectLoopInit))
        Else
            progOverall.Maximum = TransferView.LoopCount
            progOverall.Value = 0
            progOverall.Refresh()
        End If
    End Sub

    Public Sub ReflectBackupProgress()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectBackupProgress))
        Else
            If TransferView.CurrentIndex = 1 Then progOverall.Maximum = TransferView.CurrentTotal
            progOverall.Value = TransferView.CurrentIndex
            progOverall.Refresh()
        End If

    End Sub

    Private FormUploadBusyColor As Color = Color.OrangeRed
    Private FormUploadDefaultColor As Color

    ' dgp rev 3/6/09 Upload Files
    Private Sub cmdUpload_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdUpload.Click

        ' dgp rev 8/18/2020
        cmdUpload.BackColor = FormUploadBusyColor
        TransferView.TriggerStartUploadEvent()

    End Sub

    ' dgp rev 3/11/09 Reflect the current stage of transfer
    Public Sub Reflect_Status()

        cmdUpload.Enabled = TransferView.UploadFlag
        cmdStore.Enabled = TransferView.StoreFlag

    End Sub

    ' dgp rev 3/6/09 Reflect Reserve
    Public Sub Reflect_Reserve()

        lstReserved.Items.Clear()
        If (TransferView.ReserveList.Count > 0) Then
            Dim item
            lstReserved.Items.Add("Select Reserve")
            For Each item In TransferView.ReserveList
                lstReserved.Items.Add(item.ToString)
                If (item.ToString.ToUpper.Contains(TransferView.AssignedRun.ToUpper)) Then lstReserved.SelectedIndex = lstReserved.Items.Count - 1
            Next
        Else
            lstReserved.Items.Add("Nothing Reserved")
        End If

        If (lstReserved.SelectedIndex = -1) Then lstReserved.SelectedIndex = 0
        lstReserved.Refresh()

    End Sub

    ' dgp rev 3/6/09 Load Form
    Private Sub frmTransfer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        FormUploadDefaultColor = cmdUpload.BackColor
        TransferView.TriggerLoadEvent()

    End Sub
    ' dgp rev 3/6/09 Close Form
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

        TransferView.TriggerFormClearEvent()
        Me.Close()

    End Sub

    ' dgp rev 3/10/09 Explore Target
    Private Sub cmdExplore_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdExplore.Click

        Dim results = Shell("explorer " & TransferView.UploadTargetPath, vbNormalFocus)

    End Sub

    Private Sub lstReserved_SelectedIndexChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstReserved.SelectedIndexChanged

        cmdUpload.Enabled = (lstReserved.SelectedIndex > 0)

        If lstReserved.SelectedIndex = 0 Then Exit Sub

        PlaceHolder = lstReserved.SelectedItem

    End Sub

    ' dgp rev 3/11/09 Store Data offline production system
    Private Sub cmdStore_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdStore.Click

        Reflect_Status()

    End Sub

    Sub ReflectUser()

        lblUser.Text = TransferView.AssignedUser

    End Sub

    Public Sub ReflectNotBusy()

        cmdUpload.BackColor = FormUploadDefaultColor

    End Sub

    Public Sub CloseForm()
        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf CloseForm))
        Else
            Me.Close()
        End If
    End Sub

End Class