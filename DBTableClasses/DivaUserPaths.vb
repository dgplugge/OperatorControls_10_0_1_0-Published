Public Class DivaUserPaths

    Private mExperPath As String = ""
    Public ReadOnly Property ExperPath() As String
        Get
            Return mExperPath
        End Get
    End Property

    Private mFcsUser As String = ""
    Public ReadOnly Property FcsUser() As String
        Get
            Return mFcsUser
        End Get
    End Property

    Private mUserAssignedFlag As Boolean
    Public ReadOnly Property UserAssignedFlag() As Boolean
        Get
            Return mUserAssignedFlag
        End Get
    End Property

    Private mValidDivaFlag As Boolean
    Public ReadOnly Property ValidDivaFlag() As Boolean
        Get
            Return mValidDivaFlag
        End Get
    End Property

    Public Sub New(path As String, user As String, flag1 As Boolean, flag2 As Boolean)

        mExperPath = path
        mFcsUser = user
        mUserAssignedFlag = flag1
        mValidDivaFlag = flag2

    End Sub

End Class
