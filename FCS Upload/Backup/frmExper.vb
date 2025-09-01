Imports System.Xml

Public Class frmExper

    Dim server_list As New Dictionary(Of String, String)
    Dim cur_item As KeyValuePair(Of String, String)

    Dim xml_cksm_file As String

    Private Sub Init()

        server_list.Add("NT-EIB-10-6B16", "156.40.225.223")
        server_list.Add("10-PLUGGELT-2", "192.168.1.100")


    End Sub

    Private Sub Reflect_Server()

        lblInfo.Text = cur_item.Key

    End Sub

    Private Sub Get_Server()

        Dim item As KeyValuePair(Of String, String)

        For Each item In server_list
            If (My.Computer.Network.Ping(item.Value)) Then
                cur_item = item
                Exit For
            End If
        Next

    End Sub

    ' dgp rev 6/20/07 
    Private Sub Read_Checksum()

        If (fso.FileExists(xml_cksm_file)) Then
            objCurRun.xml_cksm_doc = New Xml.XmlDocument
            objCurRun.xml_cksm_doc.Load(xml_cksm_file)
        End If

    End Sub

    ' dgp rev 6/20/07 
    Private Sub Reflect_XML()

        FillTree(objCurRun.Exp_Doc.ChildNodes(1), tvExperiment.Nodes)
        If (Not objCurRun.xml_cksm_doc Is Nothing) Then
            FillTree(objCurRun.xml_cksm_doc.ChildNodes(1), tvChecksum.Nodes)
        End If

    End Sub

    ' dgp rev 6/20/07 
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Init()

        Get_Server()
        Reflect_Server()

        '        objCurRun.Read_XML_DB()
        Reflect_XML()

        If (objCurRun.Valid_Exper) Then
            lblInfo.Text = lblInfo.Text + vbCrLf + "Valid Experiment"
            '            objCurRun.Extract_DBFiles()
        Else
            lblInfo.Text = lblInfo.Text + vbCrLf + "Invalid Experiment"
        End If

    End Sub

    ' dgp rev 6/20/07 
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


    ' dgp rev 6/20/07 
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



    ' dgp rev 6/20/07 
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
