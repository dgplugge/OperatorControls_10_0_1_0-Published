Public Class DVDLocalDelete

    Private mDeleteLocalPathList As List(Of String) = New List(Of String)
    Public ReadOnly Property DeleteLocalPathList() As List(Of String)
        Get
            Return mDeleteLocalPathList
        End Get
    End Property

    Private Sub Initialize(lst As List(Of String))

        mDeleteLocalPathList = New List(Of String)
        For Each item In lst
            If System.IO.Directory.Exists(item) Then mDeleteLocalPathList.Add(item)
        Next
        mDeleteLocalPathList = lst

    End Sub

    Public Sub New(lst As List(Of String))

        Initialize(lst)

    End Sub

    Private Sub RecursiveDelete(path As String)

        Dim parent = System.IO.Path.GetDirectoryName(path)
        If System.IO.Directory.GetDirectories(path).Count = 0 And System.IO.Directory.GetFiles(path).Count = 0 Then
            Try
                System.IO.Directory.Delete(path, True)
            Catch ex As Exception

            End Try
            RecursiveDelete(parent)
        End If

    End Sub

    Public Event DVDLocalDeleteFoundEvent(fil As String)
    Public Event DVDLocalDeleteDoneEvent(flag As Boolean)

    Public Sub DeleteProcessLaunch()

        DeleteStoredExper()

        RefreshList()

        RaiseEvent DVDLocalDeleteDoneEvent(True)

    End Sub

    Public Sub RefreshList()

        Dim tmp = mDeleteLocalPathList
        mDeleteLocalPathList = New List(Of String)
        For Each item In tmp
            If System.IO.Directory.Exists(item) Then mDeleteLocalPathList.Add(item)
        Next

    End Sub



    Private Sub DeleteStoredExper()

        For Each item In DeleteLocalPathList
            Try
                RaiseEvent DVDLocalDeleteFoundEvent(item)
                If System.IO.Directory.Exists(item) Then
                    For Each fil In System.IO.Directory.GetFiles(item)
                        System.IO.File.Delete(fil)
                    Next
                    RecursiveDelete(item)
                End If
            Catch ex As Exception

            End Try
        Next

    End Sub


End Class
