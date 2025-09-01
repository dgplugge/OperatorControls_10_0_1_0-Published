Imports DivaLibrary
Imports FCS_Classes
Imports System.IO

Public Class frmDVD

    ' dgp rev 11/9/2011
    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    ' dgp rev 11/9/2011
    Private Sub ReflectDVD()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectDVD))
        Else
            lstDVD.Items.Clear()
            If System.IO.Directory.Exists(DivaLibrary.DivaDVD.DVDRoot) Then
                If System.IO.Directory.GetDirectories(DivaLibrary.DivaDVD.DVDRoot).Count = 0 Then
                    lstDVD.Items.Add("No DVD Experiments")
                    lblDVDPath.Text = "Currently, No DVD Experiments"
                Else
                    For Each item In System.IO.Directory.GetDirectories(DivaLibrary.DivaDVD.DVDRoot)
                        lstDVD.Items.Add(System.IO.Path.GetFileNameWithoutExtension(item))
                    Next
                End If
            Else
                lstDVD.Items.Add("No DVD Experiments")
                lblDVDPath.Text = "Currently, No DVD Experiments"
            End If
            lstDVD.SelectedIndex = 0
            lstDVD.Refresh()
            lblDVDsReady.Text = String.Format("DVDs Ready to be burned: {0}", System.IO.Directory.GetDirectories(DivaLibrary.DivaDVD.DVDRoot).Count - 1)
        End If

    End Sub

    ' dgp rev 11/9/2011
    Private Sub ReflectButtons()

        cmdExploreDVD.Enabled = System.IO.Directory.Exists(DivaLibrary.DivaDVD.DVDRoot)

    End Sub

    Private mDefaultColor As Color

    ' dgp rev 11/2/2011 DVD Freespace
    ' dgp rev 11/21/2011 create warning if space exceeds maximum
    Private Sub ReflectDVDFreeSpace()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ReflectDVDFreeSpace))
        Else
            pbDVDSpace.Maximum = DivaLibrary.DivaExperTracker.DVDMax * 1024.0
            If DivaLibrary.DivaDVD.DVDRoot IsNot Nothing Then
                If System.IO.Directory.Exists(DivaLibrary.DivaDVD.DVDRoot) Then
                    Dim val = DivaScan.DVDSpaceUsed(mDVDDisc) / (1024.0 ^ 2)
                    If CInt(val) < pbDVDSpace.Maximum Then
                        pbDVDSpace.Value = val
                        lblDVDSpace.Text = String.Format("DVD Space Used: {0:0} MB out of {1:0} MB", val, pbDVDSpace.Maximum)
                        pbDVDSpace.ForeColor = mDefaultColor
                    Else
                        pbDVDSpace.Value = pbDVDSpace.Maximum
                        pbDVDSpace.ForeColor = Color.Red
                        lblDVDSpace.Text = String.Format("DVD Space Used: {0:0} MB exceeds maximum of {1:0} MB", val, pbDVDSpace.Maximum)
                    End If
                End If
            End If
            pbDVDSpace.Refresh()
        End If

    End Sub

    ' dgp rev 11/9/2011
    Private Sub ResetCounters()

        If Me.InvokeRequired Then
            Me.Invoke(New MethodInvoker(AddressOf ResetCounters))
        Else
            pbDVD.Value = DivaScan.CopyCount
            pbDVD.Maximum = DivaScan.ExperTally
            pbDVD.Refresh()
        End If

    End Sub

    Private Function FindNodeForTag(ByVal name As String, ByRef nodes As TreeNodeCollection) As TreeNode
        For Each node As TreeNode In nodes
            If (name = node.Tag) Then
                Return node
            ElseIf (name.StartsWith(node.Tag + "/")) Then
                Return FindNodeForTag(name, node.Nodes)
            End If
        Next
        Return Nothing
    End Function

    Private Function AddTreeNode(ByVal name As String) As TreeNode
        If (name.EndsWith("/")) Then
            name = name.Substring(0, name.Length - 1)
        End If
        Dim node As TreeNode = FindNodeForTag(name, Me.TreeView1.Nodes)
        If Not (node Is Nothing) Then
            Return node
        End If
        Dim pnodeCollection As TreeNodeCollection
        Dim parent As String = Path.GetDirectoryName(name)
        If (parent = "") Then
            pnodeCollection = Me.TreeView1.Nodes
        Else
            pnodeCollection = AddTreeNode(parent.Replace("\", "/")).Nodes
        End If
        node = New TreeNode
        node.Text = Path.GetFileName(name)
        node.Tag = name ' full path
        pnodeCollection.Add(node)
        Return node
    End Function



    Private Sub ReflectTree()

        Dim item As DictionaryEntry
        Me.TreeView1.Nodes.Clear()
        If mobjUnique.DVDPath2Size IsNot Nothing Then
            For Each item In mobjUnique.DVDPath2Size
                AddTreeNode(item.Key)
            Next
        End If

    End Sub

    Private mobjUnique As DivaScan.UniqueClass

    Private mDVDDisc As String = DivaLibrary.DivaExperTracker.DVDDisc
    ' dgp rev 11/9/2011
    Private Sub frmDVD_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        SpinProg.Visible = False
        mDefaultColor = Me.pbDVDSpace.ForeColor
        ReflectDVD()
        If FlowServer.ExperShareRootReady Then
            ReflectDVDFreeSpace()
        Else
            MsgBox("Server not Ready", MsgBoxStyle.Information)
        End If

        mobjUnique = New DivaScan.UniqueClass(DivaLibrary.DivaDVD.DVDRoot)

        ReflectTree()

    End Sub

    ' dgp rev 10/31/2011 Explore DVD
    Private Sub cmdExploreDVD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdExploreDVD.Click

        If System.IO.Directory.Exists(DivaLibrary.DivaDVD.DVDRoot) Then
            Dim results = Shell("explorer " & DivaLibrary.DivaDVD.DVDRoot, vbNormalFocus)
        End If

    End Sub

    ' dgp rev 11/9/2011
    Private Sub cmdReorder_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdReorder.Click

        DivaDVD.ReorderDVD(DivaDVD.DVDRoot)
        ReflectDVD()
        If DivaDVD.Duplicates.Count = 0 Then
            lblDVDPath.Text = "DVD space reordered"
        Else
            lblDVDPath.Text = String.Format("Duplicate: {0}", DivaDVD.Duplicates(0))
        End If

    End Sub

    ' dgp rev 11/21/2011
    Private Sub lstDVD_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstDVD.SelectedIndexChanged

        mDVDDisc = lstDVD.SelectedItem
        ReflectDVDFreeSpace()

    End Sub
End Class