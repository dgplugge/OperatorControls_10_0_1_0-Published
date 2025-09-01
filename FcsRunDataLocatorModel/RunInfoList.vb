Public Class RunInfoList

    Public Sub New(paths As ArrayList)

        mFullRawList = paths

    End Sub

    Public Class RunComparer

        Implements IComparer

        Public Function Compare(ByVal x As Object, ByVal y As Object) As Integer Implements IComparer.Compare
            Return New CaseInsensitiveComparer().Compare(
                         CType(x, PathInfo).RunNumber, CType(y, PathInfo).RunNumber)
        End Function

    End Class

    Public Class DateComparer

        Implements IComparer

        Public Function Compare(ByVal x As Object, ByVal y As Object) As Integer Implements IComparer.Compare
            Return New CaseInsensitiveComparer().Compare(
                         CType(x, PathInfo).RunDate, CType(y, PathInfo).RunDate)
        End Function

    End Class

    Private mFullRawList = Nothing
    Public ReadOnly Property FullRawList() As ArrayList
        Get
            Return mFullRawList
        End Get
    End Property

    Private mFullRunName = Nothing
    Public ReadOnly Property FullRunName() As ArrayList
        Get
            If mFullRunName Is Nothing Then
                mFullRunName = New ArrayList
                For Each item In FullRecordList
                    mFullRunName.Add(item.FullRunName)
                Next
            End If
            Return mFullRunName
        End Get
    End Property

    Private mFullRunList = Nothing
    Public ReadOnly Property FullRunList() As ArrayList
        Get
            If mFullRunList Is Nothing Then
                mFullRunList = New ArrayList
                For Each item In FullRecordList
                    mFullRunList.add(item.RunOnly)
                Next
            End If
            Return mFullRunList
        End Get
    End Property

    Private mFullDateList = Nothing
    Public ReadOnly Property FullDateList() As ArrayList
        Get
            If mFullDateList Is Nothing Then
                mFullDateList = New ArrayList
                For Each item In FullRecordList
                    mFullDateList.add(item.RunDate)
                Next
            End If
            Return mFullDateList
        End Get
    End Property

    Private mFullRecordList = Nothing
    Public ReadOnly Property FullRecordList() As ArrayList
        Get
            If mFullRecordList Is Nothing Then ProcessLists()
            Return mFullRecordList
        End Get
    End Property

    Public Sub SortByRun()

        mFullDateList = Nothing
        mFullRunList = Nothing
        mFullRunName = Nothing
        FullRecordList.Sort(New RunInfoList.RunComparer)

    End Sub

    Public Sub SortByDate()

        mFullDateList = Nothing
        mFullRunList = Nothing
        mFullRunName = Nothing
        FullRecordList.Sort(New RunInfoList.DateComparer)

    End Sub

    Private Sub ProcessLists()

        mFullRecordList = New ArrayList
        For idx = 0 To FullRawList.Count - 1
            mFullRecordList.Add(New RunInfoList.PathInfo(FullRawList(idx)))
        Next

    End Sub

    Public Class PathInfo
        'Fields
        Private mFullRunName As String
        Private mRunMachine As String

        Private mRunDate As DateTime
        Public ReadOnly Property RunDate As DateTime
            Get
                Return Me.mRunDate
            End Get
        End Property

        Private mRunTime As String
        Public ReadOnly Property RunTime As String
            Get
                Return mRunTime
            End Get
        End Property

        Private mRunUser As String
        Public ReadOnly Property RunUser As String
            Get
                Return mRunUser
            End Get
        End Property

        Private mRunOnly As String
        Public ReadOnly Property RunOnly As String
            Get
                Return mRunOnly
            End Get
        End Property

        Private mRunNumber As Integer
        Public ReadOnly Property RunNumber As Integer
            Get
                Return mRunNumber
            End Get
        End Property

        Private mReservedFlag As Boolean = False
        Public ReadOnly Property ReservedFlag As Integer
            Get
                Return mReservedFlag
            End Get
        End Property

        Private m_NormDate As DateTime
        Public ReadOnly Property NormDate(datestring) As DateTime
            Get
                If (datestring = "") Then Return ""
                Try
                    If (datestring.Length > 9) Then
                        m_NormDate = DateTime.ParseExact(datestring, "dd-MMM-yyyy", Nothing)
                    Else
                        m_NormDate = DateTime.ParseExact(datestring, "dd-MMM-yy", Nothing)
                    End If
                Catch ex As Exception
                    If (DateTime.TryParse(datestring, m_NormDate)) Then
                        Return m_NormDate
                    End If
                    Return ""
                End Try
                Return m_NormDate
            End Get
        End Property

        'Constructor
        Public Sub New(ByVal path As String)

            mFullRunName = path
            Dim arr = path.Split("_")
            mRunMachine = ""
            mRunDate = Now
            mRunTime = ""
            mRunUser = ""
            mRunOnly = ""
            mRunNumber = -1
            Try
                If arr.Length = 2 Then
                    mReservedFlag = arr(0).ToLower.Contains("reserved")
                    mRunOnly = arr(1)
                    Dim mIsNumber
                    If mRunOnly.Substring(0, 1).ToLower = "r" Then mIsNumber = Long.TryParse(mRunOnly.Substring(1, 5), mRunNumber)
                ElseIf arr.Length = 3 Then
                    mRunMachine = arr(0)
                    mRunDate = NormDate(arr(1))
                    mRunTime = arr(2)
                ElseIf arr.Length = 5 Then
                    mRunMachine = arr(0)
                    mRunDate = NormDate(arr(1))
                    mRunTime = arr(2)
                    mRunUser = arr(3)
                    mRunOnly = arr(4)
                    mRunNumber = -1
                    Dim mIsNumber
                    If mRunOnly.Substring(0, 1).ToLower = "r" Then mIsNumber = Long.TryParse(mRunOnly.Substring(1, 5), mRunNumber)
                End If
            Catch ex As Exception

            End Try

        End Sub

        'Properties
        Public ReadOnly Property FullRunName As String
            Get
                Return Me.mFullRunName
            End Get
        End Property

        Public ReadOnly Property RunMachine As String
            Get
                Return Me.mRunMachine
            End Get
        End Property

    End Class

End Class
