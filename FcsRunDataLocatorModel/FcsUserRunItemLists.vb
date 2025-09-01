Public Class FcsUserRunItemLists

    Public Sub New(lst As List(Of FcsUserRunInfo))

        mFcsUserRunInfoList = New List(Of FcsUserRunInfo)
        mFcsUserRunListDateSort = New List(Of FcsUserRunInfo)

        For Each item In lst
            mFcsUserRunInfoList.Add(item)
            mFcsUserRunListDateSort.Add(item)
        Next

        mFcsUserRunInfoList.Sort((New FcsUserRunComparer))
        mFcsUserRunListDateSort.Sort((New FcsUserRunDateComparer))

    End Sub

    Private mFcsUserRunInfoList As List(Of FcsUserRunInfo)
    Public ReadOnly Property FcsUserRunInfoList() As List(Of FcsUserRunInfo)
        Get
            Return mFcsUserRunInfoList
        End Get
    End Property

    Private mFcsUserRunListDateSort As List(Of FcsUserRunInfo)
    Public ReadOnly Property FcsUserRunListDateSort() As List(Of FcsUserRunInfo)
        Get
            Return mFcsUserRunListDateSort
        End Get
    End Property

    Private Class FcsUserRunDateComparer
        Implements IComparer(Of FcsUserRunInfo)

        Public Function Compare(x As FcsUserRunInfo, y As FcsUserRunInfo) As Integer Implements IComparer(Of FcsUserRunInfo).Compare

            Try
                Return DateTime.Compare(x.RunNameInfo.NormDate, y.RunNameInfo.NormDate)
                '                If x.RunNameInfo.NormDate < y.RunNameInfo.NormDate Then Return -1
                '                If x.RunNameInfo.NormDate = y.RunNameInfo.NormDate Then Return 0
            Catch ex As Exception
                Return -1
            End Try
            Return -1

        End Function
    End Class

    Private Class FcsUserRunComparer
        Implements IComparer(Of FcsUserRunInfo)

        Public Function Compare(x As FcsUserRunInfo, y As FcsUserRunInfo) As Integer Implements IComparer(Of FcsUserRunInfo).Compare

            If x.RunNameInfo.RunNum > y.RunNameInfo.RunNum Then Return 1
            If x.RunNameInfo.RunNum < y.RunNameInfo.RunNum Then Return -1
            If x.RunNameInfo.RunNum = y.RunNameInfo.RunNum Then Return 0
            Return -1

        End Function
    End Class

    Private mRxxxxxList = Nothing
    Public ReadOnly Property Rxxxxxlist As ArrayList
        Get
            If mRxxxxxList Is Nothing Then ScanRuns()
            Return mRxxxxxList
        End Get
    End Property

    Private mUniqueUserList = Nothing
    Public ReadOnly Property UniqueUserList As ArrayList
        Get
            If mUniqueUserList Is Nothing Then ScanRuns()
            Return mUniqueUserList
        End Get
    End Property

    Private mFullRunNameList = Nothing
    Public ReadOnly Property FullRunNameList As ArrayList
        Get
            If mFullRunNameList Is Nothing Then ScanRuns()
            Return mFullRunNameList
        End Get
    End Property

    Private mRunNumList = Nothing
    Public ReadOnly Property RunNumList As ArrayList
        Get
            If mRunNumList Is Nothing Then ScanRuns()
            Return mRunNumList
        End Get
    End Property

    Private mAllCapUserList As ArrayList

    Private Sub ScanRuns()

        mRxxxxxList = New ArrayList
        mRunNumList = New ArrayList
        mFullRunNameList = New ArrayList
        mUniqueUserList = New ArrayList
        mAllCapUserList = New ArrayList
        For Each item In FcsUserRunInfoList
            mRxxxxxList.add(item.RunNameInfo.Rxxxxx)
            mRunNumList.add(item.RunNameInfo.RunNum)
            mFullRunNameList.add(item.RunNameInfo.OriginalName)
            If Not mAllCapUserList.Contains(item.RunNameInfo.RunUser.ToUpper) Then
                mAllCapUserList.Add(item.RunNameInfo.RunUser.ToUpper)
                mUniqueUserList.add(item.RunNameInfo.RunUser)
            End If
        Next
        mUniqueUserList.Sort

    End Sub

    Private mRunDatelist = Nothing
    Public ReadOnly Property RunDatelist As ArrayList
        Get
            If mRunDatelist Is Nothing Then ScanRunDates()
            Return mRunDatelist
        End Get
    End Property

    Private Sub ScanRunDates()

        mRunDatelist = New ArrayList
        For Each item In FcsUserRunListDateSort
            mRunDatelist.add(item.RunNameInfo.NormDate)
        Next

    End Sub


End Class
