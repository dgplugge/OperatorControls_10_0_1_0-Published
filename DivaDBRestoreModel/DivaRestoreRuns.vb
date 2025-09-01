Public Class DivaRestoreRuns

    Private mCurrentYear As String
    Public ReadOnly Property CurrentYear() As String
        Get
            Return mCurrentYear
        End Get
    End Property

    Public Sub New(year As String)

        mCurrentYear = year
        mDivaRestoreDates = New DivaRestoreDatesX(year)
        mDivaRestoreUsers = New DivaRestoreUsers(year)


    End Sub

    Private mCurrentDate = Nothing
    Public ReadOnly Property CurrentDate As String
        Get
            Return mCurrentDate
        End Get
    End Property

    Private mCurrentUser = Nothing
    Public ReadOnly Property CurrentUser As String
        Get
            Return mCurrentUser
        End Get
    End Property

    Private mDivaRestoreDates As DivaRestoreDatesX
    Public ReadOnly Property DivaRestoreDates() As DivaRestoreDatesX
        Get
            Return mDivaRestoreDates
        End Get
    End Property

    Private mDivaRestoreUsers As DivaRestoreUsers
    Public Property DivaRestoreUsers() As DivaRestoreUsers
        Get
            Return mDivaRestoreUsers
        End Get
        Set(ByVal value As DivaRestoreUsers)
            mDivaRestoreUsers = value
        End Set
    End Property

    Public Sub SetDate(dat As String)

        mCurrentDate = dat
        DivaRestoreUsers = New DivaRestoreUsers(CurrentYear)
        DivaRestoreUsers.SetDate(dat)

    End Sub

    Private mCurrentRun = Nothing
    Public ReadOnly Property CurrentRun As String
        Get
            Return mCurrentRun
        End Get
    End Property

    Public Sub SetRun(run As String)

        mCurrentRun = run
        mCurrentRunPath = Nothing

    End Sub

    Private Sub GetCurrentRun()

        mCurrentRunPath = ""
        For Each item In RunInfoList
            If item.RunName.ToLower = mCurrentRun.ToString.ToLower Then
                mCurrentRunPath = item.FullPath
                Exit Sub
            End If
        Next

    End Sub

    Private mCurrentRunPath = Nothing
    Public ReadOnly Property CurrentRunPath() As String
        Get
            If mCurrentRunPath Is Nothing Then GetCurrentRun
            Return mCurrentRunPath
        End Get
    End Property

    Private Sub CreateRunPathList()

        mRunPathList = New List(Of String)
        For Each user In DivaRestoreUsers.UserInfoList
            If user.UserName = mCurrentUser Then
                For Each runpath In System.IO.Directory.GetDirectories(user.FullPath)
                    mRunPathList.add(runpath)
                Next
            End If
        Next

    End Sub

    Private Sub CreateRunInfoList()

        mRunInfoList = New List(Of RunInfo)
        For Each item In RunPathList
            mRunInfoList.add(New RunInfo(item))
        Next

    End Sub

    Private Sub InitUserRUnList()

        mUserRunList = New List(Of String)
        For Each item In RunInfoList
            mUserRunList.add(item.RunName)
        Next

    End Sub

    Private mUserRunList = Nothing
    Public ReadOnly Property UserRunList() As List(Of String)
        Get
            If mUserRunList Is Nothing Then InitUserRUnList
            Return mUserRunList
        End Get
    End Property


    Private mRunInfoList = Nothing
    Public ReadOnly Property RunInfoList() As List(Of RunInfo)
        Get
            If mRunInfoList Is Nothing Then CreateRunInfoList
            Return mRunInfoList
        End Get
    End Property

    Public Class RunInfo

        Private mRunName = Nothing
        Public ReadOnly Property RunName As String
            Get
                Return mRunName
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
            mRunName = System.IO.Path.GetFileNameWithoutExtension(path)

        End Sub

    End Class


    Private mRunPathList = Nothing
    Public ReadOnly Property RunPathList() As List(Of String)
        Get
            If mRunPathList Is Nothing Then CreateRunPathList()
            Return mRunPathList
        End Get
    End Property


    Public Sub SetUser(usr As String)

        mCurrentUser = usr
        DivaRestoreUsers = New DivaRestoreUsers(CurrentYear)
        DivaRestoreUsers.SetDate(CurrentDate)


    End Sub

End Class
