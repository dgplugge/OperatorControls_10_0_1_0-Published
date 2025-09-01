' Name:     Post Collection 
' Author:   Donald G Plugge
' Date:     6/9/09
' Purpose:  Post Collection Processing of FCS Run
Imports HelperClasses
Imports FCS_Classes
Imports Form_Class

Public Class frmRunProtocol

    ' dgp rev 6/9/09 local variable section
    Private Table_Path
    Private CurFilename As String
    Private env_date As String = DateTime.Now.ToString("yyMMdd")
    Private Upload_Path As String
    Private CurProtocol As String
    Private TablesFlag As Boolean
    Private objFCSTable As FCSTable


    ' dgp rev 6/9/09 Public Input/Output Section
    Public CurUser = Nothing
    Public CurRun As FCSRun

    ' dgp rev 6/9/09
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    ' dgp rev 4/16/09 Reflect the current protocols
    Private Sub Reflect_Protocols()

        lstProtocols.Items.Clear()
        If (TablesFlag) Then
            lstProtocols.Items.Add("Select Protocol")
            Dim item
            Dim file As System.IO.FileInfo
            For Each item In System.IO.Directory.GetFiles(Table_Path, "*.xml")
                file = New System.IO.FileInfo(item)
                lstProtocols.Items.Add(file.Name.ToUpper.Replace(".XML", ""))
            Next
        Else
            lstProtocols.Items.Add("No Protocols")
        End If
        lstProtocols.SelectedIndex = 0
        lstProtocols.Refresh()

    End Sub

    ' dgp rev 4/16/09
    Private Function ProtocolScan() As Boolean

        ProtocolScan = False
        CurFilename = FlowServer.Username + "_" + env_date
        Dim RemoteRoot = String.Format("\\{0}\{1}\Users\{2}", FlowServer.FlowServer, FlowServer.ShareFlow, CurUser)

        Upload_Path = fso.BuildPath(RemoteRoot, "Settings")
        Upload_Path = fso.BuildPath(Upload_Path, "Tables")
        Table_Path = Upload_Path
        '            Table_Path = fso.BuildPath(FlowStructure.Settings, "Tables")

        If (Utility.Create_Tree(Table_Path)) Then
            If (System.IO.Directory.Exists(Table_Path)) Then
                TablesFlag = System.IO.Directory.GetFiles(Table_Path, "*.xml").Length > 0
                If (TablesFlag) Then
                    CurProtocol = System.IO.Directory.GetFiles(Table_Path, "*.xml").GetValue(0)
                End If
            End If
            CurProtocol = CurFilename
        End If

    End Function

    ' dgp rev 6/9/09
    Private Sub frmProcess_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If (CurUser Is Nothing) Then CurUser = FlowServer.Username
        lblRunCnt.Text = CurRun.FCS_cnt.ToString + " FCS Files"
        ProgressSave.Hide()
        ProtocolScan()
        Reflect_Protocols()

    End Sub

    ' dgp rev 3/6/09 Edit Protocol
    Private Sub cmdEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEdit.Click

        Dim frm As New Form_Class.frmTable

        frm.TableInstance = objFCSTable
        frm.ShowDialog()

    End Sub

    ' dgp rev 6/9/09
    Private Sub lstProtocols_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstProtocols.SelectedIndexChanged

        If lstProtocols.SelectedIndex = 0 Then
            objFCSTable = Nothing
            cmdMerge.Enabled = False
        Else
            objFCSTable = New FCSTable(System.IO.Path.Combine(Table_Path, lstProtocols.SelectedItem + ".xml"))
            lblProtocolCnt.Text = objFCSTable.Tubes.ToString + " Protocol Tubes "
            cmdMerge.Enabled = (CurRun.FCS_cnt = objFCSTable.Tubes)
        End If
        cmdEdit.Enabled = objFCSTable IsNot Nothing

    End Sub

    ' dgp rev 6/9/09 Merge Protocol into Run
    Private Sub cmdMerge_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdMerge.Click

        CurRun.Protocol = objFCSTable
        If (CurRun.Merge()) Then
            MsgBox("Successful merge of protocol", MsgBoxStyle.Information)
            If CurRun.SaveInternal Then
                MsgBox("Successful save", MsgBoxStyle.Information)
                Exit Sub
            End If
        End If
        MsgBox("Merge Problem", MsgBoxStyle.Information)

    End Sub

    Private RunCache As New DataCache

    ' dgp rev 6/11/09 Verify all cached FCS files match original data 
    Private Function VerifyCache() As Boolean

        VerifyCache = False
        Dim objFCS As FCS_File
        Dim item
        If (RunCache.CashDataExists) Then
            For Each item In System.IO.Directory.GetFiles(RunCache.CashDataPath)
                VerifyCache = True
                objFCS = New FCS_File(item)
                If (Not CurRun.ChkSum_List.ContainsKey(objFCS.ChkSumStr)) Then VerifyCache = False
            Next
        End If

    End Function

    ' dgp rev 6/10/09 Verify Cached Data Integrity
    Private Sub cmdVerify_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdVerify.Click

        If (VerifyCache()) Then
            MsgBox("Valid Cache", MsgBoxStyle.Information)
        Else
            MsgBox("Failure: Cache does not match original data", MsgBoxStyle.Information)
        End If

    End Sub
End Class