Imports System.IO

Public Class SolutionInfo

    Private mSolutionPath As String
    Public ReadOnly Property SolutionPath() As String
        Get
            Return mSolutionPath
        End Get
    End Property

    Private mSolutionSpec As String
    Public ReadOnly Property SolutionSpec() As String
        Get
            Return mSolutionSpec
        End Get
    End Property

    Private mSolutionCount As Integer
    Public ReadOnly Property SolutionCount() As Integer
        Get
            Return mSolutionCount
        End Get
    End Property

    Private mSolutionName As String
    Public ReadOnly Property SolutionName() As String
        Get
            Return mSolutionName
        End Get
    End Property

    Private mSolutionLastWrite As DateTime
    Public ReadOnly Property SolutionLastWrite() As DateTime
        Get
            Return mSolutionLastWrite
        End Get
    End Property

    Private mValidFlag As Boolean = True
    Public ReadOnly Property ValidFlag() As Boolean
        Get
            Return mValidFlag
        End Get
    End Property

    Private mProjectsInfoList As List(Of ProjectInfo)
    Public ReadOnly Property ProjectsInfoList() As List(Of ProjectInfo)
        Get
            Return mProjectsInfoList
        End Get
    End Property

    Public Sub AssignProjectList(lst As List(Of ProjectInfo))

        mProjectsInfoList = lst

    End Sub

    Public Sub New(name As String, path As String, last As DateTime, spec As String, cnt As Integer)

        mSolutionName = name
        mSolutionPath = path
        mSolutionLastWrite = last
        mSolutionSpec = spec
        mSolutionCount = cnt

    End Sub


    Public Sub New(path As String)

        Try
            mSolutionCount = System.IO.Directory.GetFiles(path, "*.sln").Count
            mSolutionSpec = System.IO.Directory.GetFiles(path, "*.sln")(0)
            mSolutionName = System.IO.Path.GetFileNameWithoutExtension(mSolutionSpec)
            mSolutionPath = System.IO.Path.GetDirectoryName(mSolutionSpec)
            mSolutionLastWrite = System.IO.Directory.GetLastWriteTime(mSolutionSpec)
        Catch ex As Exception
            mValidFlag = False
        End Try

    End Sub

End Class
