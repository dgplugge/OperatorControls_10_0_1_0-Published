Imports System.Windows.Forms
Imports FCS_Classes

Public Class frmVerify

    Public FormUpload As FCSUpload

    Private Sub ReflectExistingRuns()

        lstExistingRuns.Items.Clear()
        Dim pos = 0
        If FormUpload IsNot Nothing Then
            If Not ServerVerifyInstance.ExistingDataList.Count = 0 Then
                Dim item
                For Each item In ServerVerifyInstance.ExistingDataList
                    lstExistingRuns.Items.Add(System.IO.Path.GetFileNameWithoutExtension(item))
                Next
                lstExistingRuns.SelectedIndex = ServerVerifyInstance.ExistingDataList.Count - 1
            End If
        End If
        lstExistingRuns.Refresh()

    End Sub

    Private Sub frmVerify_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        If FormUpload.CacheDataExists Then
            mServerVerify = New ServerVerify(FormUpload.CacheDataPath)
            ReflectExistingRuns()
        End If

    End Sub

    Private mExistingDataPath

    Private Sub ReflectVerifyEvent()

        txtTransferStatus.BackColor = Drawing.Color.Green
        Dim item
        For Each item In System.IO.Directory.GetFiles(mExistingDataPath)
            lstTransferFiles.Items.Add(System.IO.Path.GetFileName(item))
        Next
        lstTransferFiles.SelectedIndex = 0
        txtTransferStatus.BackColor = Drawing.Color.Red

    End Sub

    Private mSuccessFlag As Boolean
    Private mVerifyIndex
    Private mVerifyCount

    Private Sub ReflectProgressBar()

        pbTransfer.Value = mVerifyIndex

    End Sub

    Private Sub ReflectVerifyStatus(idx As Integer, total As Integer)

        mVerifyCount = total
        mVerifyIndex = idx
        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectProgressBar))
        Else
            ReflectProgressBar()
        End If

    End Sub

    Private Sub ReflectVerifyDone()

        If mSuccessFlag Then
            txtTransferStatus.BackColor = Drawing.Color.Green
        Else
            txtTransferStatus.BackColor = Drawing.Color.Red
        End If
        Dim item
        For Each item In System.IO.Directory.GetFiles(ServerVerifyInstance.ExistingDataList(lstExistingRuns.SelectedIndex))
            lstTransferFiles.Items.Add(System.IO.Path.GetFileName(item))
        Next
        lstTransferFiles.SelectedIndex = 0
    End Sub

    Private Sub ReflectVerifyDone(flag As Boolean)

        mSuccessFlag = flag
        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectVerifyDone))
        Else
            ReflectVerifyDone()
        End If

    End Sub

    Private Sub ReflectTransferStatus()

        lstTransferFiles.Items.Clear()
        txtTransferStatus.BackColor = Control.DefaultBackColor
        If ServerVerifyInstance.ExistingDataList.Count = 0 Then
            txtTransferStatus.BackColor = Drawing.Color.Yellow
        Else
            AddHandler ServerVerifyInstance.VerifyEvent, AddressOf ReflectVerifyStatus
            AddHandler ServerVerifyInstance.VerifyDoneEvent, AddressOf ReflectVerifyDone
            pbTransfer.Maximum = System.IO.Directory.GetFiles(ServerVerifyInstance.ExistingDataList(lstExistingRuns.SelectedIndex)).Length * 2
            ServerVerifyInstance.VerifyThread(ServerVerifyInstance.ExistingDataList(lstExistingRuns.SelectedIndex))
        End If
        lstTransferFiles.Refresh()

    End Sub

    Private mServerVerify As ServerVerify
    Public ReadOnly Property ServerVerifyInstance As ServerVerify
        Get
            Return mServerVerify
        End Get
    End Property

    ' dgp rev 6/26/2013
    Private Sub lstExistingRuns_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lstExistingRuns.SelectedIndexChanged

        mExistingDataPath = ServerVerifyInstance.ExistingDataList(lstExistingRuns.SelectedIndex)

    End Sub

    Private Sub cmdClear_Click(sender As System.Object, e As System.EventArgs) Handles cmdClear.Click

        HelperClasses.Utility.DeleteTree(mExistingDataPath)

    End Sub

    Private Sub cmdVerify_Click(sender As System.Object, e As System.EventArgs) Handles cmdVerify.Click

        mServerVerify = New ServerVerify(FormUpload.CacheDataPath)
        ReflectTransferStatus()

    End Sub
End Class