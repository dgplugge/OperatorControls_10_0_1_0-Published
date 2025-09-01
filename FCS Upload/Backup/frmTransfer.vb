' Author: Donald G Plugge
' Date:     3/6/09
' Purpose:  Transfer and Backup Data 
Imports FCS_Classes

Public Class frmTransfer

    Dim PlaceHolder As String
    Dim arr As ArrayList

    Public objTransferRun As FCS_Classes.FCSRun

    Private Sub Waiting(ByVal flag As Boolean)

        If (flag) Then
            Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Else
            Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default
        End If

    End Sub

    ' dgp rev 5/29/09 
    Private Sub Local_Message()

        EmailText = "Your data has been copied to a network drive."
        EmailText = EmailText + vbCrLf + objDataCache.CashUser
        EmailText = EmailText + vbCrLf + objTransferRun.Unique_Prefix()
        EmailText = EmailText + vbCrLf
        EmailText = EmailText + vbCrLf + "Location file://" + objTransferRun.Backup_Alias
        EmailText = EmailText + vbCrLf + "Location file:" + objTransferRun.Backup_Path

    End Sub

    ' dgp rev 10/12/07 
    Private Sub Remote_Message()

        EmailText = "Your data has been uploaded to the Flow Lab Server."
        EmailText = EmailText + vbCrLf + objDataCache.CashUser
        EmailText = EmailText + vbCrLf + objTransferRun.Unique_Prefix()
        EmailText = EmailText + vbCrLf
        EmailText = EmailText + vbCrLf + "Please use the FCS Aria utility to download the FCS files."
        EmailText = EmailText + vbCrLf
        EmailText = EmailText + vbCrLf + "This utility can be installed from http://flowroot.nci.nih.gov/distribution/FCSAriaDeploy.msi"
        EmailText = EmailText + vbCrLf
        EmailText = EmailText + vbCrLf + "For help and an overview click http://flowroot.nci.nih.gov/OpenWiki/ow.asp?AriaDownload"

    End Sub

    Private RunCache As New DataCache
    ' dgp rev 11/1/07 Upload run or experiment info
    Private Sub Upload()

        FCS_Classes.FCSUpload.objImp.ImpersonateStart() 'creates new context using token for user
        '            Add code to run as UserName here 'everything between ImpersonateStart and ImpersonateStop will be run as the impersonated user
        objUpload.SourcePath = RunCache.CashUserPath
        objUpload.UpLoad()

        Select Case objTransferRun.CurType
            Case FCSType.Run
                ' dgp rev 10/12/07 backup to branch drive, as well as Flow Server
                If (BackupFlag) Then
                    objTransferRun.Backup()
                    Local_Message()
                Else
                    Remote_Message()
                End If

                If (objTransferRun.Good_Backup > 0) Then
                    MsgBox("Successfully Downloaded " + CStr(objTransferRun.Good_Backup) + " out of " + CStr(objTransferRun.Total_Attempts))
                    If (EmailFlag) Then Send_Location()
                End If

        End Select
        FCS_Classes.FCSUpload.objImp.ImpersonateStop()
        Waiting(False)

    End Sub


    ' dgp rev 3/6/09 Upload Files
    Private Sub cmdUpload_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdUpload.Click

        Upload()

        objTransferRun.CheckNClear()

        arr = objUpload.ReserveList
        Reflect_Reserve()
        Reflect_Status()

    End Sub

    ' dgp rev 3/11/09 Reflect the current stage of transfer
    Private Sub Reflect_Status()

        cmdUpload.Enabled = (objTransferRun.CurStage = FCS_Classes.FCSRun.Stage.Ready)
        cmdStore.Enabled = (objTransferRun.CurStage = FCS_Classes.FCSRun.Stage.Uploaded)

    End Sub

    ' dgp rev 3/6/09 Reflect Reserve
    Private Sub Reflect_Reserve()

        lstReserved.Items.Clear()
        If (arr.Count > 0) Then
            Dim item
            lstReserved.Items.Add("Select Reserve")
            For Each item In arr
                lstReserved.Items.Add(item.ToString)
                If (item.ToString.ToUpper.Contains(objUpload.AssignedRun.ToUpper)) Then lstReserved.SelectedIndex = lstReserved.Items.Count - 1
            Next
        End If
        lstReserved.Items.Add("Nothing Reserved")
        If (lstReserved.SelectedIndex = -1) Then lstReserved.SelectedIndex = 0
        lstReserved.Refresh()

    End Sub

    ' dgp rev 3/6/09 Load Form
    Private Sub frmTransfer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If (objTransferRun Is Nothing) Then Exit Sub
        lblUser.Text = objTransferRun.Upload_Info.AssignedUser
        arr = objUpload.ReserveList

        Reflect_Reserve()
        Reflect_Status()

    End Sub
    ' dgp rev 3/6/09 Close Form
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    ' dgp rev 3/10/09 Explore Target
    Private Sub cmdExplore_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdExplore.Click

        Dim results = Shell("explorer " & objUpload.Target_Path, vbNormalFocus)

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
End Class