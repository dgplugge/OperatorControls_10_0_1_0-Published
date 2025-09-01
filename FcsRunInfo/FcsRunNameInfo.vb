Public Class FcsRunNameInfo

    Private Shared mNihUserList = Nothing
    Public Shared ReadOnly Property NihUserList() As List(Of String)
        Get
            If mNihUserList Is Nothing Then mNihUserList = FlowLabGroupDatabase.FlowLabGroup.UserList
            Return mNihUserList
        End Get
    End Property

    Private mFullRunSpec As String
    Public ReadOnly Property FullRunSpec() As String
        Get
            Return mFullRunSpec
        End Get
    End Property

    Private mFullRunPath As String
    Public ReadOnly Property FullRunPath() As String
        Get
            Return mFullRunPath
        End Get
    End Property
    Public Sub New(path As String)

        mFullRunSpec = path
        mFullRunPath = System.IO.Path.GetDirectoryName(path)
        mOriginalName = System.IO.Path.GetFileNameWithoutExtension(path)

    End Sub

    Private mNameArray() = Nothing
    Public ReadOnly Property NameArray As String()
        Get
            If mNameArray Is Nothing Then mNameArray = OriginalName.ToUpper.Split("_")
            Return mNameArray
        End Get
    End Property

    Private mOriginalName As String
    Public ReadOnly Property OriginalName() As String
        Get
            Return mOriginalName
        End Get
    End Property

    Private mUserRunFlag = Nothing
    Public ReadOnly Property UserRunFlag() As String
        Get
            If mUserRunFlag Is Nothing Then mUserRunFlag = NameArray.Length > 4
            Return mUserRunFlag
        End Get
    End Property

    ' dgp rev 6/5/09 
    Private Function IsMachine(ByVal item As String) As Boolean

        Return (Char.IsLetter(item.Substring(0, 1)) And Char.IsDigit(item.Substring(item.Length - 1, 1)))

    End Function

    ' dgp rev 6/5/09 
    Private Function IsTime(ByVal item As String) As Boolean

        Return (Char.IsDigit(item.Substring(0, 1)) And item.Contains("!"))

    End Function

    ' dgp rev 6/5/09 
    Private Function IsRun(ByVal item As String) As Boolean

        If (item.Length < 6) Then Return False ' not long enough

        Return (item.Substring(0, 1) = "R" And Char.IsDigit(item.Substring(1, 5)))

    End Function

    ' dgp rev 6/5/09 
    Private Function IsUser(ByVal item As String) As Boolean

        Return (Char.IsLetter(item))

    End Function

    ' dgp rev 6/5/09 
    Private Function IsDate(ByVal item As String) As Boolean

        Return (item.Contains("-"))

    End Function

    Private mMachine = Nothing
    Public ReadOnly Property Machine() As String
        Get
            If mMachine Is Nothing Then ParseName()
            Return mMachine
        End Get
    End Property

    Private mFixedDate = Nothing
    Public ReadOnly Property FixedDate() As String
        Get
            If mFixedDate Is Nothing Then ParseName()
            Return mFixedDate
        End Get
    End Property

    Private mRunTime = Nothing
    Public ReadOnly Property RunTime() As String
        Get
            If mRunTime Is Nothing Then ParseName()
            Return mRunTime
        End Get
    End Property

    Private mRunUser = Nothing
    Public ReadOnly Property RunUser() As String
        Get
            If mRunUser Is Nothing Then ParseName()
            Return mRunUser
        End Get
    End Property

    Private mRxxxxx = Nothing
    Public ReadOnly Property Rxxxxx() As String
        Get
            If mRxxxxx Is Nothing Then ParseName()
            Return mRxxxxx
        End Get
    End Property

    Private mFullyFormattedFlag = Nothing
    Public ReadOnly Property FullyFormattedFlag() As String
        Get
            If mFullyFormattedFlag Is Nothing Then ParseName()
            Return mFullyFormattedFlag
        End Get
    End Property

    Private Sub NormalizeDate()

        If (FixedDate = "") Then mNormDate = Now
        Try
            DateTime.TryParse(FixedDate, mNormDate)
        Catch ex As Exception
            If (Not DateTime.TryParse(FixedDate, mNormDate)) Then mNormDate = Now
        End Try

    End Sub

    ' dgp rev 6/5/09 
    Private mNormDate = Nothing
    Public ReadOnly Property NormDate() As DateTime
        Get
            If mNormDate Is Nothing Then NormalizeDate()
            Return mNormDate
        End Get
    End Property

    Private mRunDate = Nothing
    Public ReadOnly Property RunDate() As DateTime
        Get
            If mRunDate Is Nothing Then mRunDate = NormDate
            Return mRunDate
        End Get
    End Property

    Private mRunNum = Nothing
    Public ReadOnly Property RunNum() As Integer
        Get
            If mRunNum Is Nothing Then
                Try
                    mRunNum = CInt(Rxxxxx.ToUpper.Replace("R", "0"))
                Catch ex As Exception
                    mRunNum = 0
                End Try
            End If
            Return mRunNum
        End Get
    End Property

    Private mSortIndex As Integer = 0
    Public Property SortIndex() As Integer
        Get
            Return mSortIndex
        End Get
        Set(ByVal value As Integer)
            mSortIndex = value
        End Set
    End Property

    Private Sub ParseName()

        mFullyFormattedFlag = False
        mMachine = ""
        mFixedDate = ""
        mRunTime = ""
        mRunUser = ""
        mRxxxxx = ""
        Select Case NameArray.Length
            Case 3
                If (IsDate(NameArray(1))) Then
                    mMachine = NameArray(0)
                    mFixedDate = NameArray(1)
                    mRunTime = NameArray(2)
                End If
            Case 5
                If (Me.IsDate(NameArray(1)) And Me.IsRun(NameArray(4))) Then
                    mFullyFormattedFlag = True
                    mMachine = NameArray(0)
                    mFixedDate = NameArray(1)
                    mRunTime = NameArray(2)
                    mRunUser = NameArray(3)
                    mRxxxxx = NameArray(4)
                End If
        End Select

    End Sub

End Class
