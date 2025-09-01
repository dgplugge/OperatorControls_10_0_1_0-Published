Public Class frmDivaDVD

    Private mDivaDVDView As DivaDVDView
    Public Property DivaDVDView As DivaDVDView
        Get
            Return mDivaDVDView
        End Get
        Set(value As DivaDVDView)
            mDivaDVDView = value
        End Set
    End Property

    Public Sub New(view As DivaDVDView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mDivaDVDView = view

    End Sub

    Private Sub frmDivaDVD_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        ScanDVD()
        DivaDVDView.TriggerLoadEvent()

    End Sub

    Private Sub cmdClose_Click(sender As System.Object, e As System.EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub ScanDVD()

        Dim drv
        Dim subfld
        Dim newnode As TreeNode
        MyWork.ClearResults()

        Dim newArray As New ArrayList
        Dim filename

        Dim cur = tvDivaDVD.Nodes.Add("DVD")
        For Each drv In MyWork.DiskArray
            If MyWork.ScanList(drv) Then
                drv = System.IO.Path.Combine(drv, "DVD")
                If System.IO.Directory.Exists(drv) Then
                    For Each subfld In System.IO.Directory.GetDirectories(drv)
                        filename = System.IO.Path.GetFileName(subfld)
                        If Not newArray.Contains(filename) Then newArray.Add(filename)
                    Next
                End If
            End If
        Next

        newArray.Sort()
        Dim item
        For Each item In newArray
            newnode = New TreeNode
            newnode.Text = item
            newnode.ForeColor = DivaDVDView.Colors.Item(0)
            cur.Nodes.Add(newnode)
        Next

    End Sub

    ' dgp rev 11/19/2010
    Private Sub tvSubFolders_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles tvDivaDVD.AfterSelect

        Dim drv
        Dim subfld
        DivaDVDView.CurPath = e.Node.FullPath
        Dim Spec
        MyWork.ClearResults()
        Dim cur = e.Node
        sender.text()
        Dim newnode As TreeNode
        Dim filename

        e.Node.Nodes.Clear()

        Dim mom As TreeNode
        Dim branch = 1
        mom = e.Node.Parent
        Do While Not mom.Parent Is Nothing
            branch += 1
            mom = mom.Parent
        Loop

        Dim newArray As New ArrayList

        For Each drv In MyWork.DiskArray
            If MyWork.ScanList(drv) Then
                Spec = System.IO.Path.Combine(drv, DivaDVDView.CurPath)
                If System.IO.Directory.Exists(Spec) Then
                    For Each subfld In System.IO.Directory.GetDirectories(Spec)
                        filename = System.IO.Path.GetFileName(subfld)
                        If Not newArray.Contains(filename) Then newArray.Add(filename)
                    Next
                End If
            End If
        Next

        newArray.Sort()
        Dim item
        For Each item In newArray
            newnode = New TreeNode
            newnode.Text = item
            newnode.ForeColor = DivaDVDView.Colors.Item(branch)
            cur.Nodes.Add(newnode)
        Next

    End Sub


End Class
