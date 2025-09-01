Public Class FcsUserInfo

    Private Shared mNihUserList = Nothing
    Public Shared ReadOnly Property NihUserList() As List(Of String)
        Get
            If mNihUserList Is Nothing Then mNihUserList = FlowLabGroupDatabase.FlowLabGroup.UserList
            Return mNihUserList
        End Get
    End Property

    Private mFullRunPath As String
    Public ReadOnly Property FullRunPath() As String
        Get
            Return mFullRunPath
        End Get
    End Property

    Private mValidUser As Boolean = False
    Public ReadOnly Property ValidUser() As Boolean
        Get
            Return mValidUser
        End Get
    End Property

    Private mFcsRunNameInfo As FcsRunNameInfo
    Public Property FcsRunNameInfo() As FcsRunNameInfo
        Get
            Return mFcsRunNameInfo
        End Get
        Set(ByVal value As FcsRunNameInfo)
            mFcsRunNameInfo = value
        End Set
    End Property

    Private mNIHUser As String = ""
    Public ReadOnly Property NIHUser() As String
        Get
            Return mNIHUser
        End Get
    End Property

    Public Sub AssignUser(user As String)

        mValidUser = True
        mNIHUser = user

    End Sub

    Public Sub New(path As String)

        mFullRunPath = path
        If System.IO.Directory.Exists(path) Then
            FcsRunNameInfo = New FcsRunNameInfo(path)
            If FcsRunNameInfo.UserRunFlag Then
                If NihUserList.Contains(FcsRunNameInfo.RunUser.ToLower) Then
                    mValidUser = True
                    mNIHUser = FcsRunNameInfo.RunUser.ToLower
                End If
            End If
        End If

    End Sub

End Class
