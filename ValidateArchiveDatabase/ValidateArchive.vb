Public Class ValidateArchive

    Private Shared mDivaArchiveLogTableAdapter = Nothing
    Public Shared ReadOnly Property DivaArchiveLogTableAdapter() As ValidateArchiveDataSetTableAdapters.DivaArchiveLogTableAdapter
        Get
            If mDivaArchiveLogTableAdapter Is Nothing Then mDivaArchiveLogTableAdapter = New ValidateArchiveDataSetTableAdapters.DivaArchiveLogTableAdapter
            Return mDivaArchiveLogTableAdapter
        End Get
    End Property

    Private mCompleteList = Nothing
    Public ReadOnly Property CompleteList() As List(Of ValidateArchiveInfo)
        Get
            If mCompleteList Is Nothing Then
                mCompleteList = (From row In DivaArchiveLogTableAdapter.GetData
                                 Order By row.ArchiveDateTime Descending
                                 Select New ValidateArchiveInfo(row.NihUser.Trim, row.Rxxxxx, row.ArchiveDateTime)).Distinct.ToList
            End If
            Return mCompleteList
        End Get
    End Property

    Private mUniqueList = Nothing
    Public ReadOnly Property UniqueList() As List(Of ValidateArchiveInfo)
        Get
            If mUniqueList Is Nothing Then
                mUniqueList = New List(Of ValidateArchiveInfo)
                For Each item In CompleteList
                    If Not mUniqueList.Contains(item) Then mUniqueList.add(item)
                Next
            End If
            Return mUniqueList
        End Get
    End Property


    Private mOrderedUserList = Nothing
    Public ReadOnly Property OrderedUserList() As List(Of String)
        Get
            If mOrderedUserList Is Nothing Then
                mOrderedUserList = (From row In UniqueList Select row.NIHUser.Trim).ToList
            End If
            Return mOrderedUserList
        End Get
    End Property

    Private mOrderedRunList = Nothing
    Public ReadOnly Property OrderedRunList() As List(Of String)
        Get
            If mOrderedRunList Is Nothing Then
                mOrderedRunList = (From row In UniqueList Select row.Rxxxxx.Trim).ToList
            End If
            Return mOrderedRunList
        End Get
    End Property

    Private mOrderedDateList = Nothing
    Public ReadOnly Property OrderedDateList() As List(Of DateTime)
        Get
            If mOrderedDateList Is Nothing Then
                mOrderedDateList = (From row In UniqueList Select row.ArchiveDate).ToList
            End If
            Return mOrderedDateList
        End Get
    End Property

End Class
