Imports System.Collections.Generic

Public Class RunList

    Private Shared mFullList As List(Of RunInfo)
    Public Shared Property FullList() As List(Of RunInfo)
        Get
            Return mFullList
        End Get
        Set(ByVal value As List(Of RunInfo))
            mFullList = value
        End Set
    End Property

    Public Shared Sub InitList(arr As ArrayList)
        ' Create a list of parts. 
        mOrderedFullRunList = Nothing
        mOrderedDateList = Nothing
        mOrderedRunNumList = Nothing

        FullList = New List(Of RunInfo)

        Dim idx = 0
        For Each item In arr
            Try
                Dim Run = New Run_Name(item)
                FullList.Add(New RunInfo() With { _
                     .FullRunName = item, _
                     .RunNum = Run.RunName, _
                     .OriginalOrder = idx, _
                     .RunDate = Run.NormDate
                })
                idx += 1
            Catch ex As Exception

            End Try
        Next

        RunInfo.SortOrder = 0
        FullList.Sort()
        idx = 0
        For Each item In FullList
            item.RunDateOrder = idx
            idx += 1
        Next
        RunInfo.SortOrder = 1
        FullList.Sort()
        idx = 0
        For Each item In FullList
            item.RunNumOrder = idx
            idx += 1
        Next

    End Sub

    Private Shared mRunNameRecords As ArrayList
    Public Shared ReadOnly Property RunNameRecords() As ArrayList
        Get
            mRunNameRecords = New ArrayList
            For idx = 0 To FullList.Count - 1
                CurrentIndex = idx
                mRunNameRecords.Add(FullList.Find(AddressOf FindByRunName))
            Next
            Return mRunNameRecords
        End Get
    End Property

    Private Shared mDateRecords As ArrayList
    Public Shared ReadOnly Property DateRecords() As ArrayList
        Get
            mDateRecords = New ArrayList
            For idx = 0 To FullList.Count - 1
                CurrentIndex = idx
                mDateRecords.Add(FullList.Find(AddressOf FindByDate))
            Next
            Return mDateRecords
        End Get
    End Property

    Private Shared mOrderedFullRunList = Nothing
    Public Shared Property OrderedFullRunList() As ArrayList
        Get
            mOrderedFullRunList = New ArrayList
            Dim item As RunInfo
            For Each item In FullList
                mOrderedFullRunList.add(item.FullRunName.ToUpper)
            Next
            Return mOrderedFullRunList
        End Get
        Set(ByVal value As ArrayList)
            mOrderedFullRunList = value
        End Set
    End Property

    Private Shared mOrderedRunNumList = Nothing
    Public Shared Property OrderedRunNumList() As ArrayList
        Get
            mOrderedRunNumList = New ArrayList
            Dim item As RunInfo
            For Each item In RunNameRecords
                If item.RunNum Is Nothing Then
                    mOrderedRunNumList.add("R00000")
                Else
                    mOrderedRunNumList.add(item.RunNum.ToUpper)
                End If
            Next
            Return mOrderedRunNumList
        End Get
        Set(ByVal value As ArrayList)
            mOrderedRunNumList = value
        End Set
    End Property


    Private Shared mOrderedDateList = Nothing
    Public Shared Property OrderedDateList() As ArrayList
        Get
            If mOrderedDateList Is Nothing Then
                mOrderedDateList = New ArrayList
                Dim item As RunInfo
                For Each item In DateRecords
                    mOrderedDateList.add(Format(item.RunDate, "MMM dd yyyy"))
                Next
            End If
            Return mOrderedDateList
        End Get
        Set(ByVal value As ArrayList)
            mOrderedDateList = value
        End Set
    End Property

    Private Shared mCurrentIndex As Integer
    Public Shared Property CurrentIndex() As Integer
        Get
            Return mCurrentIndex
        End Get
        Set(ByVal value As Integer)
            mCurrentIndex = value
        End Set
    End Property

    Private Shared Function FindByRunName(ByVal bk As RunInfo) As Boolean
        If bk.RunNumOrder = CurrentIndex Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Shared Function FindByDate(ByVal bk As RunInfo) As Boolean
        If bk.RunDateOrder = CurrentIndex Then
            Return True
        Else
            Return False
        End If
    End Function

End Class

Public Class RunInfo

    Implements IEquatable(Of RunInfo)
    Implements IComparable(Of RunInfo)

    Private mFullRunName As String
    Public Property FullRunName() As String
        Get
            Return mFullRunName
        End Get
        Set(ByVal value As String)
            mFullRunName = value
        End Set
    End Property

    Private mRunNum As String = ""
    Public Property RunNum() As String
        Get
            Return mRunNum
        End Get
        Set(ByVal value As String)
            mRunNum = value
        End Set
    End Property

    Private mRunDate As Date
    Public Property RunDate() As Date
        Get
            Return mRunDate
        End Get
        Set(ByVal value As Date)
            mRunDate = value
        End Set
    End Property

    Private mRunDateOrder As Integer
    Public Property RunDateOrder() As Integer
        Get
            Return mRunDateOrder
        End Get
        Set(ByVal value As Integer)
            mRunDateOrder = value
        End Set
    End Property

    Private mRunNumOrder As Integer
    Public Property RunNumOrder() As Integer
        Get
            Return mRunNumOrder
        End Get
        Set(ByVal value As Integer)
            mRunNumOrder = value
        End Set
    End Property

    Private mOriginalOrder As Integer
    Public Property OriginalOrder() As Integer
        Get
            Return mOriginalOrder
        End Get
        Set(ByVal value As Integer)
            mOriginalOrder = value
        End Set
    End Property

    Private Shared mSortOrder As Integer
    Public Shared Property SortOrder() As Integer
        Get
            Return mSortOrder
        End Get
        Set(ByVal value As Integer)
            mSortOrder = value
        End Set
    End Property

    Public Function SortByNameAscending(name1 As String, name2 As String) As Integer

        Return name1.CompareTo(name2)

    End Function

    Public Function CompareTo(comparePart As RunInfo) As Integer Implements System.IComparable(Of RunInfo).CompareTo

        ' A null value means that this object is greater. 
        Dim val = 1
        If comparePart Is Nothing Then
            Return 1
        Else
            Try
                Select Case RunInfo.SortOrder
                    Case 0
                        val = Me.RunDate.CompareTo(comparePart.RunDate)
                    Case 1
                        val = Me.RunNum.CompareTo(comparePart.RunNum)
                End Select

            Catch ex As Exception
                val = 0
            End Try
            Return val
        End If

    End Function

    Public Function Equals1(other As RunInfo) As Boolean Implements System.IEquatable(Of RunInfo).Equals

        Equals1 = True

    End Function

End Class
