Public Class UploadTargetPath

    Private mCurrentUser = Nothing
    Public ReadOnly Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
    End Property

    Public Sub AssignUser(user As String)

        mCurrentUser = user

    End Sub

    'Private mCurrentIndex As Integer = 0
    'Public Property CurrentIndex() As Integer
    '    Get
    '        Return mCurrentIndex
    '    End Get
    '    Set(ByVal value As Integer)
    '        mCurrentIndex = value
    '    End Set
    'End Property

    Public Sub AssignUniqueDataName(name As String)

        mUniqueFcsRunName = name

    End Sub

    Private mUniqueFcsRunName = Nothing
    Public ReadOnly Property UniqueFcsRunName() As String
        Get
            Return mUniqueFcsRunName
        End Get
    End Property

    Private mAssignedRun = Nothing
    Public Property AssignedRun() As String
        Get
            Return mAssignedRun
        End Get
        Set(ByVal value As String)
            mAssignedRun = value
        End Set
    End Property

    ' dgp xyzzy Assigning User 
    Public ReadOnly Property TransferReady() As Boolean
        Get
            Return mUniqueFcsRunName IsNot Nothing And mAssignedRun IsNot Nothing And mCurrentUser IsNot Nothing
        End Get
    End Property

    Public Sub New()


    End Sub

    Public ReadOnly Property UploadCurrentTargetName() As String
        Get
            If TransferReady Then
                Return String.Format("{0}_{1}_{2}", UniqueFcsRunName, CurrentUser, AssignedRun)
            Else
                Return ""
            End If
        End Get
    End Property

    Private mUploadRootCount = Nothing
    Public ReadOnly Property UploadRootCount() As Integer
        Get
            If mUploadRootCount Is Nothing Then mUploadRootCount = UploadRoots.UploadInfoList.Count
            Return mUploadRootCount
        End Get
    End Property

    'Private mUploadCurrentInfo = Nothing
    'Public ReadOnly Property UploadCurrentInfo() As UploadInfo
    '    Get
    '        Return UploadRoots.UploadInfoList(CurrentIndex)
    '    End Get
    'End Property

    Private Shared mUploadInfoList = Nothing
    Public Shared ReadOnly Property UploadInfoList() As List(Of UploadInfo)
        Get
            If mUploadInfoList Is Nothing Then mUploadInfoList = UploadRoots.UploadInfoList
            Return mUploadInfoList
        End Get
    End Property

    Private mDatabaseLogPath = Nothing
    Public ReadOnly Property DatabaseLogPath() As String
        Get
            Return mDatabaseLogPath
        End Get
    End Property

    Private mIsilonAliasPath = Nothing
    Public ReadOnly Property IsilonAliasPath() As String
        Get
            Return mIsilonAliasPath
        End Get
    End Property

    Private mBranch99AliasPath = Nothing
    Public ReadOnly Property Branch99AliasPath() As String
        Get
            Return mBranch99AliasPath
        End Get
    End Property

    Private mBranch99Path = Nothing
    Public ReadOnly Property Branch99Path() As String
        Get
            Return mBranch99Path
        End Get
    End Property

    Private mIsilonIndex As Integer
    Public ReadOnly Property IsilonIndex() As Integer
        Get
            Return mIsilonIndex
        End Get
    End Property

    Private Function NonIsilonPath(root As String) As String

        NonIsilonPath = System.IO.Path.Combine(root, CurrentUser)
        NonIsilonPath = System.IO.Path.Combine(NonIsilonPath, UploadCurrentTargetName)

    End Function

    Private Function IsilonPath(root As String) As String

        IsilonPath = System.IO.Path.Combine(root, CurrentUser)
        IsilonPath = System.IO.Path.Combine(IsilonPath, "Fcs Runs")
        IsilonPath = System.IO.Path.Combine(IsilonPath, UploadCurrentTargetName)

    End Function

    ' xyzzy create the FCS path names to server 
    Private mUploadCurrentTargetDirectoryList = Nothing
    Public ReadOnly Property UploadCurrentTargetDirectoryList() As List(Of String)
        Get
            If mUploadCurrentTargetDirectoryList Is Nothing Then
                If TransferReady Then
                    mUploadCurrentTargetDirectoryList = New List(Of String)
                    For Each item In UploadInfoList
                        If (item.RootFormat.ToLower = "isilon") Then
                            Dim path = IsilonPath(item.RootPath)
                            mIsilonAliasPath = IsilonPath(item.AliasRoot)
                            mIsilonIndex = mUploadCurrentTargetDirectoryList.Count
                            mUploadCurrentTargetDirectoryList.add(path)
                            mDatabaseLogPath = path
                        ElseIf (item.RootFormat.ToLower = "branch99") Then
                            Dim path = NonIsilonPath(item.RootPath)
                            mBranch99AliasPath = NonIsilonPath(item.AliasRoot)
                            mUploadCurrentTargetDirectoryList.add(path)
                            mBranch99Path = path
                        Else
                            Dim path = System.IO.Path.Combine(item.RootPath, CurrentUser)
                            path = System.IO.Path.Combine(path, UploadCurrentTargetName)
                            mUploadCurrentTargetDirectoryList.add(path)
                        End If
                    Next
                End If
            End If
            Return mUploadCurrentTargetDirectoryList
        End Get
    End Property

    'Public ReadOnly Property UploadCurrentTargetPath() As String
    '    Get
    '        If TransferReady Then
    '            Return System.IO.Path.Combine(UploadCurrentTargetDirectory, UploadCurrentTargetName)
    '        Else
    '            Return ""
    '        End If
    '    End Get
    'End Property



End Class
