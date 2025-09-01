Public Class frmCodeAnalysis

    Private mCodeAnalysisView As CodeAnalysisView
    Public Property CodeAnalysisView() As CodeAnalysisView
        Get
            Return mCodeAnalysisView
        End Get
        Set(ByVal value As CodeAnalysisView)
            mCodeAnalysisView = value
        End Set
    End Property

    Public Sub New(view As CodeAnalysisView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        CodeAnalysisView = view

    End Sub

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub
    Private Sub cmdScanSol_Click(sender As Object, e As EventArgs) Handles cmdScanSol.Click

        CodeAnalysisView.TriggerSolutionScanEvent()

    End Sub

    Private Sub frmCodeAnalysis_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmdSingleSolution.Enabled = False
        cmdSearchSource.Enabled = False
        CodeAnalysisView.TriggerLoadEvent()

    End Sub

    Public Sub ReflectStatus()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectStatus))
        Else
            txtStatus.Text = CodeAnalysisView.Status
        End If

    End Sub

    Public Sub ReflectSolutionRoot()

        txtSolutionRoot.Text = CodeAnalysisView.SolutionRoot

    End Sub
    Private Sub lstSolutions_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstSolutions.SelectedIndexChanged

        CodeAnalysisView.CurrentSolutionIndex = lstSolutions.SelectedIndex
        txtProjectRoot.Text = lstSolutions.SelectedItem
        cmdSingleSolution.Enabled = True
        CodeAnalysisView.TriggerSelectSolutionEvent

    End Sub

    Private Sub cmdSingleSolution_Click(sender As Object, e As EventArgs) Handles cmdSingleSolution.Click

        CodeAnalysisView.TriggerScanProjectsEvent

    End Sub

    Public Sub ReflectSolutionList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectSolutionList))
        Else
            lstSolutions.Items.Clear()
            For Each item In CodeAnalysisView.SolutionsList
                lstSolutions.Items.Add(item)
            Next
        End If

    End Sub

    Public Sub ReflectProjectList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectProjectList))
        Else
            lstProjects.Items.Clear()
            For Each item In CodeAnalysisView.ProjectList
                lstProjects.Items.Add(item)
            Next
        End If

    End Sub

    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub lstProjects_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstProjects.SelectedIndexChanged

        CodeAnalysisView.CurrentProjectIndex = lstProjects.SelectedIndex
        txtProjectRoot.Text = lstProjects.SelectedItem
        '        cmdSingleSolution.Enabled = True
        CodeAnalysisView.TriggerSelectProjectEvent()

    End Sub

    Public Sub ReflectCurrentProject()

        txtCurrentProject.Text = CodeAnalysisView.CurrentProjectSpec

    End Sub


    Public Sub ReflectCurrentSolution()

        txtCurrentSolution.Text = CodeAnalysisView.CurrentSolutionSpec

    End Sub

    Private Sub cmdAbort_Click(sender As Object, e As EventArgs) Handles cmdAbort.Click

        CodeAnalysisView.TriggerAbortScanEvent

    End Sub

    Public Sub ReflectSourceSpecList()

        If InvokeRequired Then
            BeginInvoke(New MethodInvoker(AddressOf ReflectSourceSpecList))
        Else
            lstSourceCode.Items.Clear()
            For Each item In CodeAnalysisView.SourceSpecList
                lstSourceCode.Items.Add(item)
            Next
            cmdSearchSource.Enabled = True
        End If

    End Sub
    Private Sub cmdSearchSource_Click(sender As Object, e As EventArgs) Handles cmdSearchSource.Click

        CodeAnalysisView.TriggerSearchSourceEvent()

    End Sub

    Private Sub cmdBrowseSol_Click(sender As Object, e As EventArgs) Handles cmdBrowseSol.Click

        fbdSolutionRoot.SelectedPath = CodeAnalysisView.SolutionRoot

        If fbdSolutionRoot.ShowDialog = DialogResult.OK Then
            CodeAnalysisView.SolutionRoot = fbdSolutionRoot.SelectedPath
            txtSolutionRoot.Text = CodeAnalysisView.SolutionRoot
        End If

    End Sub

    Private Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click

        CodeAnalysisView.TriggerSaveSolutionsEvent

    End Sub

End Class
