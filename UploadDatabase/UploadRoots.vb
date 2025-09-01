Public Class UploadRoots

    Private Shared Sub RetrieveUserRoots()

        Dim rows = FcsRunRootInfoTableAdapter.GetDataByUploadRoots()
        mUploadTargetRoots = (From row In rows Select row.FcsRunRootPath).ToList
        mUploadTargetFormatList = (From row In rows Select row.FormatString).ToList
        mUploadAliasRoots = (From row In rows Select row.AliasPath).ToList

    End Sub

    Private Shared mFcsRunRootInfoTableAdapter = Nothing
    Public Shared ReadOnly Property FcsRunRootInfoTableAdapter() As UploadDataSetTableAdapters.FcsRunRootInfoTableAdapter
        Get
            If mFcsRunRootInfoTableAdapter Is Nothing Then mFcsRunRootInfoTableAdapter = New UploadDataSetTableAdapters.FcsRunRootInfoTableAdapter
            Return mFcsRunRootInfoTableAdapter
        End Get
    End Property

    Private Shared mUploadInfoList = Nothing
    Public Shared ReadOnly Property UploadInfoList() As List(Of UploadInfo)
        Get
            If mUploadInfoList Is Nothing Then
                mUploadInfoList = New List(Of UploadInfo)
                For idx = 0 To UploadTargetRoots.Count - 1
                    mUploadInfoList.add(New UploadInfo(UploadTargetRoots(idx), UploadTargetFormatList(idx), UploadAliasRoots(idx)))
                Next
            End If
            Return mUploadInfoList
        End Get
    End Property

    Private Shared mUploadTargetRoots = Nothing
    Public Shared ReadOnly Property UploadTargetRoots() As List(Of String)
        Get
            If mUploadTargetRoots Is Nothing Then RetrieveUserRoots()
            Return mUploadTargetRoots
        End Get
    End Property

    Private Shared mUploadAliasRoots = Nothing
    Private Shared ReadOnly Property UploadAliasRoots() As List(Of String)
        Get
            If mUploadAliasRoots Is Nothing Then RetrieveUserRoots()
            Return mUploadAliasRoots
        End Get
    End Property

    Private Shared mUploadTargetFormatList = Nothing
    Private Shared ReadOnly Property UploadTargetFormatList() As List(Of String)
        Get
            If mUploadTargetFormatList Is Nothing Then RetrieveUserRoots()
            Return mUploadTargetFormatList
        End Get
    End Property


End Class
