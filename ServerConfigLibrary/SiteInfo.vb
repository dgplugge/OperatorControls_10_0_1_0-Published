Public Class SiteInfo

    Private Shared mServerList = Nothing
    Public Shared ReadOnly Property ServerList() As ArrayList
        Get
            If mServerList Is Nothing Then
                mServerList = New ArrayList
                mServerList.Add("NCI-01855598.nih.gov")
                mServerList.Add("NCI-01855598")
            End If
            Return mServerList
        End Get
    End Property

    Private Shared mCurrentServer As String
    Public Shared Property CurrentServer() As String
        Get
            Return mCurrentServer
        End Get
        Set(ByVal value As String)
            If ServerList.Contains(value) Then mCurrentServer = value
        End Set
    End Property

    Private Shared ServerInfoHash As Hashtable = New Hashtable
    Public Shared ReadOnly Property ServerInfo(server As String) As ServerInfo
        Get
            If Not ServerInfoHash.ContainsKey(server) Then
                ServerInfoHash.Add(server, New ServerInfo(server))
            End If
            Return ServerInfoHash(server)
        End Get
    End Property

End Class
