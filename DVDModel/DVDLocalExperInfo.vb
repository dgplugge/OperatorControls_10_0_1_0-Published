Public Class DVDLocalExperInfo

    Private mFullPath As String
    Public ReadOnly Property FullPath() As String
        Get
            Return mFullPath
        End Get
    End Property

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Private mRXXXXX As String
    Public ReadOnly Property RXXXXX() As String
        Get
            Return mRXXXXX
        End Get
    End Property

    Private mChksum As String
    Public ReadOnly Property Chksum() As String
        Get
            Return mChksum
        End Get
    End Property

    Public Sub New(path As String, chk As String, user As String, run As String)

        mFullPath = path
        mChksum = chk
        mUsername = user
        mRXXXXX = run

    End Sub

End Class
