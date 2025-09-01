Public Class ServersList

    ' dgp rev 6/4/07 Test the Server
    Private Shared Function Test_Server(ByVal Server As String) As Boolean

        Test_Server = False
        Try
            If (My.Computer.Network.Ping(Server, 1000)) Then
                ' test the UNC connection
                Test_Server = True
            End If

        Catch ex As Exception

        End Try

    End Function

    ' dgp rev 11/14/08 Is the server up?
    Public Shared Function Server_Up() As Boolean

        Return Not ActiveServerList.Count = 0

    End Function

    Private Shared mPrimaryServer = Nothing
    Public Shared ReadOnly Property PrimaryServer As String
        Get
            If mPrimaryServer Is Nothing Then mPrimaryServer = ActiveServerList(0)
            Return mPrimaryServer
        End Get
    End Property

    Private Shared mActiveServerList = Nothing
    Public Shared ReadOnly Property ActiveServerList() As ArrayList
        Get
            If mActiveServerList Is Nothing Then
                mActiveServerList = New ArrayList
                For Each server In ServerList
                    If Test_Server(server) Then mActiveServerList.add(server)
                Next
            End If
            Return mActiveServerList
        End Get
    End Property

    Private Shared mServerList = Nothing
    Public Shared ReadOnly Property ServerList() As ArrayList
        Get
            If mServerList Is Nothing Then
                mServerList = New ArrayList
                mServerList.Add("NCI-01855598.nih.gov")
                mServerList.Add("NCI-02041777.nci.nih.gov")
                mServerList.Add("NCI-02115264.nci.nih.gov")
            End If
            Return mServerList
        End Get
    End Property

End Class
