Public Class FcsServerRunUserRoots

    Private mCurrentUser As String
    Public ReadOnly Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
    End Property

    Public Sub New(user As String)

        mCurrentUser = user

    End Sub

    Private Sub ScanRuns()

        mRunInfoList = New ArrayList
        ' dgp rev 2020/1/13 user roots, need to add in nciis
        For Each item In FcsRunConfigModel.FcsRunConfig.ServerFcsRunList
            Try
                Dim path = System.IO.Path.Combine(item, CurrentUser)
                If (System.IO.Directory.Exists(path)) Then mRunInfoList.add(path)
            Catch ex As Exception

            End Try
        Next

    End Sub

    Private mRunInfoList = Nothing
    Public ReadOnly Property RunInfoList As ArrayList
        Get
            If mRunInfoList Is Nothing Then ScanRuns()
            Return mRunInfoList
        End Get
    End Property

    Private mServerStatus As String
    Public Property ServerStatus() As String
        Get
            Return mServerStatus
        End Get
        Set(ByVal value As String)
            mServerStatus = value
        End Set
    End Property

End Class
