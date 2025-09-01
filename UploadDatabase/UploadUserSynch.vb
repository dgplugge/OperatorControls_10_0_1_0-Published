Public Class UploadUserSynch

    Private mCurrentUser As String
    Public ReadOnly Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
    End Property

    Public Sub New(user As String)

        mCurrentUser = user

    End Sub

    Private mUploadInfoList = Nothing
    Public ReadOnly Property UploadInfoList() As List(Of UploadInfo)
        Get
            If mUploadInfoList Is Nothing Then mUploadInfoList = UploadRoots.UploadInfoList
            Return mUploadInfoList
        End Get
    End Property

    Private Function IsilonPath(root As String) As String

        IsilonPath = System.IO.Path.Combine(root, CurrentUser)
        IsilonPath = System.IO.Path.Combine(IsilonPath, "Fcs Runs")

    End Function

    Private Function NonIsilonPath(root As String) As String

        NonIsilonPath = System.IO.Path.Combine(root, CurrentUser)

    End Function

    Private mUploadCurrentTargetDirectoryList = Nothing
    Public ReadOnly Property UploadCurrentTargetDirectoryList() As List(Of String)
        Get
            If mUploadCurrentTargetDirectoryList Is Nothing Then
                mUploadCurrentTargetDirectoryList = New List(Of String)
                For Each item In UploadInfoList
                    If (item.RootFormat.ToLower = "isilon") Then
                        Dim path = IsilonPath(item.RootPath)
                        mUploadCurrentTargetDirectoryList.add(path)
                    ElseIf (item.RootFormat.ToLower = "branch99") Then
                        Dim path = NonIsilonPath(item.RootPath)
                        mUploadCurrentTargetDirectoryList.add(path)
                    Else
                        Dim path = System.IO.Path.Combine(item.RootPath, CurrentUser)
                        mUploadCurrentTargetDirectoryList.add(path)
                    End If
                Next
            End If
            Return mUploadCurrentTargetDirectoryList
        End Get
    End Property

End Class
