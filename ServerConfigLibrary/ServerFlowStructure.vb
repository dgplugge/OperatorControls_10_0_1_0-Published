Public Class ServerFlowStructure

    Private Shared mServer As String = "NCI-01855598.nih.gov"
    Private Shared mShare_Flow As String = "root2"
    Private Shared mServerValid As Boolean = False

    Private Shared mUsername As String = Environment.UserName
    Public Shared ReadOnly Property Username As String
        Get
            Return mUsername
        End Get
    End Property

    ' dgp rev 7/1/09 
    Public Shared Function Server_Data() As Boolean

        Server_Data = False
        Dim Server = String.Format("\\{0}", mServer)

        Dim path = System.IO.Path.Combine(Server, "Upload")
        If (System.IO.Directory.exists(path)) Then
            path = system.io.path.combine(path, "FCSRun")
            If (System.IO.Directory.exists(path)) Then
                path = System.IO.Path.Combine(path, Username)
                If (System.IO.Directory.exists(path)) Then Server_Data = (System.IO.Directory.GetDirectories(path).length > 0)
            End If
        End If

    End Function

    Private Shared mServerData
    Public Shared ReadOnly Property ServerData As String
        Get
            Return mServerData
        End Get
    End Property

    ' dgp rev 7/15/08 Download the latest data from the Server
    Public Shared Function Check_Data_Server() As Boolean

        Try

            Dim Server = String.Format("\\{0}", mServer)

            Check_Data_Server = False
            Dim path = System.IO.Path.Combine(Server, "Upload")
            If (System.IO.Directory.Exists(path)) Then
                path = System.IO.Path.Combine(path, "FCSRun")
                If (System.IO.Directory.Exists(path)) Then
                    path = System.IO.Path.Combine(path, Username)
                    If (System.IO.Directory.Exists(path)) Then
                        Dim run
                        If (System.IO.Directory.GetDirectories(path).Length > 0) Then
                            For Each run In System.IO.Directory.GetDirectories(path)
                                If (System.IO.Directory.GetFiles(run).Length > 0) Then
                                    mServerData = run
                                    Check_Data_Server = True
                                    Return True
                                End If
                            Next
                        End If
                    End If

                End If
            End If
            path = System.IO.Path.Combine(Server, "Upload")
            Dim user
            If (System.IO.Directory.Exists(path)) Then
                path = System.IO.Path.Combine(path, "FCSRun")
                If (System.IO.Directory.Exists(path)) Then
                    For Each user In System.IO.Directory.GetDirectories(path)
                        path = user
                        If (System.IO.Directory.Exists(path)) Then
                            Dim run
                            If (System.IO.Directory.GetDirectories(path).Length > 0) Then
                                For Each run In System.IO.Directory.GetDirectories(path)
                                    If (System.IO.Directory.GetFiles(run).Length > 0) Then
                                        mServerData = run
                                        Check_Data_Server = True
                                        Return True
                                    End If
                                Next
                            End If
                        End If
                    Next
                End If
            End If

        Catch ex As Exception
        End Try
        Return False

    End Function

    ' dgp rev 7/15/08 Download the latest distribution from the Server
    Private Shared Function Check_Server() As Boolean

        Dim Server = String.Format("\\{0}", mServer)

        Check_Server = False
        Dim path = System.IO.Path.Combine(Server, "Distribution")
        If (System.IO.Directory.Exists(path)) Then
            path = System.IO.Path.Combine(path, "Versions")
            If (System.IO.Directory.Exists(path)) Then
                path = System.IO.Path.Combine(path, "Current")
                Check_Server = (System.IO.Directory.Exists(path))
            End If
        End If

    End Function

    ' dgp rev 2/22/08 Concatenate the Root on Remote Server
    Private Shared mRemoteRoot = Nothing
    Public Shared ReadOnly Property RemoteRoot() As String
        Get
            If mRemoteRoot Is Nothing Then
                mRemoteRoot = ""
                If (Not ServerConfigLibrary.ServersList.ActiveServerList.Count = 0) Then
                    For Each item In ServerConfigLibrary.ServerPaths.ServerUsersRootList
                        Dim tst = System.IO.Path.Combine(item, Username)
                        If System.IO.Directory.Exists(tst) Then
                            mRemoteRoot = tst
                            Exit For
                        End If
                    Next
                End If
            End If
            Return mRemoteRoot
        End Get
    End Property



End Class
