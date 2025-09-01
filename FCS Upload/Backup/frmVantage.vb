Public Class frmVantage

    Dim MacPath As String = "\\nt-eib-10-6b16\Mac\FCS_Depot"
    Dim CurRun As String
    Dim objRun As FCS_Classes.FCSRun

    ' dgp rev 6/5/08 Reflect only the mac path runs
    Private Sub Reflect_Mac_Runs()

        Dim item
        lstRuns.Items.Clear()
        For Each item In fso.GetFolder(MacPath).SubFolders
            lstRuns.Items.Add(item.name)
            If (lstRuns.SelectedItem = CurRun) Then lstRuns.SelectedIndex = lstRuns.Items.Count - 1
        Next
        If (lstRuns.SelectedIndex = -1) Then lstRuns.SelectedIndex = lstRuns.Items.Count - 1
        lstRuns.Refresh()

    End Sub

    Private Sub frmVantage_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        cmdSelect.Enabled = False
        cmdValidate.Enabled = False
        If fso.FolderExists(MacPath) Then
            Reflect_Mac_Runs()
        Else
            MsgBox("Server Not Found", MsgBoxStyle.Information)
        End If

    End Sub
    ' dgp rev 11/15/07 Select a Run from Mac Share
    Private Sub lstRuns_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstRuns.SelectedIndexChanged

        CurRun = lstRuns.SelectedItem
        cmdValidate.Enabled = (fso.FolderExists(fso.BuildPath(MacPath, CurRun)))

    End Sub

    ' dgp rev 11/15/07 Close Form
    Private Sub cmdDone_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDone.Click

        Me.Close()

    End Sub

    ' dgp rev 11/15/07 Validate Mac Share Run
    Private Sub cmdValidate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdValidate.Click

        objRun = New FCS_Classes.FCSRun(fso.BuildPath(MacPath, CurRun))
        If (objRun.Valid_Run) Then
            lblStatus.Text = "Valid Run " + objRun.Unique_Prefix
            cmdSelect.Enabled = True
            cmdValidate.Enabled = False
        Else
            lblStatus.Text = "Invalid Run "
            cmdSelect.Enabled = False
        End If


    End Sub
    ' dgp rev 11/15/07 Select this run
    Private Sub cmdSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSelect.Click

        Prev_Path = objRun.Data_Path
        Me.Close()

    End Sub
End Class