Public Class frmChecksumDiva

    Private mChecksumDivaView As ChecksumDivaView
    Public Property ChecksumDivaView() As ChecksumDivaView
        Get
            Return mChecksumDivaView
        End Get
        Set(ByVal value As ChecksumDivaView)
            mChecksumDivaView = value
        End Set
    End Property

    Public Sub New(view As ChecksumDivaView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ChecksumDivaView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub frmChecksumDiva_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        '        Me.Text = ChecksumDivaView.Version
        ChecksumDivaView.TriggerLoadEvent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Public Sub ReflectCompDivaTablesList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectCompDivaTablesList))
        Else
            lstCompTables.Items.Clear()
            lstCompTables.Items.Add("Select Comparison")
            For Each item In ChecksumDivaView.CompDivaTablesList
                lstCompTables.Items.Add(item)
            Next
            lstCompTables.SelectedIndex = 0
        End If

    End Sub


    Public Sub ReflectDivaTablesList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectDivaTablesList))
        Else
            lstTables.Items.Clear()
            For Each item In ChecksumDivaView.DivaTablesList
                lstTables.Items.Add(item)
            Next
            lstTables.SelectedIndex = 0
        End If

    End Sub
    Private Sub lstTables_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstTables.SelectedIndexChanged

        ChecksumDivaView.CurrentTable = lstTables.SelectedItem
        ChecksumDivaView.CurrentTableIndex = lstTables.SelectedIndex
        ChecksumDivaView.TriggerSelectTableEvent()

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = ChecksumDivaView.Status
        End If

    End Sub

    Public Sub ReflectChecksumList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectChecksumList))
        Else
            lstChecksums.Items.Clear()
            For Each item In ChecksumDivaView.ChecksumList
                lstChecksums.Items.Add(item)
            Next
        End If

    End Sub

    Public Sub ReflectCompChecksumList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectCompChecksumList))
        Else
            lstCompChecksum.Items.Clear()
            For Each item In ChecksumDivaView.CompChecksumList
                lstCompChecksum.Items.Add(item)
            Next
        End If

    End Sub


    Private Sub lstCompTables_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstCompTables.SelectedIndexChanged

        If lstCompTables.SelectedIndex = 0 Then
            lstCompChecksum.Items.Clear()
        Else
            ChecksumDivaView.CurrentCompTable = lstCompTables.SelectedItem
            ChecksumDivaView.CurrentCompTableIndex = lstCompTables.SelectedIndex
            ChecksumDivaView.TriggerSelectCompTableEvent()
        End If

    End Sub

    Private Sub lstChecksums_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstChecksums.SelectedIndexChanged

        ChecksumDivaView.CurrentChecksum = lstChecksums.SelectedItem
        ChecksumDivaView.TriggerSelectChecksumEvent()

    End Sub

    Public Sub ReflectPathMatches()

        lstMatches.Items.Clear()
        For Each item In ChecksumDivaView.PathMatches
            lstMatches.Items.Add(item)
        Next

    End Sub
End Class
