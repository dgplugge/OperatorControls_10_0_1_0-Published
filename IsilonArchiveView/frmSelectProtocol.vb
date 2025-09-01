' Name:     Post Collection 
' Author:   Donald G Plugge
' Date:     6/9/09
' Purpose:  Post Collection Processing of FCS Run

Public Class frmSelectProtocol

    ' dgp rev 6/9/09 local variable section
    Private Table_Path
    Private CurFilename As String
    Private env_date As String = DateTime.Now.ToString("yyMMdd")
    Private Upload_Path As String
    Private CurProtocol As String
    Private TablesFlag As Boolean
    '    Public FormFCSProtocol As FCSTable = Nothing

    ' dgp rev 6/9/09 Public Input/Output Section
    Public FormUser = Nothing
    'Public FormFCSRun As FCSRun

    ' dgp rev 6/9/09
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSelect.Click

        Me.Close()

    End Sub

    ' dgp rev 4/16/09 Reflect the current protocols
    Private Sub Reflect_Protocols()

        Dim curprot = ""
        '        If FormFCSProtocol IsNot Nothing Then curprot = FormFCSProtocol.ProtocolName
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
        lstProtocols.SelectedIndex = lstProtocols.Items.Count - 1
        lstProtocols.Refresh()

    End Sub

    ' dgp rev 4/16/09
    Private Function ProtocolScan() As Boolean

        'dgp        ProtocolScan = False
        'dgp        CurFilename = FormUser + "_" + env_date
        'dgp        Dim RemoteRoot = String.Format("\\{0}\{1}\Users\{2}", FlowServer.FlowServer, FlowServer.ShareFlow, FormUser)
        'dgp
        'dgp        Upload_Path = System.IO.Path.Combine(RemoteRoot, "Settings")
        'dgp        Upload_Path = System.IO.Path.Combine(Upload_Path, "Tables")
        'dgp        Table_Path = Upload_Path
        'dgp        '            Table_Path = fso.BuildPath(FlowStructure.Settings, "Tables")
        'dgp
        'dgp        If (Utility.Create_Tree(Table_Path)) Then
        'dgp            If (System.IO.Directory.Exists(Table_Path)) Then
        'dgp                TablesFlag = System.IO.Directory.GetFiles(Table_Path, "*.xml").Length > 0
        'dgp                If (TablesFlag) Then
        'dgp                    CurProtocol = System.IO.Directory.GetFiles(Table_Path, "*.xml").GetValue(0)
        'dgp                End If
        'dgp            End If
        'dgp            CurProtocol = CurFilename
        'dgp        End If

    End Function

    Private mHeaderName As ArrayList

    ' dgp rev 8/5/2010 
    Private Sub RebuildProtocol()

        'dgp        Dim idx
        'dgp        Dim tbProx As TextBox
        'dgp        mHeaderName = New ArrayList
        'dgp        For idx = 1 To FormFCSProtocol.Get_Keys.Count
        'dgp            If idx > GBProtocol.Controls.Count Then
        'dgp                tbProx = New System.Windows.Forms.TextBox()
        'dgp                tbProx.Location = New System.Drawing.Point(tbPro1.Location.X, tbPro1.Location.Y + (mYIncr * (idx - 1)))
        'dgp                tbProx.Name = String.Format("tbPro{0}", idx)
        'dgp                tbProx.Size = New System.Drawing.Size(tbPro1.Size)
        'dgp                tbProx.TabIndex = 0
        'dgp                tbProx.Tag = idx - 1
        'dgp                AddHandler tbProx.MouseDown, AddressOf Source_MouseDown
        'dgp                AddHandler tbProx.GotFocus, AddressOf tbPro_TextChanged
        'dgp                Me.GBProtocol.Size = New Point(Me.GBProtocol.Size.Width, Me.GBProtocol.Size.Height + mYIncr)
        'dgp                Me.GBProtocol.Controls.Add(tbProx)
        'dgp            End If
        'dgp            mHeaderName.Add(FormFCSProtocol.Get_Keys.Item(idx - 1))
        'dgp            Me.GBProtocol.Controls.Item(idx - 1).text = FormFCSProtocol.Get_Keys.Item(idx - 1)
        'dgp        Next
        'dgp        If FormFCSProtocol.Get_Keys.Count < GBProtocol.Controls.Count Then
        'dgp            For idx = FormFCSProtocol.Get_Keys.Count To GBProtocol.Controls.Count - 1
        'dgp                GBProtocol.Controls.RemoveAt(FormFCSProtocol.Get_Keys.Count)
        'dgp                Me.GBProtocol.Size = New Point(Me.GBProtocol.Size.Width, Me.GBProtocol.Size.Height - mYIncr)
        'dgp            Next
        'dgp        End If
        'dgp        If GBPSelect.Height < GBProtocol.Height Then
        'dgp            Dim largest = GBProtocol.Height
        'dgp            Me.Size = New Size(Me.Width, largest + mGroupDiff)
        'dgp            Me.Refresh()
        'dgp        Else
        'dgp            Dim largest = GBPSelect.Height
        'dgp            Me.Size = New Size(Me.Width, largest + mGroupDiff)
        'dgp            Me.Refresh()
        'dgp        End If
        'dgp
    End Sub

    Private mXStart As Int16
    Private mYStart As Int16
    Private mXIncr As Int16
    Private mYIncr As Int16
    Private mGroupHeight As Int16
    Private mGroupDiff As Int16

    'dgp rev 8/6/2010 Add Text Handler
    Private Sub AddTextHandlers()

        'dgp        Dim control As Control
        'dgp        For Each control In Me.GBProtocol.Controls
        'dgp            AddHandler control.TextChanged, AddressOf tbProx_TextChanged
        'dgp        Next
        'dgp
    End Sub

    Private mText As String

    ' Start a drag.
    Private Sub Source_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        ' Make a DataObject.
        'dgp    Dim data_object As New DataObject
        'dgp
        'dgp    data_object.SetData(DataFormats.Text, sender.Text)
        'dgp
        'dgp    sender.DoDragDrop(data_object, DragDropEffects.Copy)
        'dgp
        'dgp    mText = sender.Text
        'dgp
    End Sub

    ' dgp rev 2/13/07 onetime routine, scan users on server
    ' zzz scan server for initial user data
    Private Sub Reflect_Users()

        'dgp    Dim item
        'dgp
        'dgp    lstUsers.Items.Clear()
        'dgp    If (NIHNet.FlowLabUsers.Count > 0) Then
        'dgp        For Each item In NIHNet.FlowLabUsers
        'dgp            lstUsers.Items.Add(item)
        'dgp            If (item.ToString.ToLower = FormUser.ToLower) Then lstUsers.SelectedIndex = lstUsers.Items.Count - 1
        'dgp        Next
        'dgp    Else
        'dgp        ' if no users found
        'dgp        lstUsers.Items.Add("No Users")
        'dgp    End If
        'dgp    ' if no selection then select last item
        'dgp    If (lstUsers.SelectedIndex = -1) Then lstUsers.SelectedIndex = lstUsers.Items.Count - 1

    End Sub

    ' dgp rev 6/9/09
    Private Sub frmProcess_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'dgp    mYIncr = Math.Abs(tbPro1.Location.Y - tbPro2.Location.Y)
        'dgp    mGroupDiff = Me.Height - GBPSelect.Height
        'dgp
        'dgp    If (FormUser Is Nothing) Then FormUser = FlowServer.Username
        'dgp    If (FormFCSRun IsNot Nothing) Then
        'dgp        lblRunCnt.Text = FormFCSRun.FCS_cnt.ToString + " FCS Files"
        'dgp    End If
        'dgp    ProgressSave.Hide()

        Reflect_Users()

        ProtocolScan()

        Reflect_Protocols()

        AddTextHandlers()

    End Sub

    ' dgp rev 3/6/09 Edit Protocol
    Private Sub cmdEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEdit.Click

        'dgp    Dim frm As New Form_Class.frmProtocol
        'dgp
        'dgp    frm.FormFCSProtocol = FormFCSProtocol
        'dgp    frm.ShowDialog()
        'dgp
    End Sub

    ' dgp rev 6/9/09
    Private Sub lstProtocols_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstProtocols.SelectedIndexChanged

        'dgp        If lstProtocols.SelectedIndex = 0 Then
        'dgp            FormFCSProtocol = Nothing
        'dgp        Else
        'dgp            FormFCSProtocol = New FCSTable(System.IO.Path.Combine(Table_Path, lstProtocols.SelectedItem + ".xml"))
        'dgp            RebuildProtocol()
        'dgp            lblProtocolCnt.Text = FormFCSProtocol.Tubes.ToString + " Protocol Tubes "
        'dgp            '            cmdMerge.Enabled = (CurRun.FCS_cnt = objFCSTable.Tubes)
        'dgp            If FormFCSRun IsNot Nothing Then
        'dgp                FormFCSRun.Protocol = FormFCSProtocol
        'dgp            End If
        'dgp        End If
        'dgp
        'dgp        cmdEdit.Enabled = FormFCSProtocol IsNot Nothing
        'dgp        AddTextHandlers()
        'dgp
    End Sub

    'dgp    Private RunCache As FCSUpload

    ' dgp rev 6/11/09 Verify all cached FCS files match original data 
    Private Function VerifyCache() As Boolean

        'dgp    VerifyCache = False
        'dgp    Dim objFCS As FCS_File
        'dgp    Dim item
        'dgp    If (RunCache.CacheDataExists) Then
        'dgp        For Each item In System.IO.Directory.GetFiles(RunCache.CacheDataPath)
        'dgp            VerifyCache = True
        'dgp            objFCS = New FCS_File(item)
        'dgp            If (Not FormFCSRun.ChkSum_List.ContainsKey(objFCS.ChkSumStr)) Then VerifyCache = False
        'dgp        Next
        'dgp    End If

    End Function

    ' dgp rev 6/10/09 Verify Cached Data Integrity
    Private Sub cmdVerify_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If (VerifyCache()) Then
            MsgBox("Valid Cache", MsgBoxStyle.Information)
        Else
            MsgBox("Failure: Cache does not match original data", MsgBoxStyle.Information)
        End If

    End Sub

    ' dgp rev 7/20/2010 use the selected protocol
    Private Sub cmdReportCache_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.Close()

    End Sub

    ' dgp rev 8/9/2010 Text Changed for protocol header
    Private Sub tbProx_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        'dgp    Dim idx = CInt(sender.tag)
        'dgp    mHeaderName.Item(idx) = sender.text
        'dgp    NewMatches()
        'dgp
        'dgp    cmdUpdate.ForeColor = Color.Maroon
        'dgp
    End Sub

    Private mNewProKeys As Dictionary(Of String, String)

    ' dgp rev 8/5/2010 
    Private Sub NewMatches()

        mNewProKeys = New Dictionary(Of String, String)
        If (mHeaderName.Count = 0) Then Return

        Dim key
        Dim item
        ' dgp rev 8/5/2010 loop thru current protocol and look for matches
        'dgp        For Each item In mHeaderName
        'dgp            key = FCSAntibodies.FindMatch(item)
        'dgp            If key <> "" And Not mNewProKeys.ContainsKey(key) Then mNewProKeys.Add(key, item)
        'dgp        Next

    End Sub

    ' dgp rev 8/6/2010 Update with the new header data
    Private Sub cmdUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdUpdate.Click

        'dgp        Dim idx
        'dgp        For idx = 0 To mHeaderName.Count - 1
        'dgp            FormFCSProtocol.myTable.Columns(idx).columnname = mHeaderName(idx)
        'dgp        Next
        'dgp        FormFCSProtocol.Save_Table()
        'dgp
        'dgp    cmdUpdate.ForeColor = Color.Black

    End Sub

    ' dgp rev 10/1/2010 Drop Match
    Private Sub tbMatch_DragEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs)

        'dgp        If e.Data.GetDataPresent(DataFormats.Text) Then
        'dgp            e.Effect = DragDropEffects.Copy
        'dgp        End If
        'dgp
    End Sub

    ' dgp rev 10/1/2010 
    Private Sub tbPro_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        mText = sender.text

    End Sub

    ' dgp rev 10/14/2010 Select User
    Private Sub lstUsers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstUsers.SelectedIndexChanged

        If lstUsers.SelectedIndex = 0 Then Exit Sub
        FormUser = lstUsers.SelectedItem

        ProtocolScan()

        Reflect_Protocols()

    End Sub
    ' dgp rev 10/15/2010 
    Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click

        'dgp        FormFCSProtocol = Nothing
        Me.Close()

    End Sub
End Class