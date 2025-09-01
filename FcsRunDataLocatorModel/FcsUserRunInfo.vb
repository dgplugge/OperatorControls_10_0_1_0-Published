Public Class FcsUserRunInfo

    Private mFullRunPath As String
    Public ReadOnly Property FullRunPath() As String
        Get
            Return mFullRunPath
        End Get
    End Property

    Private mFullRunName As String
    Public ReadOnly Property FullRunName() As String
        Get
            Return mFullRunName
        End Get
    End Property

    Private mRunNameInfo As RunNameInfo
    Public ReadOnly Property RunNameInfo() As RunNameInfo
        Get
            Return mRunNameInfo
        End Get
    End Property

    Private mOriginalRunIndex As Integer
    Public Property OriginalRunIndex() As Integer
        Get
            Return mOriginalRunIndex
        End Get
        Set(ByVal value As Integer)
            mOriginalRunIndex = value
        End Set
    End Property

    Public Sub New(path As String)

        mFullRunPath = path
        mFullRunName = System.IO.Path.GetFileNameWithoutExtension(path)
        mRunNameInfo = New RunNameInfo(mFullRunName)
        mFcsRunInfo = New FcsRunInfo.FcsRunInfo(mFullRunPath)

    End Sub

    Private mFcsRunInfo As FcsRunInfo.FcsRunInfo
    Public ReadOnly Property FcsRunInfo() As FcsRunInfo.FcsRunInfo
        Get
            Return mFcsRunInfo
        End Get
    End Property

End Class
