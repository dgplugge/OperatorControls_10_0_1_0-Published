Public Class DeleteUserRun

    Public Sub New(user As String, run As String)

        mNihUser = user
        mRxxxxx = run

        DeleteUserRunfromServers = New DeleteUserRunfromServers(mNihUser, mRxxxxx)
        DeleteUserRunfromDatabase = New DeleteUserRunfromDatabase(mNihUser, mRxxxxx)
        mDatabaseServerPathList = New ClearRunDatabase.DatabaseServerPathList(mNihUser, mRxxxxx)

        mInitialCount = DeleteUserRunfromDatabase.InitialCount()

    End Sub

    Private mInitialCount As Integer
    Public ReadOnly Property InitialCount() As Integer
        Get
            Return mInitialCount
        End Get
    End Property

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

    Private mDeleteUserRunfromDatabase As DeleteUserRunfromDatabase
    Public Property DeleteUserRunfromDatabase() As DeleteUserRunfromDatabase
        Get
            Return mDeleteUserRunfromDatabase
        End Get
        Set(ByVal value As DeleteUserRunfromDatabase)
            mDeleteUserRunfromDatabase = value
        End Set
    End Property

    Private mDeleteUserRunfromServers As DeleteUserRunfromServers
    Public Property DeleteUserRunfromServers() As DeleteUserRunfromServers
        Get
            Return mDeleteUserRunfromServers
        End Get
        Set(ByVal value As DeleteUserRunfromServers)
            mDeleteUserRunfromServers = value
        End Set
    End Property

    Private mDatabaseServerPathList As ClearRunDatabase.DatabaseServerPathList
    Public Property DatabaseServerPathList() As ClearRunDatabase.DatabaseServerPathList
        Get
            Return mDatabaseServerPathList
        End Get
        Set(ByVal value As ClearRunDatabase.DatabaseServerPathList)
            mDatabaseServerPathList = value
        End Set
    End Property

    Private mRecordDeleteCount As Integer = 0
    Public ReadOnly Property RecordDeleteCount() As Integer
        Get
            Return mRecordDeleteCount
        End Get
    End Property

    Private mPathDeleteCount As Integer = 0
    Public ReadOnly Property PathDeleteCount() As Integer
        Get
            Return mPathDeleteCount
        End Get
    End Property

    Private mRunAsAuth As HelperClasses.RunAs_Impersonator
    Public Property RunAsAuth() As HelperClasses.RunAs_Impersonator
        Get
            Return mRunAsAuth
        End Get
        Set(ByVal value As HelperClasses.RunAs_Impersonator)
            mRunAsAuth = value
        End Set
    End Property

    Public Sub LaunchDeleteProcess(auth As HelperClasses.RunAs_Impersonator)

        RunAsAuth = auth

        mPathDeleteCount = DeleteUserRunfromServers.LaunchPathDeleteProcess(RunAsAuth)
        mRecordDeleteCount = DeleteUserRunfromDatabase.LaunchDeleteDatabaseEntries()

    End Sub


    Public Sub LaunchDeleteProcess()

        mPathDeleteCount = DeleteUserRunfromServers.LaunchPathDeleteProcess()
        mRecordDeleteCount = DeleteUserRunfromDatabase.LaunchDeleteDatabaseEntries()

    End Sub

End Class
