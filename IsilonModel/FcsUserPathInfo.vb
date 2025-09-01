
Public Class FcsUserPathInfo

    Private mPathSpec As String
    Public ReadOnly Property PathSpec() As String
        Get
            Return mPathSpec
        End Get
    End Property

    Private mNIHUserName As String
    Public ReadOnly Property NIHUserName() As String
        Get
            Return mNIHUserName
        End Get
    End Property

    Public Sub New(user As String, path As String)

        mNIHUserName = user
        mPathSpec = path

    End Sub

End Class
