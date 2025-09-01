Public Class UserRunList

    Private mCurrentUser As String
    Public ReadOnly Property CurrentUser() As String
        Get
            Return mCurrentUser
        End Get
    End Property

    Public Sub New(user As String)

        mCurrentUser = user

    End Sub

    Private Sub ScanUserRuns()

        mUserRunList = New ArrayList
        mFullSpecHashTable = New Hashtable
        mUserFullPathRunList = New ArrayList

        For Each item In FcsRunConfigModel.FcsRunConfig.ServerFcsRunList
            Try
                Dim path = System.IO.Path.Combine(item, CurrentUser)
                If (System.IO.Directory.Exists(path)) Then
                    Dim run
                    For Each run In System.IO.Directory.GetDirectories(path)
                        Try
                            Dim runname = System.IO.Path.GetFileNameWithoutExtension(run)
                            If Not mUserRunList.Contains(runname) Then
                                mFullSpecHashTable.add(runname, run)
                                mUserRunList.Add(runname)
                                mUserFullPathRunList.add(run)
                            End If
                        Catch ex As Exception

                        End Try
                    Next
                End If
            Catch ex As Exception

            End Try
        Next

    End Sub

    Private mFullSpecHashTable = Nothing
    Public ReadOnly Property FullSpecHashTable() As Hashtable
        Get
            If mFullSpecHashTable Is Nothing Then ScanUserRuns()
            Return mFullSpecHashTable
        End Get
    End Property

    Private mUserFullPathRunList = Nothing
    Public ReadOnly Property UserFullPathRunList() As ArrayList
        Get
            If mUserFullPathRunList Is Nothing Then ScanUserRuns()
            Return mUserFullPathRunList
        End Get
    End Property

    Private mUserRunList = Nothing
    Public ReadOnly Property UserRunList() As ArrayList
        Get
            If mUserRunList Is Nothing Then ScanUserRuns()
            Return mUserRunList
        End Get
    End Property

End Class
