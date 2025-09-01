Public Class UploadUserPaths

    Private mCurrentUser As String
    Public ReadOnly Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
    End Property
    Public Sub New(user As String)

        mCurrentUser = user

    End Sub

    Private mOrmUploadUser = Nothing
    Public ReadOnly Property OrmUploadUser() As OrmUploadUser
        Get
            If mOrmUploadUser Is Nothing Then mOrmUploadUser = New OrmUploadUser(CurrentUser)
            Return mOrmUploadUser
        End Get
    End Property


End Class
