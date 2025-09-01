Public Class ArchiveRoots

    Private Shared Sub RetrieveUserRoots()

        Dim rows = DivaRootInfoTableAdapter.GetDataByArchiveRoots()
        mArchiveTargetRoots = (From row In rows Select row.DivaRootPath).ToList
        mArchiveTargetFormatList = (From row In rows Select row.FormatString).ToList

    End Sub

    Private Shared mDivaRootInfoTableAdapter = Nothing
    Public Shared ReadOnly Property DivaRootInfoTableAdapter() As ArchiveDataSetTableAdapters.DivaRootInfoTableAdapter
        Get
            If mDivaRootInfoTableAdapter Is Nothing Then mDivaRootInfoTableAdapter = New ArchiveDataSetTableAdapters.DivaRootInfoTableAdapter
            Return mDivaRootInfoTableAdapter
        End Get
    End Property

    Private Shared mArchiveInfoList = Nothing
    Public Shared ReadOnly Property ArchiveInfoList() As List(Of ArchiveInfo)
        Get
            If mArchiveInfoList Is Nothing Then
                mArchiveInfoList = New List(Of ArchiveInfo)
                For idx = 0 To ArchiveTargetRoots.Count - 1
                    mArchiveInfoList.add(New ArchiveInfo(ArchiveTargetRoots(idx), ArchiveTargetFormatList(idx)))
                Next
            End If
            Return mArchiveInfoList
        End Get
    End Property

    Private Shared mArchiveTargetRoots = Nothing
    Private Shared ReadOnly Property ArchiveTargetRoots() As List(Of String)
        Get
            If mArchiveTargetRoots Is Nothing Then RetrieveUserRoots()
            Return mArchiveTargetRoots
        End Get
    End Property

    Private Shared mArchiveTargetFormatList = Nothing
    Private Shared ReadOnly Property ArchiveTargetFormatList() As List(Of String)
        Get
            If mArchiveTargetFormatList Is Nothing Then RetrieveUserRoots()
            Return mArchiveTargetFormatList
        End Get
    End Property


End Class
