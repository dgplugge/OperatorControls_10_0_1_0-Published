Imports System.IO
Imports System.Text.RegularExpressions
Imports CodeAnalysisDatabase

Public Class ProjectScan

    Private mSolutionSpec As String
    Public Property SolutionSpec() As String
        Get
            Return mSolutionSpec
        End Get
        Set(ByVal value As String)
            mSolutionSpec = value
        End Set
    End Property

    Private mScanThread As Threading.Thread
    Public ReadOnly Property ScanThread() As Threading.Thread
        Get
            Return mScanThread
        End Get
    End Property

    Public Event ScanProjectDoneEvent()
    Public Event ScanProjectEvent(path As String)

    Public Sub LaunchProjectScan()

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanProjectThread))
        mScanThread.Name = "StartBackup"

        mScanThread.Start()

    End Sub

    Private mProjectInfoList = Nothing
    Public ReadOnly Property ProjectInfoList() As List(Of ProjectInfo)
        Get
            Return mProjectInfoList
        End Get
    End Property

    Public Sub AssignProjects(lst As List(Of ProjectInfo))

        mProjectInfoList = lst

    End Sub

    Private Sub ScanProjectThread()

        mProjectInfoList = New List(Of ProjectInfo)

        SurroundingSub(SolutionSpec)

        RaiseEvent ScanProjectDoneEvent()

    End Sub

    ' xyzzy
    Private Sub SurroundingSub(SlnPath As String)

        Dim tmp = New List(Of ProjectInfo)
        RaiseEvent ScanProjectEvent(SlnPath)

        Dim Content = File.ReadAllText(SlnPath)
        Dim projReg As Regex = New Regex("Project\(""\{[\w-]*\}""\) = ""([\w _]*.*)"", ""(.*\.(cs|fs|vcx|vb)proj)""", RegexOptions.Compiled)
        Dim matches = projReg.Matches(Content).Cast(Of Match)()
        Dim Projects = matches.[Select](Function(x) x.Groups(2).Value).ToList()

        For i As Integer = 0 To Projects.Count - 1
            If Not Path.IsPathRooted(Projects(i)) Then Projects(i) = Path.Combine(Path.GetDirectoryName(SlnPath), Projects(i))
            Projects(i) = Path.GetFullPath(Projects(i))
            Dim ProjSpec = Path.GetFullPath(Projects(i))
            tmp.Add(New ProjectInfo(ProjSpec))
            RaiseEvent ScanProjectEvent(SlnPath)
        Next

        mProjectInfoList = (From row In tmp Order By row.ProjectLastWrite Descending).ToList

    End Sub


    Public Sub New(root As String)

        mSolutionSpec = root

        ScanProjectThread()
        ' SurroundingSub(root)

    End Sub
End Class
