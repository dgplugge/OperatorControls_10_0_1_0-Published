Public Class NameAndPathInfo

    Private mFullSpec As String
    Public ReadOnly Property FullSpec() As String
        Get
            Return mFullSpec
        End Get
    End Property

    Private mRunName As String
    Public ReadOnly Property RunName() As String
        Get
            Return mRunName
        End Get
    End Property

    Public Sub New(spec As String)

        mFullSpec = spec
        mRunName = System.IO.Path.GetFileNameWithoutExtension(spec)

    End Sub

End Class
