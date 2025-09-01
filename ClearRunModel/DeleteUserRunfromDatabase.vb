Public Class DeleteUserRunfromDatabase

    Public Sub New(user As String, run As String)

        mNihUser = user
        mRxxxxx = run
        DeleteUserRunfromDatabase = New ClearRunDatabase.DeleteUserRunfromDatabase(mNihUser, mRxxxxx)

        mInitialCount = DeleteUserRunfromDatabase.InitialCount()

    End Sub

    Private mNihUser = Nothing
    Public ReadOnly Property NihUser() As String
        Get
            Return mNihUser
        End Get
    End Property

    Private mRxxxxx = Nothing
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
        End Get
    End Property

    Private mDeleteCount As Integer = 0
    Public ReadOnly Property DeleteCount() As Integer
        Get
            Return mDeleteCount
        End Get
    End Property

    Private mInitialCount As Integer
    Public ReadOnly Property InitialCount() As Integer
        Get
            Return mInitialCount
        End Get
    End Property

    Private mDeleteUserRunfromDatabase As ClearRunDatabase.DeleteUserRunfromDatabase
    Public Property DeleteUserRunfromDatabase() As ClearRunDatabase.DeleteUserRunfromDatabase
        Get
            Return mDeleteUserRunfromDatabase
        End Get
        Set(ByVal value As ClearRunDatabase.DeleteUserRunfromDatabase)
            mDeleteUserRunfromDatabase = value
        End Set
    End Property

    Public Function LaunchDeleteDatabaseEntries() As Integer

        DeleteUserRunfromDatabase.DeleteDatabaseEntries()
        LaunchDeleteDatabaseEntries = DeleteUserRunfromDatabase.DeleteCount

    End Function

End Class
