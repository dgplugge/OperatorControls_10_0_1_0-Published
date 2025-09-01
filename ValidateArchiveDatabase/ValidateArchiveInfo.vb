Public Class ValidateArchiveInfo

    Private mNIHUser = Nothing
    Public ReadOnly Property NIHUser() As String
        Get
            Return mNIHUser
        End Get
    End Property

    Private mRxxxxx = Nothing
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
        End Get
    End Property

    Private mArchiveDate = Nothing
    Public ReadOnly Property ArchiveDate() As DateTime
        Get
            Return mArchiveDate
        End Get
    End Property

    Public Sub New(usr As String, run As String, dat As DateTime)

        mNIHUser = usr
        mRxxxxx = run
        mArchiveDate = dat

    End Sub

    Public Overrides Function Equals(ByVal x As Object) As Boolean

        Dim otherMyObject As ValidateArchiveInfo = TryCast(x, ValidateArchiveInfo)
        If otherMyObject Is Nothing Then
            Return False
        Else
            Return Me.NIHUser = otherMyObject.NIHUser And Me.Rxxxxx = otherMyObject.Rxxxxx
        End If

    End Function

End Class


