Public Class FcsWatchLog

    Private mFcsUser = Nothing
    Public ReadOnly Property FcsUser() As String
        Get
            If mFcsUser Is Nothing Then
                Dim parent = System.IO.Directory.GetParent(FcsRunPath)
                mFcsUser = parent.Name
            End If
            Return mFcsUser
        End Get
    End Property


    Private mCreationDate = Nothing
    Public ReadOnly Property CreationDate() As DateTime
        Get
            If mCreationDate Is Nothing Then mCreationDate = System.IO.Directory.GetCreationTime(FcsRunPath)
            Return mCreationDate
        End Get
    End Property

    Private mRunName As String = ""
    Public ReadOnly Property RunName() As String
        Get
            Return mRunName
        End Get
    End Property

    Private mFcsRunPath As String
    Public ReadOnly Property FcsRunPath() As String
        Get
            Return mFcsRunPath
        End Get
    End Property

    Public Sub New(path As String)

        mFcsRunPath = path
        Try
            Dim namearr = System.IO.Path.GetFileNameWithoutExtension(path).Split("_")
            mRunName = namearr(namearr.Length - 1)
        Catch ex As Exception

        End Try

    End Sub

End Class
