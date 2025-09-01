Public Class ServerFcsRunLocator

    ' dgp rev 2/13/07 Scan files based upon current user and current run
    Public Shared ReadOnly Property ServerUserRunPath(ByVal user, ByVal run) As String
        Get
            ServerUserRunPath = ""
            For Each path In FcsRunConfigModel.FcsRunConfig.ServerFcsRunList
                path = System.IO.Path.Combine(path, user)
                If (System.IO.Directory.Exists(path)) Then
                    path = System.IO.Path.Combine(path, run)
                    If (System.IO.Directory.Exists(path)) Then
                        ServerUserRunPath = path
                        Exit Property
                    End If
                End If
            Next
        End Get

    End Property

    ' dgp rev 11/17/08 location on the server for user data
    Private Shared mUsersExists = Nothing
    Public Shared ReadOnly Property UsersExists() As Boolean
        Get
            If mUsersExists Is Nothing Then mUsersExists = Not FcsRunConfigModel.FcsRunConfig.ServerFcsRunList.Count = 0
            Return mUsersExists
        End Get
    End Property

    ' dgp rev 11/17/08 location on the server for user data
    Private Shared mUserExists = Nothing
    Public Shared ReadOnly Property UserExists(user As String) As Boolean
        Get
            If mUserExists Is Nothing Then
                mUserExists = False
                For Each path In FcsRunConfigModel.FcsRunConfig.ServerFcsRunList
                    path = System.IO.Path.Combine(path, user)
                    If (System.IO.Directory.Exists(path)) Then mUserExists = True
                Next
            End If
            Return mUserExists
        End Get
    End Property

    Public Shared Function ServerDataFindRun(ByVal run) As ArrayList

        ServerDataFindRun = New ArrayList

        Dim path = ServerConfigLibrary.ServerPaths.ServerFcsRunPath
        If (System.IO.Directory.Exists(path)) Then
            Dim user
            Dim currun
            For Each user In System.IO.Directory.GetDirectories(path)
                For Each currun In System.IO.Directory.GetDirectories(user)
                    If System.IO.Path.GetFileName(currun).ToLower = run.ToString.ToLower Then
                        ServerDataFindRun.Add(currun)
                    End If
                Next
            Next
        End If

    End Function

    ' dgp rev 2/13/07 Scan files based upon current user and current run
    Public Shared ReadOnly Property ServerUserRunRoot(ByVal user) As String
        Get
            Dim path = ServerConfigLibrary.ServerPaths.ServerFcsRunPath
            If (System.IO.Directory.Exists(path)) Then
                path = System.IO.Path.Combine(path, user)
                If (System.IO.Directory.Exists(path)) Then Return path
            End If
            Return Nothing
        End Get
    End Property




End Class
