Public Class FcsRunsServerRoots

    Private Shared mFcsRunRootInfoTableAdapter = Nothing
    Public Shared ReadOnly Property FcsRunRootInfoTableAdapter() As FcsFileInfoDataSetTableAdapters.FcsRunRootInfoTableAdapter
        Get
            If mFcsRunRootInfoTableAdapter Is Nothing Then mFcsRunRootInfoTableAdapter = New FcsFileInfoDataSetTableAdapters.FcsRunRootInfoTableAdapter
            Return mFcsRunRootInfoTableAdapter
        End Get
    End Property

    Private Shared mFcsRunUniqueServerList = Nothing
    Public Shared ReadOnly Property FcsRunUniqueServerList() As List(Of String)
        Get
            If mFcsRunUniqueServerList Is Nothing Then
                mFcsRunUniqueServerList = New List(Of String)
                Dim rows = FcsRunRootInfoTableAdapter.GetData
                Dim tmp = (From row In rows Select row.FcsRunRootPath).ToList
                For Each item In tmp
                    Dim arr = item.Split("\")
                    If arr.Count > 2 Then
                        If Not mFcsRunUniqueServerList.contains(arr(2)) Then mFcsRunUniqueServerList.add(arr(2))
                    End If
                Next
            End If
            Return mFcsRunUniqueServerList
        End Get
    End Property

End Class
