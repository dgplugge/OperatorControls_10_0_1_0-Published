Imports System.IO
Imports System.Text.RegularExpressions
Imports CodeAnalysisDatabase

Public Class CodeAnalysisPresenter

    Private mCodeAnalysisView = Nothing
    Public ReadOnly Property CodeAnalysisView() As CodeAnalysisView.CodeAnalysisView
        Get
            If mCodeAnalysisView Is Nothing Then mCodeAnalysisView = New CodeAnalysisView.CodeAnalysisView
            Return mCodeAnalysisView
        End Get
    End Property

    Private mSolutionRoot As String
    Public Property SolutionRoot() As String
        Get
            Return mSolutionRoot
        End Get
        Set(ByVal value As String)
            mSolutionRoot = value
        End Set
    End Property

    Private mSourceScan As CodeAnalysisModel.SourceScan
    Public Property SourceScan() As CodeAnalysisModel.SourceScan
        Get
            Return mSourceScan
        End Get
        Set(ByVal value As CodeAnalysisModel.SourceScan)
            mSourceScan = value
        End Set
    End Property

    Private mTestSolution As String = "D:\All Projects\Weekly\20230410\OperatorControls_7_1_0_1 - Progress\OperatorControlsMain\OperatorControlsMain.sln"
    Public Property TestSolution() As String
        Get
            Return mTestSolution
        End Get
        Set(ByVal value As String)
            mTestSolution = value
        End Set
    End Property

    Private mTestProject As String = "D:\All Projects\Weekly\20230410\OperatorControls_7_1_0_1 - Progress\AdminPresenter\AdminPresenter.vbproj"
    Public Property TestProject() As String
        Get
            Return mTestProject
        End Get
        Set(ByVal value As String)
            mTestProject = value
        End Set
    End Property

    Public Sub OpenPresenter()

        'ProjectScan = New CodeAnalysisModel.ProjectScan(TestSolution)

        'SourceScan = New CodeAnalysisModel.SourceScan(TestProject)

        SolutionRoot = "D:\All Projects\Weekly"
        CodeAnalysisView.SolutionRoot = SolutionRoot

        AddHandler CodeAnalysisView.LoadEvent, AddressOf CodeAnalysisViewLoadEventHandler
        AddHandler CodeAnalysisView.SolutionScanEvent, AddressOf CodeAnalysisViewSolutionScanEventHandler
        AddHandler CodeAnalysisView.ScanProjectsEvent, AddressOf CodeAnalysisViewScanProjectsEventHandler
        AddHandler CodeAnalysisView.SelectSolutionEvent, AddressOf CodeAnalysisViewSelectSolutionEventHandler
        AddHandler CodeAnalysisView.SelectProjectEvent, AddressOf CodeAnalysisViewSelectProjectEventHandler
        AddHandler CodeAnalysisView.AbortScanEvent, AddressOf CodeAnalysisViewAbortScanEventHandler
        AddHandler CodeAnalysisView.SearchSourceEvent, AddressOf CodeAnalysisViewSearchSourceEventHandler
        AddHandler CodeAnalysisView.SaveSolutionsEvent, AddressOf CodeAnalysisViewSaveSolutionsEventHandler

        CodeAnalysisView.OpenForm()

    End Sub

    Private Sub CodeAnalysisViewSaveSolutionsEventHandler()

        SolutionDetails.NewlyScannedInfo(SolutionScan.SolutionInfoList)
        SolutionDetails.SolutionRecordBaseInfo()

        CodeAnalysisView.Status = String.Format("{0} New Solutions Records", SolutionDetails.MissingRecordsList.Count)
        CodeAnalysisView.Form.ReflectStatus()

    End Sub

    Private mCodeSearchPresenter = Nothing
    Public ReadOnly Property CodeSearchPresenter() As CodeSearchPresenter
        Get
            If mCodeSearchPresenter Is Nothing Then mCodeSearchPresenter = New CodeSearchPresenter
            Return mCodeSearchPresenter
        End Get
    End Property

    Private Sub CodeAnalysisViewSearchSourceEventHandler()

        CodeSearchPresenter.SourceSpecList = CodeAnalysisView.SourceSpecList
        CodeSearchPresenter.OpenPresenter()

    End Sub

    Private Sub CodeAnalysisViewAbortScanEventHandler()

        CodeAnalysisView.Status = "Aborting Scan..."
        CodeAnalysisView.Form.ReflectStatus()

        SolutionScan.AbortScan = True

    End Sub

    Private mCurrentProjectInfo As CodeAnalysisDatabase.ProjectInfo
    Public Property CurrentProjectInfo() As CodeAnalysisDatabase.ProjectInfo
        Get
            Return mCurrentProjectInfo
        End Get
        Set(ByVal value As CodeAnalysisDatabase.ProjectInfo)
            mCurrentProjectInfo = value
        End Set
    End Property

    Private Sub CodeAnalysisViewSelectProjectEventHandler()

        CurrentProjectInfo = SolutionDetails.SolutionsInfoList(CodeAnalysisView.CurrentSolutionIndex).ProjectsInfoList(CodeAnalysisView.CurrentProjectIndex)

        CodeAnalysisView.CurrentProjectSpec = CurrentProjectInfo.ProjectSpec
        CodeAnalysisView.Form.ReflectCurrentProject()

    End Sub

    Private Sub CodeAnalysisViewSelectSolutionEventHandler()

        CurrentSolutionInfo = SolutionDetails.SolutionsInfoList(CodeAnalysisView.CurrentSolutionIndex)

        CodeAnalysisView.CurrentSolutionSpec = CurrentSolutionInfo.SolutionSpec
        CodeAnalysisView.Form.ReflectCurrentSolution()

        If CurrentSolutionInfo.ProjectsInfoList Is Nothing Then
            ProjectScan = New CodeAnalysisModel.ProjectScan(CurrentSolutionInfo.SolutionSpec)

            AddHandler ProjectScan.ScanProjectEvent, AddressOf ProjectsInfoListScanProjectEventHandler
            AddHandler ProjectScan.ScanProjectDoneEvent, AddressOf ProjectsInfoListScanProjectDoneEventHandler

            ProjectScan.LaunchProjectScan()
        Else
            ReflectCurrentProject()
        End If

    End Sub

    Private mCurrentSolutionInfo As CodeAnalysisDatabase.SolutionInfo
    Public Property CurrentSolutionInfo() As CodeAnalysisDatabase.SolutionInfo
        Get
            Return mCurrentSolutionInfo
        End Get
        Set(ByVal value As CodeAnalysisDatabase.SolutionInfo)
            mCurrentSolutionInfo = value
        End Set
    End Property

    ' xyzzy search projects
    Private Sub CodeAnalysisViewScanProjectsEventHandler()

        CurrentSolutionInfo = SolutionDetails.SolutionsInfoList(CodeAnalysisView.CurrentSolutionIndex)

        If CurrentSolutionInfo.ProjectsInfoList Is Nothing Then
            ProjectScan = New CodeAnalysisModel.ProjectScan(CurrentSolutionInfo.SolutionSpec)

            AddHandler ProjectScan.ScanProjectEvent, AddressOf ProjectsInfoListScanProjectEventHandler
            AddHandler ProjectScan.ScanProjectDoneEvent, AddressOf ProjectsInfoListScanProjectDoneEventHandler

            ProjectScan.LaunchProjectScan()
        Else
            ReflectCurrentProject()
        End If


    End Sub

    'Private Sub SurroundingSub(SlnPath As String)
    '    Dim Content = File.ReadAllText(SlnPath)
    '    Dim projReg As Regex = New Regex("Project\(""\{[\w-]*\}""\) = ""([\w _]*.*)"", ""(.*\.(cs|vcx|vb)proj)""", RegexOptions.Compiled)
    '    Dim matches = projReg.Matches(Content).Cast(Of Match)()
    '    Dim Projects = matches.[Select](Function(x) x.Groups(2).Value).ToList()

    '    For i As Integer = 0 To Projects.Count - 1
    '        If Not Path.IsPathRooted(Projects(i)) Then Projects(i) = Path.Combine(Path.GetDirectoryName(SlnPath), Projects(i))
    '        Projects(i) = Path.GetFullPath(Projects(i))
    '    Next
    'End Sub

    Private Sub ReflectCurrentProject()

        CodeAnalysisView.Status = String.Format("{0} Projects", SolutionDetails.SolutionsInfoList(CodeAnalysisView.CurrentSolutionIndex).ProjectsInfoList.Count)
        CodeAnalysisView.Form.ReflectStatus()

        CodeAnalysisView.ProjectList = (From row In SolutionDetails.SolutionsInfoList(CodeAnalysisView.CurrentSolutionIndex).ProjectsInfoList Order By row.ProjectLastWrite Descending Select row.ProjectName).ToList
        CodeAnalysisView.Form.ReflectProjectList()

        Dim sourelist = New List(Of SourceInfo)
        Dim tmp = New List(Of SourceInfo)

        For Each proj In SolutionDetails.SolutionsInfoList(CodeAnalysisView.CurrentSolutionIndex).ProjectsInfoList
            SourceScan = New CodeAnalysisModel.SourceScan(proj.ProjectSpec)
            tmp = (From row In SourceScan.SourceInfoList).ToList
            For Each item In tmp
                sourelist.Add(item)
            Next
        Next
        '        Dim info = (From row In sourelist Order By row.SourceLastWrite Descending).ToList

        CodeAnalysisView.SourceSpecList = (From row In sourelist
                                           Order By row.SourceLastWrite Descending
                                           Select row.SourceSpec Distinct).ToList
        CodeAnalysisView.Form.ReflectSourceSpecList

    End Sub

    Private Sub ProjectsInfoListScanProjectDoneEventHandler()

        SolutionDetails.SolutionsInfoList(CodeAnalysisView.CurrentSolutionIndex).AssignProjectList(ProjectScan.ProjectInfoList)

        ReflectCurrentProject()

    End Sub

    Private Sub ProjectsInfoListScanProjectEventHandler(path As String)

        CodeAnalysisView.Status = path
        CodeAnalysisView.Form.ReflectStatus()

    End Sub

    Private mProjectScan As CodeAnalysisModel.ProjectScan
    Public Property ProjectScan() As CodeAnalysisModel.ProjectScan
        Get
            Return mProjectScan
        End Get
        Set(ByVal value As CodeAnalysisModel.ProjectScan)
            mProjectScan = value
        End Set
    End Property


    Private mSolutionScan As CodeAnalysisModel.SolutionScan
    Public Property SolutionScan() As CodeAnalysisModel.SolutionScan
        Get
            Return mSolutionScan
        End Get
        Set(ByVal value As CodeAnalysisModel.SolutionScan)
            mSolutionScan = value
        End Set
    End Property

    Private Sub CodeAnalysisViewSolutionScanEventHandler()

        SolutionScan = New CodeAnalysisModel.SolutionScan(CodeAnalysisView.SolutionRoot)

        AddHandler SolutionScan.ScanSolutionEvent, AddressOf SolutionsInfoListScanSolutionEventHandler
        AddHandler SolutionScan.ScanSolutionDone, AddressOf SolutionsInfoListScanSolutionDoneEventHandler

        SolutionScan.LaunchSolutionScan()

    End Sub

    Private Sub SolutionsInfoListScanSolutionEventHandler(path As String)

        CodeAnalysisView.Status = path
        CodeAnalysisView.Form.ReflectStatus()

    End Sub

    Private mSolutionDetails As CodeAnalysisDatabase.SolutionsDetails
    Public Property SolutionDetails() As CodeAnalysisDatabase.SolutionsDetails
        Get
            Return mSolutionDetails
        End Get
        Set(ByVal value As CodeAnalysisDatabase.SolutionsDetails)
            mSolutionDetails = value
        End Set
    End Property

    Private Sub SolutionsInfoListScanSolutionDoneEventHandler()

        CodeAnalysisView.Status = String.Format("{0} Solutions", SolutionScan.SolutionInfoList.Count)
        CodeAnalysisView.Form.ReflectStatus()

        CodeAnalysisView.SolutionsList = (From row In SolutionScan.SolutionInfoList Order By row.SolutionLastWrite Descending Select row.SolutionName).ToList
        CodeAnalysisView.Form.ReflectSolutionList()

    End Sub

    Private Sub CodeAnalysisViewLoadEventHandler()

        CodeAnalysisView.Form.ReflectSolutionRoot()
        SolutionScan = New CodeAnalysisModel.SolutionScan(CodeAnalysisView.SolutionRoot)

        SolutionDetails = New CodeAnalysisDatabase.SolutionsDetails()
        CodeAnalysisView.SolutionsList = (From row In SolutionDetails.SolutionsInfoList Order By row.SolutionLastWrite Descending Select row.SolutionName).ToList
        CodeAnalysisView.Form.ReflectSolutionList()

    End Sub

End Class
