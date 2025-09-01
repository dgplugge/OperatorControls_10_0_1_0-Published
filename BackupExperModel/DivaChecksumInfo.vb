Public Class DivaChecksumInfo

    Private mChecksum = Nothing
    Public ReadOnly Property Checksum As String
        Get
            Return mChecksum
        End Get
    End Property

    Private mDivaExperPath = Nothing
    Public ReadOnly Property DivaExperPath As String
        Get
            Return mDivaExperPath
        End Get
    End Property

    Public Sub New(path As String, chk As String)

        mDivaExperPath = path
        mChecksum = chk

    End Sub

End Class
