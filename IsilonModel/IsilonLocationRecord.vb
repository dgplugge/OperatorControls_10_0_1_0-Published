Public Class IsilonLocationRecord

    Private mPath As String
    Public Property Path() As String
        Get
            Return mPath
        End Get
        Set(ByVal value As String)
            mPath = value
        End Set
    End Property

    Private mUniqueName As String
    Public Property UniqueName() As String
        Get
            Return mUniqueName
        End Get
        Set(ByVal value As String)
            mUniqueName = value
        End Set
    End Property

    Private mCheckSum As String
    Public Property Checksum() As String
        Get
            Return mCheckSum
        End Get
        Set(ByVal value As String)
            mCheckSum = value
        End Set
    End Property

    Public Sub New()



    End Sub

End Class
