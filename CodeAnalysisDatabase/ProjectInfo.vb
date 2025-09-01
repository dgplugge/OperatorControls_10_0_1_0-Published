Public Class ProjectInfo

    Private mProjectSpec As String
    Public ReadOnly Property ProjectSpec() As String
        Get
            Return mProjectSpec
        End Get
    End Property

    Private mProjectPath As String
    Public ReadOnly Property ProjectPath() As String
        Get
            Return mProjectPath
        End Get
    End Property

    Private mProjectName As String
    Public ReadOnly Property ProjectName() As String
        Get
            Return mProjectName
        End Get
    End Property

    Private mValidFlag As Boolean = True
    Public ReadOnly Property ValidFlag() As Boolean
        Get
            Return mValidFlag
        End Get
    End Property

    Private mProjectLastWrite As DateTime
    Public ReadOnly Property ProjectLastWrite() As DateTime
        Get
            Return mProjectLastWrite
        End Get
    End Property

    Private mProjectExt As String
    Public ReadOnly Property ProjectExt() As String
        Get
            Return mProjectExt
        End Get
    End Property
    Public Sub New(path As String)

        mProjectSpec = path
        Try
            mProjectName = System.IO.Path.GetFileNameWithoutExtension(mProjectSpec)
            mProjectPath = System.IO.Path.GetDirectoryName(mProjectSpec)
            mProjectExt = System.IO.Path.GetExtension(mProjectSpec)
            mProjectLastWrite = System.IO.Directory.GetLastWriteTime(mProjectSpec)

        Catch ex As Exception
            mValidFlag = False
        End Try

    End Sub


End Class
