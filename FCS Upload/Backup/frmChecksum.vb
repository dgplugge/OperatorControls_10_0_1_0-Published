' Name:     frmChecksum
' Author:   Donald G Plugge
' Date:     4/5/07
' Purpose:  Form for Viewing Checksum Data
Imports FCS_Classes
Imports System.IO
Imports System.Xml

Public Class frmChecksum

    Dim fso As New Scripting.FileSystemObject
    Dim objRun As FCS_Classes.FCSRun
    Dim select_file As FCS_File
    Dim XML_File As String
    Dim XML_Doc As Xml.XmlDocument

    ' dgp rev 4/6/07 Data Selection via Browse
    Private Sub cmdSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSelect.Click

    End Sub
    ' dgp rev 4/6/07 Data Selection via Drag and Drop
    Private Sub Select_DragEnter(ByVal sender As Object, _
                               ByVal e As System.Windows.Forms.DragEventArgs) _
                               Handles cmdSelect.DragEnter
        If (e.Data.GetDataPresent(DataFormats.FileDrop)) Then
            e.Effect = DragDropEffects.All
        Else
            e.Effect = DragDropEffects.None
        End If

    End Sub
    ' dgp rev 4/5/07 Reflect the Run Files
    Private Sub Reflect_Files()

        If (objRun.FCS_List.Length > 0) Then
            lstFiles.DataSource = objRun.FCS_List
            lstFiles.Refresh()
        Else
            lstFiles.DataSource = Nothing
            lstFiles.Items.Clear()
            lstFiles.Refresh()
        End If

    End Sub
    ' dgp rev 4/5/07 Drop data
    Private Sub Select_DragDrop(ByVal sender As Object, _
                                      ByVal e As System.Windows.Forms.DragEventArgs) _
                                      Handles cmdSelect.DragDrop
        '        Dim s() As String = e.Data.GetData("FileDrop", False)
        Dim fold_name() As String = e.Data.GetData(DataFormats.FileDrop, True)
        Dim fold

        If (fold_name.Length = 1) Then
            If (fso.FolderExists(fold_name(0))) Then
                fold = fso.GetFolder(fold_name(0))
                objRun = New FCSRun(fold.path)
            End If
        End If

        Read_XML()
        Reflect_XML()
        Reflect_Files()
        Reflect_Save()

    End Sub
    ' dgp rev 4/5/07 Reflect the Save Checksum Button
    Private Sub Reflect_Save()

        cmdSaveChkSum.Enabled = (Not objRun Is Nothing)

    End Sub
    ' dgp rev 4/5/07 Load the form
    Private Sub frmChecksum_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Reflect_Save()

    End Sub

    ' dgp rev 4/5/07 File Selection Change - Recalc Checksum
    Private Sub lstFiles_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstFiles.SelectedIndexChanged

        select_file = objRun.FCS_Files(lstFiles.SelectedIndex)

        Dim chksum As Byte() = select_file.Calc_ChkSum()
        Dim HEXStr As String = ""

        Dim bite As Byte
        Dim idx As Integer = 0

        Dim max As Integer = chksum.Length
        For Each bite In chksum
            HEXStr = HEXStr + (String.Format("{0:X2}", bite))
        Next
        lblChecksum.Text = HEXStr.ToString
        HEXStr = ""
        For idx = max - 1 To 0 Step -1
            HEXStr = (String.Format("{0:X2}", chksum(idx))) + HEXStr
            If ((idx Mod 2) = 0 And idx > 0) Then HEXStr = "-" + HEXStr
        Next
        lblChkFmt.Text = HEXStr.ToString

    End Sub

    'dgp rev 4/5/07 Read Checksum XML file
    Private Sub Read_XML()

        Dim ds As New DataSet
        Dim dt As DataTable

        If (objRun Is Nothing) Then Exit Sub

        XML_File = Path.Combine(objRun.Data_Path, "checksum.xml")

        If (fso.FileExists(XML_File)) Then
            '            XML_Doc = New Xml.XmlDocument
            '            XML_Doc.Load(XML_File)
            ds.ReadXml(XML_File, XmlReadMode.ReadSchema)
            dt = ds.Tables.Item(0)
        End If

    End Sub

    ' dgp rev 4/5/07 Save the Checksum in XML format
    Private Sub Save_Checksum()

        Dim XML_file As String

        XML_file = Path.Combine(Select_File.Path, "checksum.xml")

        Dim XML_DataSet As New DataSet("Checksum Validator")
        Dim XML_Table As New DataTable("Checksum List")

        Dim idx As Int16
        Dim nc As DataColumn
        Dim item As FileInfo

        For Each item In objRun.FCS_List
            If (LCase(item.Extension).Contains(".fcs")) Then
                nc = New DataColumn
                nc.ColumnName = item.Name.ToString()
                '            nc.Caption = item.FullName.ToString()
                XML_Table.Columns.Add(nc)
            End If
        Next

        Dim myRow As DataRow

        ' fill in the rows
        myRow = XML_Table.NewRow()
        For idx = 1 To objRun.ChkSum_List.Count
            ' Then add the new row to the collection.
            myRow(idx - 1) = objRun.ChkSum_List(idx).ToString
        Next
        XML_Table.Rows.Add(myRow)


        XML_DataSet.Tables.Add(XML_Table)
        XML_DataSet.WriteXml(XML_file, XmlWriteMode.WriteSchema)

    End Sub
    ' dgp rev 4/5/07 Event Handler for Save Checksum Button
    Private Sub cmdSaveChkSum_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSaveChkSum.Click

        Save_Checksum()

    End Sub
    ' dgp rev 4/5/07 Reflect the XML node onto the ViewTree
    Private Sub Reflect_XML()

        If (XML_Doc Is Nothing) Then Exit Sub

        If (XML_Doc.ChildNodes.Count < 2) Then Exit Sub

        FillTree(XML_Doc.ChildNodes(1), tvChkSum.Nodes)

    End Sub
    'dgp rev 4/5/07 Fill the TreeView from an XML file
    Private Sub FillTree(ByVal node As XmlNode, ByVal parentnode As TreeNodeCollection)
        ' End recursion if the node is a text type.
        If node Is Nothing Or node.NodeType = XmlNodeType.Text Or node.NodeType = XmlNodeType.CDATA Then
            Return
        End If
        Dim tmptreenodecollection As TreeNodeCollection = AddNodeToTree(node, parentnode)
        ' Add all the children of the current node to the treeview.
        Dim tmpchildnode As XmlNode
        For Each tmpchildnode In node.ChildNodes
            FillTree(tmpchildnode, tmptreenodecollection)
        Next tmpchildnode
    End Sub 'FillTree.


    'dgp rev 4/5/07 Add a Node to the Tree
    Private Function AddNodeToTree(ByVal node As XmlNode, ByVal parentnode As TreeNodeCollection) As TreeNodeCollection
        Dim newchildnode As TreeNode = CreateTreeNodeFromXmlNode(node)
        ' if nothing to add, return the parent item.
        If newchildnode Is Nothing Then
            Return parentnode
        End If ' add the newly created tree node to its parent.
        If Not (parentnode Is Nothing) Then
            parentnode.Add(newchildnode)
        End If
        Return newchildnode.Nodes
    End Function 'AddNodeToTree.



    'dgp rev 4/5/07 Create a Node on the Tree
    Private Function CreateTreeNodeFromXmlNode(ByVal node As XmlNode) As TreeNode
        Dim tmptreenode As New TreeNode
        If node.HasChildNodes Then
            If Not (node.FirstChild.Value Is Nothing) Then
                tmptreenode = New TreeNode(node.Name)
                Dim tmptreenode2 As New TreeNode(node.FirstChild.Value)
                tmptreenode.Nodes.Add(tmptreenode2)
            Else
                If node.NodeType <> XmlNodeType.CDATA Then
                    tmptreenode = New TreeNode(node.Name)
                End If
            End If
        Else
            tmptreenode = New TreeNode(node.Name)
        End If
        Return tmptreenode
    End Function 'CreateTreeNodeFromXmlNode.


End Class
