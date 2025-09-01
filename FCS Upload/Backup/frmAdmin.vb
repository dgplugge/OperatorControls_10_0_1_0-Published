Imports FCS_Classes

Public Class frmAdmin

    Private mWorkingUser

    ' dgp rev 7/10/07 Reflect all available users
    Private Sub Reflect_List()

        lstNCIUsers.Items.Clear()
        lstNCIUsers.Items.Add("Select User")
        Dim item
        For Each item In UserList
            lstNCIUsers.Items.Add(item)
            If (objDataCache.CashUserExists) Then
                If (item = objDataCache.CashUser) Then lstNCIUsers.SelectedIndex = lstNCIUsers.Items.Count - 1
            End If
        Next
        If (lstNCIUsers.SelectedIndex = -1) Then lstNCIUsers.SelectedIndex = 0
        lstNCIUsers.Refresh()

    End Sub

    Private Sub frmAdmin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Reflect_List()

    End Sub

    Private Sub lstNCIUsers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstNCIUsers.SelectedIndexChanged

        mWorkingUser = lstNCIUsers.SelectedItem

    End Sub

    Private Sub cmdGlobal_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdGlobal.Click

        If (objCurRun.ServerChksumXMLExists) Then
            Dim results = Shell("explorer " & objCurRun.ServerChkSumPath, vbNormalFocus)
        End If

    End Sub

End Class