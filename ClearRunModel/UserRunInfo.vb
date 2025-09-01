Public Class UserRunInfo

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

    Private mChecksum = Nothing
    Public ReadOnly Property Checksum() As String
        Get
            Return mChecksum
        End Get
    End Property

    Private mServerPath = Nothing
    Public ReadOnly Property ServerPath() As String
        Get
            Return mServerPath
        End Get
    End Property

    Public Sub New(user As String, run As String, chksum As String, path As String)

        mNihUser = user.Trim
        mRxxxxx = run.Trim
        mChecksum = chksum.Trim
        mServerPath = path.Trim

    End Sub

End Class
