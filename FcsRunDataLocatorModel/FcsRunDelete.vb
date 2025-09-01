Public Class FcsRunDelete

    Private mFullRunPath As String
    Public ReadOnly Property FullRunPath() As String
        Get
            Return mFullRunPath
        End Get
    End Property

    Private mRootPath As String
    Public ReadOnly Property RootPath() As String
        Get
            Return mRootPath
        End Get
    End Property

    Public Sub New(path As String)

        mFullRunPath = path
        mRootPath = System.IO.Path.GetDirectoryName(path)

    End Sub

    Private Function DeleteFiles() As Boolean

        DeleteFiles = True
        If System.IO.Directory.Exists(FullRunPath) Then
            If Not System.IO.Directory.GetFiles(FullRunPath).Count = 0 Then
                For Each item In System.IO.Directory.GetFiles(FullRunPath)
                    Try
                        System.IO.File.Delete(item)
                    Catch ex As Exception
                        DeleteFiles = False
                    End Try
                Next
            End If
        End If

    End Function

    Private Function DeletePath() As Boolean

        Try
            System.IO.Directory.Delete(FullRunPath)
        Catch ex As Exception
            DeletePath = False

        End Try
        DeletePath = True

    End Function

    Private mSuccessfulDelete As Boolean = False
    Public ReadOnly Property SuccessfulDelete() As Boolean
        Get
            Return mSuccessfulDelete
        End Get
    End Property

    Private Sub ScanLocalRuns()

        mNewLocalRunList = New ArrayList
        For Each item In System.IO.Directory.GetDirectories(RootPath)
            mNewLocalRunList.add(System.IO.Path.GetFileNameWithoutExtension(item))
        Next

    End Sub

    Private mNewLocalRunList = Nothing
    Public ReadOnly Property NewLocalRunList() As ArrayList
        Get
            If mNewLocalRunList Is Nothing Then ScanLocalRuns
            Return mNewLocalRunList
        End Get
    End Property

    Public Sub DeleteRun()

        If DeleteFiles() Then
            mSuccessfulDelete = DeletePath()
        End If
        ScanLocalRuns()

    End Sub

End Class
