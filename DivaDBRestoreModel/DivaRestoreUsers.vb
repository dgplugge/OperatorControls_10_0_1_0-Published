Public Class DivaRestoreUsers

    Private mCurrentYear As String
    Public ReadOnly Property CurrentYear() As String
        Get
            Return mCurrentYear
        End Get
    End Property

    Public Sub New(year As String)

        mCurrentYear = year
        mDivaRestoreDates = New DivaRestoreDatesX(year)

    End Sub

    Private mCurrentDate = Nothing
    Public ReadOnly Property CurrentDate As String
        Get
            Return mCurrentDate
        End Get
    End Property

    Private mDivaRestoreDates As DivaRestoreDatesX
    Public ReadOnly Property DivaRestoreDates() As DivaRestoreDatesX
        Get
            Return mDivaRestoreDates
        End Get
    End Property

    Public Sub SetDate(dat As String)

        mCurrentDate = dat

    End Sub

    Public Class UserInfo

        Private mUserName = Nothing
        Public ReadOnly Property UserName As String
            Get
                Return mUserName
            End Get
        End Property

        Private mFullPath = Nothing
        Public ReadOnly Property FullPath As String
            Get
                Return mFullPath
            End Get
        End Property

        Public Sub New(path As String)

            mFullPath = path
            mUserName = System.IO.Path.GetFileNameWithoutExtension(path)

        End Sub

    End Class

    Private Sub ScanForUsers()

        mUserPathList = New List(Of String)
        For Each datepath In DivaRestoreDates.DateInfoList
            If datepath.ExperDate = mCurrentDate Then
                For Each userpath In System.IO.Directory.GetDirectories(datepath.FullPath)
                    mUserPathList.add(userpath)
                Next
            End If
        Next

    End Sub

    Private Sub GetUniqueUSers()

        mUniqueDisplayUsers = New List(Of String)
        For Each item In UserInfoList
            If Not mUniqueDisplayUsers.contains(item.UserName) Then mUniqueDisplayUsers.add(item.UserName)
        Next

    End Sub

    Private mUniqueDisplayUsers = Nothing
    Public ReadOnly Property UniqueDisplayUsers() As List(Of String)
        Get
            If mUniqueDisplayUsers Is Nothing Then GetUniqueUSers()
            Return mUniqueDisplayUsers
        End Get
    End Property

    Private mUserPathList = Nothing
    Public ReadOnly Property UserPathList() As List(Of String)
        Get
            If mUserPathList Is Nothing Then ScanForUsers()
            Return mUserPathList
        End Get
    End Property

    Public Sub CreateUserInfoList()

        mUserInfoList = New List(Of UserInfo)

        For Each item In UserPathList
            mUserInfoList.Add(New UserInfo(item))
        Next

    End Sub


    Private mUserInfoList = Nothing
    Public ReadOnly Property UserInfoList() As List(Of UserInfo)
        Get
            If mUserInfoList Is Nothing Then CreateUserInfoList()
            Return mUserInfoList
        End Get
    End Property


End Class
