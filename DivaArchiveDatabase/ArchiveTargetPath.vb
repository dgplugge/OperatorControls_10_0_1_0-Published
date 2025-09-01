Public Class ArchiveTargetPath

    Private mCurrentUser = Nothing
    Public ReadOnly Property CurrentUser() As String
        Get
            If mCurrentUser Is Nothing Then mCurrentUser = DivaXmlApi.NciUser
            Return mCurrentUser
        End Get
    End Property

    Private mUniqueFcsRunName = Nothing
    Public ReadOnly Property UniqueFcsRunName() As String
        Get
            If mUniqueFcsRunName Is Nothing Then
                mUniqueFcsRunName = String.Format("{0}_{1}_{2}_{3}_{4}", DivaXmlApi.SerialNumber,
                                       Format(DivaXmlApi.NormExperDate, "MMM-dd-yyyy"),
                                       Format(DivaXmlApi.NormExperDate, "hh!mm"),
                                       DivaXmlApi.NciUser,
                                       DivaXmlApi.Rxxxxx)
            End If
            Return mUniqueFcsRunName
        End Get
    End Property

    Private mAssignedRun = Nothing
    Public ReadOnly Property AssignedRun() As String
        Get
            If mAssignedRun Is Nothing Then mAssignedRun = DivaXmlApi.Rxxxxx
            Return mAssignedRun
        End Get
    End Property

    ' dgp xyzzy Assigning User 
    Private mSourcePath = Nothing
    Public ReadOnly Property SourcePath() As String
        Get
            Return mSourcePath
        End Get
    End Property


    Private mDivaXmlApi = Nothing
    Public ReadOnly Property DivaXmlApi() As DivaXmlApi
        Get
            If mDivaXmlApi Is Nothing Then mDivaXmlApi = New DivaXmlApi(SourcePath)
            Return mDivaXmlApi
        End Get
    End Property

    Private mAssignedUserFlag As Boolean
    Public ReadOnly Property AssignedUserFlag() As Boolean
        Get
            Return mAssignedUserFlag
        End Get
    End Property

    Public Sub New(path As String)

        mSourcePath = path
        mDivaXmlApi = New DivaXmlApi(mSourcePath)
        mAssignedUserFlag = mDivaXmlApi.AssignedNCIFlag

    End Sub

    Public ReadOnly Property ArchiveCurrentTargetName() As String
        Get
            Return String.Format("{0}_{1}_{2}", UniqueFcsRunName, CurrentUser, AssignedRun)
        End Get
    End Property

    Private mArchiveRootCount = Nothing
    Public ReadOnly Property ArchiveRootCount() As Integer
        Get
            If mArchiveRootCount Is Nothing Then mArchiveRootCount = ArchiveRoots.ArchiveInfoList.Count
            Return mArchiveRootCount
        End Get
    End Property

    Private Shared mArchiveInfoList = Nothing
    Public Shared ReadOnly Property ArchiveInfoList() As List(Of ArchiveInfo)
        Get
            If mArchiveInfoList Is Nothing Then mArchiveInfoList = ArchiveRoots.ArchiveInfoList
            Return mArchiveInfoList
        End Get
    End Property

    Private mDatabaseLogPath = Nothing
    Public ReadOnly Property DatabaseLogPath() As String
        Get
            Return mDatabaseLogPath
        End Get
    End Property

    Private mIsilonIndex As Integer
    Public ReadOnly Property IsilonIndex() As Integer
        Get
            Return mIsilonIndex
        End Get
    End Property

    Private Function NonIsilonPath(root As String) As String

        NonIsilonPath = ""
        Try
            NonIsilonPath = System.IO.Path.Combine(root.Trim, DivaXmlApi.SerialNumber)
            NonIsilonPath = System.IO.Path.Combine(NonIsilonPath, DivaXmlApi.Year)
            NonIsilonPath = System.IO.Path.Combine(NonIsilonPath, DivaXmlApi.YYYYMMDD)
            NonIsilonPath = System.IO.Path.Combine(NonIsilonPath, DivaXmlApi.NciUser)
            NonIsilonPath = System.IO.Path.Combine(NonIsilonPath, DivaXmlApi.Rxxxxx)
        Catch ex As Exception
            NonIsilonPath = ""
        End Try

    End Function

    Private Function IsilonPath(root As String) As String

        IsilonPath = System.IO.Path.Combine(root.Trim, CurrentUser)
        IsilonPath = System.IO.Path.Combine(IsilonPath, "Diva Experiments")
        IsilonPath = System.IO.Path.Combine(IsilonPath, UniqueFcsRunName)
        IsilonPath = System.IO.Path.Combine(IsilonPath, DivaXmlApi.ExperName)

    End Function

    ' dgp fghhg
    Private mArchiveCurrentTargetDirectoryList = Nothing
    Public ReadOnly Property ArchiveCurrentTargetDirectoryList() As List(Of String)
        Get
            If mArchiveCurrentTargetDirectoryList Is Nothing Then
                mArchiveCurrentTargetDirectoryList = New List(Of String)
                For Each item In ArchiveInfoList
                    If (item.RootFormat.ToLower = "isilon") Then
                        Dim path = IsilonPath(item.RootPath.Trim)
                        mIsilonIndex = mArchiveCurrentTargetDirectoryList.Count
                        mArchiveCurrentTargetDirectoryList.add(path)
                        mDatabaseLogPath = path
                    Else
                        Dim path = NonIsilonPath(item.RootPath.Trim)
                        If Not path = "" Then mArchiveCurrentTargetDirectoryList.add(path)
                    End If
                Next
                End If
            Return mArchiveCurrentTargetDirectoryList
        End Get
    End Property


End Class
