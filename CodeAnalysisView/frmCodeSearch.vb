Public Class frmCodeSearch

    Private mCodeSearchView As CodeSearchView
    Public Property CodeSearchView() As CodeSearchView
        Get
            Return mCodeSearchView
        End Get
        Set(ByVal value As CodeSearchView)
            mCodeSearchView = value
        End Set
    End Property

    Public Sub New(view As CodeSearchView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        CodeSearchView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub frmCodeSearch_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        togRegExFlag.Checked = CodeSearchView.RegExFlag
        CodeSearchView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectBuffer()

        numBuffer.Value = CodeSearchView.Buffer

    End Sub

    Public Sub ReflectSourceSpecList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectSourceSpecList))
        Else
            lstSourceCode.Items.Clear()
            For Each item In CodeSearchView.SourceSpecList
                lstSourceCode.Items.Add(item)
            Next
        End If

    End Sub

    Private Sub txtSearchExpress_TextChanged(sender As Object, e As EventArgs) Handles txtSearchExpress.TextChanged

        CodeSearchView.SearchExpression = txtSearchExpress.Text

    End Sub

    Private Sub cmdSearch_Click(sender As Object, e As EventArgs) Handles cmdSearch.Click

        CodeSearchView.TriggerSearchFileEvent()

    End Sub

    Public Sub ReflectFileEvent()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectFileEvent))
        Else
            txtCompare1.Text = CodeSearchView.ResultFolder
            txtCompare1.Refresh()
        End If

    End Sub

    Public Sub ReflectSearchResults()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectSearchResults))
        Else
            lstSearchResults.Items.Clear()
            Try
                For Each item In CodeSearchView.ResultsSearchList
                    lstSearchResults.Items.Add(item)
                Next
            Catch ex As Exception

            End Try
        End If

    End Sub

    Public Sub ReflectDone()

        '        cmdFolderScan.BackColor = Color.Aquamarine

    End Sub

    Private Sub cmdClear_Click(sender As Object, e As EventArgs) Handles cmdClear.Click

        CodeSearchView.TriggerClearResultsEvent()

    End Sub

    Private Sub togRegExFlag_CheckedChanged(sender As Object, e As EventArgs) Handles togRegExFlag.CheckedChanged

        CodeSearchView.RegExFlag = togRegExFlag.Checked

    End Sub

    Private Sub lstSearchResults_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstSearchResults.SelectedIndexChanged

        CodeSearchView.CurrentFile = lstSearchResults.SelectedItem
        CodeSearchView.Buffer = numBuffer.Value
        CodeSearchView.TriggerFileSelectEvent

    End Sub

    Public Sub ReflectSurroundingText()

        txtSnippet.Text = CodeSearchView.SurroundingText

    End Sub
End Class