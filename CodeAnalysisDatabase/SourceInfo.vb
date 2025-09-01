Public Class SourceInfo

    Private mSourceSpec As String
    Public ReadOnly Property SourceSpec() As String
        Get
            Return mSourceSpec
        End Get
    End Property

    Private mSourcePath As String
    Public ReadOnly Property SourcePath() As String
        Get
            Return mSourcePath
        End Get
    End Property

    Private mSourceLastWrite As DateTime
    Public ReadOnly Property SourceLastWrite() As DateTime
        Get
            Return mSourceLastWrite
        End Get
    End Property

    Private mSourceExt As String
    Public ReadOnly Property SourceExt() As String
        Get
            Return mSourceExt
        End Get
    End Property

    Private mSourceName As String
    Public ReadOnly Property SourceName() As String
        Get
            Return mSourceName
        End Get
    End Property

    Private mValidFlag As Boolean = True
    Public ReadOnly Property ValidFlag() As Boolean
        Get
            Return mValidFlag
        End Get
    End Property

    Public Sub New(name As String, path As String, ext As String, last As DateTime, spec As String)

    End Sub

    Public Sub New(path As String)

        mSourceSpec = path
        Try
            mSourceName = System.IO.Path.GetFileNameWithoutExtension(mSourceSpec)
            mSourcePath = System.IO.Path.GetDirectoryName(mSourceSpec)
            mSourceExt = System.IO.Path.GetExtension(mSourceSpec)
            mSourceLastWrite = System.IO.Directory.GetLastWriteTime(mSourceSpec)

        Catch ex As Exception
            mValidFlag = False
        End Try

    End Sub

End Class
