Public Class ServerShareInfoList

    Private Shared mLocalXmlStore As ServerShareXMLStore
    Public Shared Property LocalXmlStore() As ServerShareXMLStore
        Get
            Return mLocalXmlStore
        End Get
        Set(ByVal value As ServerShareXMLStore)
            mLocalXmlStore = value
        End Set
    End Property
    Public Shared Sub InitializeList()

        ' dgp rev 7/26/2020 
        If System.IO.File.Exists(ServerShareConfig.LocalConfigFileSpec) Then
            LocalXmlStore = New ServerShareXMLStore(ServerShareConfig.LocalConfigFileSpec)
            LocalXmlStore.Deserialize()
            mFullList = LocalXmlStore.ServerShareInfoList(0).ValueList
        Else
            ServerShareScan.GetSharePaths()
            mFullList = ServerShareScan.ServerShareList
            LocalXmlStore = New ServerShareXMLStore(ServerShareConfig.LocalConfigFileSpec)
            LocalXmlStore.CurrentServerShareInfo = New ServerShareInfo("ServerShareList", ServerShareScan.ServerShareList)
            LocalXmlStore.ServerShareInfoList = New List(Of ServerShareInfo)
            LocalXmlStore.ServerShareInfoList.Add(LocalXmlStore.CurrentServerShareInfo)
            LocalXmlStore.SerializeServerShareInfoList()
        End If

    End Sub

    Private Shared mFullList = Nothing
    Public Shared ReadOnly Property FullList() As List(Of String)
        Get
            If mFullList Is Nothing Then InitializeList()
            Return mFullList
        End Get
    End Property

End Class
