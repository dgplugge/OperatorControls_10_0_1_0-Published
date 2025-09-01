Public Class UploadPriority

    Private mUploadPriorityFileName As String = "UploadPriorityList.Xml"
    Public ReadOnly Property UploadPriorityFileName() As String
        Get
            Return mUploadPriorityFileName
        End Get
    End Property

    Private mServerList As ArrayList = ServerConfigLibrary.SiteInfo.ServerList
    Public ReadOnly Property ServerList() As ArrayList
        Get
            Return mServerList
        End Get
    End Property

End Class
