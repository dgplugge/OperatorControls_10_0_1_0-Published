' Name:     Post Collection 
' Author:   Donald G Plugge
' Date:     6/9/09
' Purpose:  Post Collection Processing of FCS Run
Imports HelperClasses
Imports System.IO

Public Class frmRunProtocol

    Private mRunProtocolView As RunProtocolView
    Public Property RunProtocolView() As RunProtocolView
        Get
            Return mRunProtocolView
        End Get
        Set(ByVal value As RunProtocolView)
            mRunProtocolView = value
        End Set
    End Property

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Public Sub New(view As RunProtocolView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        RunProtocolView = view

    End Sub



    ' dgp rev 6/9/09
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

        RunProtocolView.FormFCSProtocol = Nothing
        Me.Close()

    End Sub

    ' dgp rev 4/27/2011 
    Private Sub Reflect_Protocols()

        Dim pos = 0

        lstprotocols.Items.Clear()
        lstDates.Items.Clear()
        If (RunProtocolView.TablesFlag) Then
            lstprotocols.Items.Add("Select Protocol")
            lstDates.Items.Add("Select Date")
        Else
            lstprotocols.Items.Add("No Protocols")
            lstDates.Items.Add("No Dates")
        End If
        lstprotocols.SelectedIndex = pos
        lstDates.SelectedIndex = pos
        lstprotocols.Refresh()
        lstDates.Refresh()

    End Sub

    Public Sub ReflectProtocolFileList()

        lstprotocols.Items.Clear()

        Dim pos = 0
        If (Not RunProtocolView.ProtocolFileList.Count = 0) Then
            pos = RunProtocolView.ProtocolFileList.Count - 1
            For Each item In RunProtocolView.ProtocolFileList
                lstprotocols.Items.Add(item)
            Next
        Else
            lstprotocols.Items.Add("No Protocols")
        End If
        lstprotocols.SelectedIndex = pos

    End Sub

    Private mHeaderName As ArrayList

    Public Sub ReflectMergeActive()

        cmdMerge.Enabled = True

    End Sub

    ' dgp rev 8/5/2010 
    Public Sub RebuildProtocol()

        Dim idx
        Dim tbProx As TextBox
        mHeaderName = New ArrayList
        For idx = 1 To RunProtocolView.FormFCSProtocol.ProtocolHeadings.Count
            If idx > GBProtocol.Controls.Count Then
                tbProx = New System.Windows.Forms.TextBox()
                tbProx.Location = New System.Drawing.Point(tbPro1.Location.X, mYStart + (mYIncr * (idx - 1)))
                tbProx.Name = String.Format("tbPro{0}", idx)
                tbProx.Size = New System.Drawing.Size(tbPro1.Size)
                tbProx.TabIndex = 0
                tbProx.Tag = idx - 1
                AddHandler tbProx.MouseDown, AddressOf Source_MouseDown
                AddHandler tbProx.GotFocus, AddressOf tbPro_TextChanged
                Me.GBProtocol.Size = New Point(Me.GBProtocol.Size.Width, Me.GBProtocol.Size.Height + mYIncr)
                Me.GBProtocol.Controls.Add(tbProx)
            End If
            mHeaderName.Add(RunProtocolView.FormFCSProtocol.ProtocolHeadings.Item(idx - 1))
            Me.GBProtocol.Controls.Item(idx - 1).text = RunProtocolView.FormFCSProtocol.ProtocolHeadings.Item(idx - 1)
        Next
        If RunProtocolView.FormFCSProtocol.ProtocolHeadings.Count < GBProtocol.Controls.Count Then
            For idx = RunProtocolView.FormFCSProtocol.ProtocolHeadings.Count To GBProtocol.Controls.Count - 1
                GBProtocol.Controls.RemoveAt(RunProtocolView.FormFCSProtocol.ProtocolHeadings.Count)
                Me.GBProtocol.Size = New Point(Me.GBProtocol.Size.Width, Me.GBProtocol.Size.Height - mYIncr)
            Next
        End If
        If GBProtocol.Height > GBMerge.Height Then
            Dim largest = Math.Max(GBProtocol.Height, GBPars.Height)
            Me.Size = New Size(Me.Width, largest + mGroupDiff)
            Me.Refresh()
        End If

    End Sub

    ' dgp rev 8/5/2010 
    Private Sub RebuildParameters()

        Dim idx
        Dim tbParx As TextBox
        For idx = 1 To RunProtocolView.FormFCSRun.ParList.Count
            If idx > GBPars.Controls.Count Then
                tbParx = New System.Windows.Forms.TextBox()
                tbParx.ReadOnly = True
                tbParx.AllowDrop = True
                tbParx.Location = New System.Drawing.Point(mXStart, mYStart + (mYIncr * (idx - 1)))
                tbParx.Name = String.Format("tbPar{0}", idx)
                tbParx.Size = New System.Drawing.Size(tbPar1.Size)
                tbParx.TabIndex = 0
                Me.GBPars.Size = New Point(Me.GBPars.Size.Width, Me.GBPars.Size.Height + mYIncr)
                Me.GBPars.Controls.Add(tbParx)
            End If
            If idx > GBMatches.Controls.Count Then
                tbParx = New System.Windows.Forms.TextBox()
                tbParx.ReadOnly = True
                tbParx.AllowDrop = True
                tbParx.Location = New System.Drawing.Point(tbMatch1.Location.X, mYStart + (mYIncr * (idx - 1)))
                tbParx.Name = String.Format("tbMatch{0}", idx)
                tbParx.Tag = idx
                tbParx.Size = New System.Drawing.Size(tbMatch1.Size)
                tbParx.TabIndex = 0
                tbParx.ReadOnly = True
                AddHandler tbParx.DragEnter, AddressOf tbMatch_DragEnter
                AddHandler tbParx.DragDrop, AddressOf tbMatch_DragDrop
                Me.GBMatches.Size = New Point(Me.GBMatches.Size.Width, Me.GBMatches.Size.Height + mYIncr)
                Me.GBMatches.Controls.Add(tbParx)
            End If
            Me.GBPars.Controls.Item(idx - 1).text = RunProtocolView.FormFCSRun.ParList.Item(idx - 1)
        Next
        If GBPars.Height > GBMerge.Height Then
            Me.Size = New Size(Me.Width, GBPars.Height + mGroupDiff)
            Me.Refresh()
        End If

    End Sub

    Private mXStart As Int16
    Private mYStart As Int16
    Private mXIncr As Int16
    Private mYIncr As Int16
    Private mGroupHeight As Int16
    Private mGroupDiff As Int16

    ' dgp rev 8/5/2010 Scan Parameters from FCS Run's first file
    Private Sub ScanParameters()

        mXStart = tbPar1.Location.X
        mYStart = tbPar1.Location.Y
        mXIncr = tbPar2.Location.X - mXStart
        mYIncr = tbPar2.Location.Y - mYStart
        mGroupHeight = GBMerge.Size.Height
        mGroupDiff = Me.Height - mGroupHeight

    End Sub

    'dgp rev 8/6/2010 Add Text Handler
    Private Sub AddTextHandlers()

        Dim control As Control
        For Each control In Me.GBProtocol.Controls
            AddHandler control.TextChanged, AddressOf tbProx_TextChanged
        Next

    End Sub

    Private mText As String

    ' Start a drag.
    Private Sub Source_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        ' Make a DataObject.
        Dim data_object As New DataObject

        data_object.SetData(DataFormats.Text, sender.Text)

        sender.DoDragDrop(data_object, DragDropEffects.Copy)

        mText = sender.Text

    End Sub

    ' dgp rev 2/13/07 onetime routine, scan users on server
    '  scan server for initial user data
    Private Sub Reflect_Users()

        Dim item

        lstUsers.Items.Clear()
        If (RunProtocolView.FlowLabMembershipList.Count > 0) Then
            For Each item In RunProtocolView.FlowLabMembershipList
                lstUsers.Items.Add(item)
                If (item.ToString.ToLower = RunProtocolView.CurrentUser.ToLower) Then lstUsers.SelectedIndex = lstUsers.Items.Count - 1
            Next
        Else
            ' if no users found
            lstUsers.Items.Add("No Users")
        End If
        ' if no selection then select last item
        If (lstUsers.SelectedIndex = -1) Then lstUsers.SelectedIndex = lstUsers.Items.Count - 1

    End Sub

    ' dgp rev 6/9/09
    Private Sub frmProcess_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        RunProtocolView.TriggerLoadEvent()

        '        If (RunProtocolView.CurrentUser Is Nothing) Then RunProtocolView.CurrentUser = UploadModels.FlowServer.Username
        If (RunProtocolView.FormFCSRun IsNot Nothing) Then
            ScanParameters()
            RebuildParameters()
            RunProtocolView.FormFCSRun.ParameterMatches()
            lblRunCnt.Text = RunProtocolView.FormFCSRun.FCS_cnt.ToString + " FCS Files"
        End If
        If RunProtocolView.FormFCSProtocol IsNot Nothing Then RunProtocolView.SelectedProtocol = RunProtocolView.FormFCSProtocol.ProtocolName

        ProgressSave.Hide()

        Reflect_Users()

        '        ReflectProtocolFileList()

        AddTextHandlers()

    End Sub

    Private Sub OldEditor()

        '        Dim frm As New Form_Class.frmProtocol

        RunProtocolView.FormFCSProtocol = RunProtocolView.FormFCSProtocol
        '        frm.FormUser = RunProtocolView.CurrentUser
        '       frm.ShowDialog()

    End Sub

    ' dgp rev 3/6/09 Edit Protocol
    Private Sub cmdEdit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdEdit.Click

        RunProtocolView.TriggerEditProtocolEvent()

    End Sub

    Private Sub hold()

        Dim tube_name = 10
        Dim paridx = 3
        Dim colidx = RunProtocolView.FormFCSRun.Protocol.myTable.Columns.IndexOf(RunProtocolView.FormFCSRun.Protocol.ProKeys(RunProtocolView.FormFCSRun.ParMatchOrder(paridx)))
        Dim idx = RunProtocolView.FormFCSRun.Protocol.myTable.Rows.Item(tube_name - 1)(colidx)

    End Sub

    ' dgp rev 8/6/2010 
    Public Sub ReflectMatches()

        Dim item As Control
        Dim idx = 0

        lblMatches.Text = RunProtocolView.MatchLabel
        lblProtocolCnt.Text = RunProtocolView.ProtocolCount

        For Each item In GBMatches.Controls
            If RunProtocolView.FormFCSRun.ParMatchOrder(idx) = "" Then
                item.Text = ""
            Else
                If RunProtocolView.FormFCSProtocol.ProKeys Is Nothing Then
                    item.Text = ""
                Else
                    If RunProtocolView.FormFCSProtocol.ProKeys.ContainsKey(RunProtocolView.FormFCSRun.ParMatchOrder(idx)) Then
                        item.Text = RunProtocolView.FormFCSProtocol.ProKeys(RunProtocolView.FormFCSRun.ParMatchOrder(idx))
                    Else
                        item.Text = ""
                    End If
                End If
            End If
            idx = idx + 1
        Next

    End Sub

    ' dgp rev 6/9/09
    Private Sub lstProtocols_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstprotocols.SelectedIndexChanged

        'lstDates.SelectedIndex = lstprotocols.SelectedIndex
        cmdMerge.Enabled = False

        RunProtocolView.SelectedProtocol = lstprotocols.SelectedItem
        RunProtocolView.SelectedProtocolIndex = lstprotocols.SelectedIndex
        RunProtocolView.TriggerSelectProtocolEvent()

    End Sub

    Public Sub ReflectProtocol()

        If lstprotocols.SelectedIndex = 0 Then
            RunProtocolView.FormFCSProtocol = Nothing
            lblMatches.Text = "No matches"
        Else
            RunProtocolView.SelectedProtocol = lstprotocols.SelectedItem
        End If

        cmdEdit.Enabled = RunProtocolView.FormFCSProtocol IsNot Nothing
        AddTextHandlers()

    End Sub

    ' dgp rev 6/9/09 Merge Protocol into Run
    Private Sub cmdMerge_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdMerge.Click

        RunProtocolView.MergeFlag = False
        If (RunProtocolView.FormFCSRun.Merge()) Then
            '            If RunProtocolView.FormFCSRun.SaveInternal Then
            RunProtocolView.MergeFlag = True
            Me.Close()
            Exit Sub
            '        End If
        End If
        MsgBox("Merge Problem", MsgBoxStyle.Information)

    End Sub

    ' dgp rev 6/11/09 Verify all cached FCS files match original data 
    Private Function VerifyCache() As Boolean

        VerifyCache = False
        Dim objFCS As UploadModels.FCS_File
        Dim item
        If (RunProtocolView.CacheDataExists) Then
            For Each item In System.IO.Directory.GetFiles(RunProtocolView.CacheDataPath)
                VerifyCache = True
                objFCS = New UploadModels.FCS_File(item)
                If (Not RunProtocolView.FormFCSRun.ChkSum_List.ContainsKey(objFCS.ChkSumStr)) Then VerifyCache = False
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

    ' dgp rev 7/20/2010 use the selected protocol
    Private Sub cmdReportCache_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.Close()

    End Sub

    ' dgp rev 8/9/2010 Text Changed for protocol header
    Private Sub tbProx_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim idx = CInt(sender.tag)
        mHeaderName.Item(idx) = sender.text

        '        ReflectMatches()
        ReflectModMatch()

        cmdUpdate.ForeColor = Color.Maroon

    End Sub


    ' dgp rev 8/6/2010 Update with the new header data
    Private Sub cmdUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdUpdate.Click

        Dim idx
        For idx = 0 To mHeaderName.Count - 1
            RunProtocolView.FormFCSProtocol.myTable.Columns(idx).columnname = mHeaderName(idx)
        Next
        RunProtocolView.FormFCSProtocol.Save_Table()

        cmdUpdate.ForeColor = Color.Black

    End Sub

    ' dgp rev 10/1/2010 Drop Match
    Private Sub tbMatch_DragEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs)

        If e.Data.GetDataPresent(DataFormats.Text) Then
            e.Effect = DragDropEffects.Copy
        End If

    End Sub

    ' dgp rev 10/4/2010 
    Private Sub ReflectModMatch()

        Dim idx
        For idx = 0 To GBMatches.Controls.Count - 1
            GBMatches.Controls(idx).Text = ""
        Next

        Dim val
        For Each val In RunProtocolView.FormFCSRun.CrossIndex

            GBMatches.Controls(val.value).Text = Me.GBProtocol.Controls(val.key).text

        Next

    End Sub

    ' dgp rev 10/1/2010 Drop Match
    Private Sub tbMatch_DragDrop(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs)

        mCurPar = sender.tag - 1
        RunProtocolView.FormFCSRun.ReMap(mCurCol, mCurPar)

        ReflectModMatch()

    End Sub

    ' dgp rev 10/1/2010 Drop Match
    Private Sub tbMatch_DragDropx(ByVal sender As Object, ByVal e As System.Windows.Forms.DragEventArgs)

        Dim key = UploadModels.FCSAntibodies.FindMatch(mText)
        Dim idx = RunProtocolView.FormFCSRun.ParMatchOrder.IndexOf(key)

        If RunProtocolView.FormFCSRun.ParMatchLookup.Contains(key) Then
            RunProtocolView.FormFCSRun.ParMatchLookup.Item(key) = sender.tag - 1
        Else
            RunProtocolView.FormFCSRun.ParMatchLookup.Add(key, sender.tag - 1)
        End If

        ReflectModMatch()

    End Sub

    Private mCurCol As Integer
    Private mCurPar As Integer

    ' dgp rev 10/1/2010 
    Private Sub tbPro_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        mText = sender.text
        mCurCol = sender.tag

    End Sub

    ' dgp rev 10/14/2010 Select User
    Private Sub lstUsers_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstUsers.SelectedIndexChanged

        If lstUsers.SelectedIndex = 0 Then Exit Sub

        RunProtocolView.CurrentUser = lstUsers.SelectedItem

        RunProtocolView.TriggerSelectUserEvent()

    End Sub

    ' dgp rev 4/27/2011 if date changed simply change protocol item also.
    Private Sub lstDates_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstDates.SelectedIndexChanged

        lstprotocols.SelectedIndex = lstDates.SelectedIndex

    End Sub
End Class