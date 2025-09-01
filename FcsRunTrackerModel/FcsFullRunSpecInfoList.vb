Public Class FcsFullRunSpecInfoList

    Private mFcsRunOriginalList = Nothing
    Public ReadOnly Property FcsRunOriginalList() As List(Of String)
        Get
            Return mFcsRunOriginalList
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mFcsRunOriginalList = lst

    End Sub

    Private Sub ProcessingOriginalList()

        mFcsRunSortableList = New List(Of FcsFullRunSpecInfo)
        For Each item In FcsRunOriginalList
            mFcsRunSortableList.add(New FcsFullRunSpecInfo(item))
        Next

    End Sub

    Private Class FcsUserRunDateComparer
        Implements IComparer(Of FcsFullRunSpecInfo)

        Public Function Compare(x As FcsFullRunSpecInfo, y As FcsFullRunSpecInfo) As Integer Implements IComparer(Of FcsFullRunSpecInfo).Compare

            Try
                Return DateTime.Compare(x.NormDate, y.NormDate)
            Catch ex As Exception
                Return -1
            End Try
            Return -1

        End Function
    End Class

    Private Class FcsUserRunComparer
        Implements IComparer(Of FcsFullRunSpecInfo)

        Public Function Compare(x As FcsFullRunSpecInfo, y As FcsFullRunSpecInfo) As Integer Implements IComparer(Of FcsFullRunSpecInfo).Compare

            If x.RunNum > y.RunNum Then Return 1
            If x.RunNum < y.RunNum Then Return -1
            If x.RunNum = y.RunNum Then Return 0
            Return -1

        End Function
    End Class

    Public Sub SortByRun()

        FcsRunSortableList.Sort(New FcsUserRunComparer)
        mFcsRunOriginalList = New List(Of String)
        For Each item In FcsRunSortableList
            mFcsRunOriginalList.add(item.FullSpec)
        Next

    End Sub

    Public Sub SortByDate()

        FcsRunSortableList.Sort(New FcsUserRunDateComparer)
        mFcsRunOriginalList = New List(Of String)
        For Each item In FcsRunSortableList
            item.SortIndex = mFcsRunOriginalList.Count + 1
            mFcsRunOriginalList.add(item.OriginalName)
        Next

    End Sub

    Private mFcsRunSortableList = Nothing
    Public ReadOnly Property FcsRunSortableList() As List(Of FcsFullRunSpecInfo)
        Get
            If mFcsRunSortableList Is Nothing Then ProcessingOriginalList()
            Return mFcsRunSortableList
        End Get
    End Property

    Public Enum SortType
        Invalid = -1
        [Datesort] = 0
        RunSort = 1
    End Enum

    Private mSortOrder As SortType = SortType.Datesort
    Public Property SortOrder() As SortType
        Get
            Return mSortOrder
        End Get
        Set(ByVal value As SortType)
            mSortOrder = value
        End Set
    End Property

    Private Sub CreateLists()

        mRxxxxxList = New List(Of String)
        mDateList = New List(Of String)
        mFullRunNameList = New List(Of String)
        mMapRunToMain = New List(Of Integer)
        mMapDateToMain = New List(Of Integer)
        Select Case SortOrder
            Case SortType.Datesort
                CreateDateSortedLists()
            Case SortType.RunSort
                CreateRunSortedLists()
        End Select

    End Sub

    Private Sub CreateRunSortedLists()

        FcsRunSortableList.Sort(New FcsUserRunComparer)
        For Each item In FcsRunSortableList
            item.SortIndex = mFcsRunOriginalList.Count + 1
            mFullRunNameList.add(item.OriginalName)
            mRxxxxxList.add(item.Rxxxxx)
            mMapRunToMain.add(item.SortIndex)
        Next

        FcsRunSortableList.Sort(New FcsUserRunDateComparer)
        For Each item In FcsRunSortableList
            mDateList.add(item.RunDate)
            mMapDateToMain.add(item.SortIndex)
        Next

    End Sub

    Private Sub CreateDateSortedLists()

        FcsRunSortableList.Sort(New FcsUserRunDateComparer)
        For Each item In FcsRunSortableList
            item.SortIndex = mFullRunNameList.Count
            mFullRunNameList.add(item.OriginalName)
            mDateList.add(item.RunDate)
            mMapDateToMain.add(item.SortIndex)
        Next

        FcsRunSortableList.Sort(New FcsUserRunComparer)
        For Each item In FcsRunSortableList
            mRxxxxxList.add(item.Rxxxxx)
            mMapRunToMain.add(item.SortIndex)
        Next

    End Sub

    Private mRxxxxxList = Nothing
    Public ReadOnly Property RxxxxxList() As List(Of String)
        Get
            If mRxxxxxList Is Nothing Then CreateLists()
            Return mRxxxxxList
        End Get
    End Property

    Private mMapRunToMain = Nothing
    Public ReadOnly Property MapRunToMain() As List(Of Integer)
        Get
            If mMapRunToMain Is Nothing Then CreateLists()
            Return mMapRunToMain
        End Get
    End Property

    Private mMapDateToMain = Nothing
    Public ReadOnly Property MapDateToMain() As List(Of Integer)
        Get
            If mMapDateToMain Is Nothing Then CreateLists()
            Return mMapDateToMain
        End Get
    End Property

    Private mDateList = Nothing
    Public ReadOnly Property DateList() As List(Of String)
        Get
            If mDateList Is Nothing Then CreateLists()
            Return mDateList
        End Get
    End Property

    Private mFullRunNameList = Nothing
    Public ReadOnly Property FullRunNameList() As List(Of String)
        Get
            If mFullRunNameList Is Nothing Then CreateLists()
            Return mFullRunNameList
        End Get
    End Property


End Class
