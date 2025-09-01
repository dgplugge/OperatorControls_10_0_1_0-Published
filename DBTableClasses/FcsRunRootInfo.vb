Public Class FcsRunRootInfo

    Private mFcsRunRootPath As String = ""
    Public Property FcsRunRootPath() As String
        Get
            Return mFcsRunRootPath
        End Get
        Set(ByVal value As String)
            mFcsRunRootPath = value
        End Set
    End Property

    Private mSearchFlag As Boolean = True
    Public Property SearchFlag() As Boolean
        Get
            Return mSearchFlag
        End Get
        Set(ByVal value As Boolean)
            mSearchFlag = value
        End Set
    End Property

    Private mUploadFlag As Boolean = True
    Public Property UploadFlag() As Boolean
        Get
            Return mUploadFlag
        End Get
        Set(ByVal value As Boolean)
            mUploadFlag = value
        End Set
    End Property

    Private mFormatString As FormatString.FcsRunFormat = DBTableClasses.FormatString.FcsRunFormat.Isilon
    Public Property FormatString() As FormatString.FcsRunFormat
        Get
            Return mFormatString
        End Get
        Set(ByVal value As FormatString.FcsRunFormat)
            mFormatString = value
        End Set
    End Property

    Public Sub New()

    End Sub

    Public Sub New(path As String)

        mFcsRunRootPath = path

    End Sub

End Class
