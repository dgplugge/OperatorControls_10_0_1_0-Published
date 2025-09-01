Public Class FcsRunInfoSortList

    Private mFcsUserRunInfoList = Nothing
    Public ReadOnly Property FcsUserRunInfoList() As List(Of FcsUserRunInfo)
        Get
            If mFcsUserRunInfoList Is Nothing Then ProcessRuns()
            Return mFcsUserRunInfoList
        End Get
    End Property

    Private mFcsRunSpecList As List(Of String)
    Public ReadOnly Property FcsRunSpecList() As List(Of String)
        Get
            Return mFcsRunSpecList
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mFcsRunSpecList = lst

    End Sub

    Private Sub ProcessRuns()

        mFcsUserRunInfoList = New List(Of FcsUserRunInfo)
        For Each item In FcsRunSpecList
            mFcsUserRunInfoList.Add(New FcsUserRunInfo(item))
        Next

    End Sub

    Public Sub SortByRun()

        FcsUserRunInfoList.Sort(New FcsUserRunComparer)
        mFcsRunSpecList = New List(Of String)
        For Each run In FcsUserRunInfoList
            mFcsRunSpecList.Add(run.FullRunPath)
        Next

    End Sub

    Public Sub SortByDate()

        FcsUserRunInfoList.Sort(New FcsUserRunDateComparer)
        mFcsRunSpecList = New List(Of String)
        For Each run In FcsUserRunInfoList
            mFcsRunSpecList.Add(run.FullRunPath)
        Next

    End Sub

    Private Class FcsUserRunComparer
        Implements IComparer(Of FcsUserRunInfo)

        Public Function Compare(x As FcsUserRunInfo, y As FcsUserRunInfo) As Integer Implements IComparer(Of FcsUserRunInfo).Compare

            If x.RunNameInfo.RunNum > y.RunNameInfo.RunNum Then Return 1
            If x.RunNameInfo.RunNum < y.RunNameInfo.RunNum Then Return -1
            If x.RunNameInfo.RunNum = y.RunNameInfo.RunNum Then Return 0
            Return -1

        End Function
    End Class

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


End Class
